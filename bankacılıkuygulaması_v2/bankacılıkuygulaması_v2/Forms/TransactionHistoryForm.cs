using bankacılıkuygulaması_v2.Business.Services;
using bankacılıkuygulaması_v2.Data;
using bankacılıkuygulaması_v2.Data.Repository;
using bankacılıkuygulaması_v2.Models;

namespace bankacılıkuygulaması_v2.Forms
{
    public partial class TransactionHistoryForm : Form
    {
        private readonly Account _account;
        private readonly ITransactionService _transactionService;

        public TransactionHistoryForm(Account account)
        {
            InitializeComponent();
            _account = account;

            // Dependency Injection
            var context = new BankingDbContext();
            var transactionRepository = new TransactionRepository(context);
            var accountRepository = new AccountRepository(context);
            
            _transactionService = new TransactionService(transactionRepository, accountRepository);

            LoadTransactionHistory();
        }

        private async void LoadTransactionHistory()
        {
            try
            {
                lblAccountInfo.Text = $"Hesap: {_account.AccountNumber} - Bakiye: {_account.Balance:N2} ₺";

                var transactions = await _transactionService.GetAccountTransactionsAsync(_account.AccountId);

                // DataGridView kolonlarını ayarla
                dgvTransactions.Columns.Clear();
                dgvTransactions.Columns.Add("TransactionDate", "Tarih");
                dgvTransactions.Columns.Add("TransactionType", "İşlem Tipi");
                dgvTransactions.Columns.Add("ToAccountNumber", "Alıcı Hesap");
                dgvTransactions.Columns.Add("Amount", "Tutar");
                dgvTransactions.Columns.Add("BalanceAfterTransaction", "İşlem Sonrası Bakiye");
                dgvTransactions.Columns.Add("Description", "Açıklama");
                dgvTransactions.Columns.Add("Status", "Durum");
                
                dgvTransactions.Columns[0].Width = 150;
                dgvTransactions.Columns[1].Width = 120;
                dgvTransactions.Columns[2].Width = 150;
                dgvTransactions.Columns[3].Width = 120;
                dgvTransactions.Columns[4].Width = 150;
                dgvTransactions.Columns[5].Width = 200;
                dgvTransactions.Columns[6].Width = 100;
                
                dgvTransactions.Rows.Clear();
                foreach (var transaction in transactions)
                {
                    dgvTransactions.Rows.Add(
                        transaction.TransactionDate.ToString("dd.MM.yyyy HH:mm"),
                        transaction.TransactionType,
                        transaction.ToAccountNumber ?? "-",
                        transaction.Amount.ToString("N2") + " ₺",
                        transaction.BalanceAfterTransaction.ToString("N2") + " ₺",
                        transaction.Description ?? "-",
                        transaction.Status
                    );
                }

                lblTransactionCount.Text = $"Toplam İşlem Sayısı: {transactions.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"İşlem geçmişi yüklenirken hata oluştu: {ex.Message}", 
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadTransactionHistory();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

