using bankacılıkuygulaması_v2.Business.Services;
using bankacılıkuygulaması_v2.Data;
using bankacılıkuygulaması_v2.Data.Repository;
using bankacılıkuygulaması_v2.Models;

namespace bankacılıkuygulaması_v2.Forms
{
    public partial class DashboardForm : Form
    {
        private readonly User _currentUser;
        private readonly IAccountService _accountService;
        private List<Account> _accounts = new();

        public DashboardForm(User user)
        {
            InitializeComponent();
            _currentUser = user;

            // Dependency Injection
            var context = new BankingDbContext();
            var accountRepository = new AccountRepository(context);
            _accountService = new AccountService(accountRepository);

            LoadUserInfo();
            LoadAccounts();
        }

        private void LoadUserInfo()
        {
            lblWelcome.Text = $"Hoş Geldiniz, {_currentUser.FirstName} {_currentUser.LastName}";
            lblUsername.Text = $"Kullanıcı: {_currentUser.Username}";
            lblEmail.Text = $"E-posta: {_currentUser.Email}";
        }

        private async void LoadAccounts()
        {
            try
            {
                _accounts = await _accountService.GetUserAccountsAsync(_currentUser.UserId);
                
                // DataGridView kolonlarını ayarla
                dgvAccounts.Columns.Clear();
                dgvAccounts.Columns.Add("AccountNumber", "Hesap Numarası");
                dgvAccounts.Columns.Add("AccountType", "Hesap Tipi");
                dgvAccounts.Columns.Add("Balance", "Bakiye");
                dgvAccounts.Columns.Add("CreatedDate", "Oluşturulma Tarihi");
                
                dgvAccounts.Columns[0].Width = 180;
                dgvAccounts.Columns[1].Width = 120;
                dgvAccounts.Columns[2].Width = 150;
                dgvAccounts.Columns[3].Width = 150;
                
                dgvAccounts.Rows.Clear();
                foreach (var account in _accounts)
                {
                    dgvAccounts.Rows.Add(
                        account.AccountNumber,
                        account.AccountType,
                        account.Balance.ToString("N2") + " ₺",
                        account.CreatedDate.ToString("dd.MM.yyyy")
                    );
                }

                if (_accounts.Count > 0)
                {
                    cmbAccounts.Items.Clear();
                    foreach (var account in _accounts)
                    {
                        cmbAccounts.Items.Add($"{account.AccountNumber} - {account.Balance:N2} ₺");
                    }
                    cmbAccounts.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hesap bilgileri yüklenirken hata oluştu: {ex.Message}", 
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            var createAccountForm = new CreateAccountForm(_currentUser.UserId);
            if (createAccountForm.ShowDialog() == DialogResult.OK)
            {
                LoadAccounts();
            }
        }

        private void btnTransfer_Click(object sender, EventArgs e)
        {
            if (cmbAccounts.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen bir hesap seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedAccount = _accounts[cmbAccounts.SelectedIndex];
            var transferForm = new TransferForm(selectedAccount);
            if (transferForm.ShowDialog() == DialogResult.OK)
            {
                LoadAccounts();
            }
        }

        private void btnTransactionHistory_Click(object sender, EventArgs e)
        {
            if (cmbAccounts.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen bir hesap seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedAccount = _accounts[cmbAccounts.SelectedIndex];
            var historyForm = new TransactionHistoryForm(selectedAccount);
            historyForm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void cmbAccounts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAccounts.SelectedIndex >= 0 && cmbAccounts.SelectedIndex < _accounts.Count)
            {
                var account = _accounts[cmbAccounts.SelectedIndex];
                lblSelectedBalance.Text = $"Seçili Hesap Bakiyesi: {account.Balance:N2} ₺";
            }
        }
    }
}

