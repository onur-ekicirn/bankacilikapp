using bankacılıkuygulaması_v2.Business.Services;
using bankacılıkuygulaması_v2.Data;
using bankacılıkuygulaması_v2.Data.Repository;

namespace bankacılıkuygulaması_v2.Forms
{
    public partial class CreateAccountForm : Form
    {
        private readonly int _userId;
        private readonly IAccountService _accountService;

        public CreateAccountForm(int userId)
        {
            InitializeComponent();
            _userId = userId;

            // Dependency Injection
            var context = new BankingDbContext();
            var accountRepository = new AccountRepository(context);
            _accountService = new AccountService(accountRepository);

            cmbAccountType.Items.AddRange(new string[] { "Vadesiz", "Vadeli", "Tasarruf" });
            cmbAccountType.SelectedIndex = 0;
        }

        private async void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                btnCreate.Enabled = false;
                lblMessage.Text = "Hesap oluşturuluyor...";
                lblMessage.ForeColor = Color.Blue;

                var accountType = cmbAccountType.SelectedItem?.ToString() ?? "Vadesiz";
                var account = await _accountService.CreateAccountAsync(_userId, accountType);

                lblMessage.Text = $"Hesap başarıyla oluşturuldu!\nHesap Numarası: {account.AccountNumber}";
                lblMessage.ForeColor = Color.Green;

                MessageBox.Show($"Hesap başarıyla oluşturuldu!\n\nHesap Numarası: {account.AccountNumber}\nHesap Tipi: {account.AccountType}", 
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                lblMessage.Text = $"Hata: {ex.Message}";
                lblMessage.ForeColor = Color.Red;
            }
            finally
            {
                btnCreate.Enabled = true;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}

