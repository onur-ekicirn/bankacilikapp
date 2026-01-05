using bankacılıkuygulaması_v2.Business.Services;
using bankacılıkuygulaması_v2.Data;
using bankacılıkuygulaması_v2.Data.Repository;
using bankacılıkuygulaması_v2.Models;

namespace bankacılıkuygulaması_v2.Forms
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
            
            // Veritabanını kontrol et ve oluştur (eğer yoksa)
            try
            {
                using var context = new BankingDbContext();
                context.EnsureDatabaseCreated();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Veritabanı bağlantı hatası: {ex.Message}\n\nLütfen:\n1. SQL Server'ın çalıştığından emin olun\n2. app.config dosyasındaki connection string'i kontrol edin\n3. Database/CreateDatabase.sql dosyasını çalıştırın", 
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                btnRegister.Enabled = false;
                lblMessage.Text = "Kayıt yapılıyor...";
                lblMessage.ForeColor = Color.Blue;

                // Validasyonlar
                if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Text) ||
                    string.IsNullOrWhiteSpace(txtEmail.Text) ||
                    string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                    string.IsNullOrWhiteSpace(txtLastName.Text))
                {
                    lblMessage.Text = "Lütfen tüm zorunlu alanları doldurunuz.";
                    lblMessage.ForeColor = Color.Red;
                    btnRegister.Enabled = true;
                    return;
                }

                if (txtPassword.Text != txtPasswordConfirm.Text)
                {
                    lblMessage.Text = "Şifreler eşleşmiyor!";
                    lblMessage.ForeColor = Color.Red;
                    btnRegister.Enabled = true;
                    return;
                }

                // Yeni context oluştur (her işlem için ayrı context)
                using var context = new BankingDbContext();
                var userRepository = new UserRepository(context);
                var accountRepository = new AccountRepository(context);
                var authService = new AuthenticationService(userRepository);
                var accountService = new AccountService(accountRepository);

                // Kullanıcı oluştur
                var user = await authService.RegisterAsync(
                    txtUsername.Text.Trim(),
                    txtPassword.Text,
                    txtEmail.Text.Trim(),
                    txtFirstName.Text.Trim(),
                    txtLastName.Text.Trim(),
                    string.IsNullOrWhiteSpace(txtTCKN.Text) ? null : txtTCKN.Text.Trim(),
                    string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim()
                );

                // İlk hesabı oluştur
                await accountService.CreateAccountAsync(user.UserId, "Vadesiz");

                lblMessage.Text = "Kayıt başarılı!";
                lblMessage.ForeColor = Color.Green;

                MessageBox.Show("Kayıt başarıyla tamamlandı. İlk hesabınız otomatik olarak oluşturuldu.", 
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message;
                
                // Daha detaylı hata mesajları
                if (ex.InnerException != null)
                {
                    errorMessage += $"\nDetay: {ex.InnerException.Message}";
                }
                
                // Veritabanı bağlantı hataları için özel mesaj
                if (ex.Message.Contains("Cannot open database") || 
                    ex.Message.Contains("Login failed") ||
                    ex.Message.Contains("network-related") ||
                    ex.Message.Contains("timeout"))
                {
                    errorMessage = "Veritabanına bağlanılamıyor. Lütfen:\n" +
                                  "1. SQL Server'ın çalıştığından emin olun\n" +
                                  "2. app.config dosyasındaki connection string'i kontrol edin\n" +
                                  "3. Veritabanının oluşturulduğundan emin olun";
                }
                
                lblMessage.Text = $"Hata: {errorMessage}";
                lblMessage.ForeColor = Color.Red;
                
                MessageBox.Show(errorMessage, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRegister.Enabled = true;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}

