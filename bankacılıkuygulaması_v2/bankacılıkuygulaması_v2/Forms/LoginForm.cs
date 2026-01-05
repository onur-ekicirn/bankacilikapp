using bankacılıkuygulaması_v2.Business.Services;
using bankacılıkuygulaması_v2.Data;
using bankacılıkuygulaması_v2.Data.Repository;
using bankacılıkuygulaması_v2.Models;

namespace bankacılıkuygulaması_v2.Forms
{
    public partial class LoginForm : Form
    {
        private readonly IAuthenticationService _authService;
        private User? _currentUser;

        public LoginForm()
        {
            InitializeComponent();
            
            // Dependency Injection (basit bir şekilde)
            var context = new BankingDbContext();
            
            // Veritabanını oluştur (eğer yoksa)
            try
            {
                context.EnsureDatabaseCreated();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Veritabanı bağlantı hatası: {ex.Message}\n\nLütfen SQL Server'ın çalıştığından ve connection string'in doğru olduğundan emin olun.", 
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            
            var userRepository = new UserRepository(context);
            _authService = new AuthenticationService(userRepository);
        }

        public User? CurrentUser => _currentUser;

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                btnLogin.Enabled = false;
                lblMessage.Text = "Giriş yapılıyor...";
                lblMessage.ForeColor = Color.Blue;

                var username = txtUsername.Text.Trim();
                var password = txtPassword.Text;

                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    lblMessage.Text = "Lütfen kullanıcı adı ve şifre giriniz.";
                    lblMessage.ForeColor = Color.Red;
                    btnLogin.Enabled = true;
                    return;
                }

                _currentUser = await _authService.LoginAsync(username, password);

                if (_currentUser != null)
                {
                    lblMessage.Text = "Giriş başarılı!";
                    lblMessage.ForeColor = Color.Green;
                    
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    lblMessage.Text = "Kullanıcı adı veya şifre hatalı!";
                    lblMessage.ForeColor = Color.Red;
                    txtPassword.Clear();
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = $"Hata: {ex.Message}";
                lblMessage.ForeColor = Color.Red;
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            var registerForm = new RegisterForm();
            if (registerForm.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Kayıt başarılı! Lütfen giriş yapınız.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}

