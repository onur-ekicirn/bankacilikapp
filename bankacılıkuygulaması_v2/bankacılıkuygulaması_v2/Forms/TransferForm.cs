using bankacılıkuygulaması_v2.Business.Services;
using bankacılıkuygulaması_v2.Data;
using bankacılıkuygulaması_v2.Data.Repository;
using bankacılıkuygulaması_v2.Models;

namespace bankacılıkuygulaması_v2.Forms
{
    public partial class TransferForm : Form
    {
        private readonly Account _fromAccount;
        private readonly ITransactionService _transactionService;
        private readonly IAccountService _accountService;

        public TransferForm(Account fromAccount)
        {
            InitializeComponent();
            _fromAccount = fromAccount;

            // Dependency Injection
            var context = new BankingDbContext();
            var transactionRepository = new TransactionRepository(context);
            var accountRepository = new AccountRepository(context);
            
            _transactionService = new TransactionService(transactionRepository, accountRepository);
            _accountService = new AccountService(accountRepository);

            LoadAccountInfo();
        }

        private void LoadAccountInfo()
        {
            lblFromAccount.Text = $"Gönderen Hesap: {_fromAccount.AccountNumber}";
            lblBalance.Text = $"Mevcut Bakiye: {_fromAccount.Balance:N2} ₺";
        }

        private async void btnTransfer_Click(object sender, EventArgs e)
        {
            try
            {
                btnTransfer.Enabled = false;
                lblMessage.Text = "Transfer yapılıyor...";
                lblMessage.ForeColor = Color.Blue;

                if (string.IsNullOrWhiteSpace(txtToAccountNumber.Text))
                {
                    lblMessage.Text = "Lütfen alıcı hesap numarasını giriniz.";
                    lblMessage.ForeColor = Color.Red;
                    btnTransfer.Enabled = true;
                    return;
                }

                if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
                {
                    lblMessage.Text = "Lütfen geçerli bir tutar giriniz.";
                    lblMessage.ForeColor = Color.Red;
                    btnTransfer.Enabled = true;
                    return;
                }

                if (amount > _fromAccount.Balance)
                {
                    lblMessage.Text = "Yetersiz bakiye!";
                    lblMessage.ForeColor = Color.Red;
                    btnTransfer.Enabled = true;
                    return;
                }

                // Alıcı hesabı kontrol et
                var toAccount = await _accountService.GetAccountByNumberAsync(txtToAccountNumber.Text.Trim());
                if (toAccount == null)
                {
                    lblMessage.Text = "Alıcı hesap bulunamadı!";
                    lblMessage.ForeColor = Color.Red;
                    btnTransfer.Enabled = true;
                    return;
                }

                // Transfer işlemi
                await _transactionService.TransferMoneyAsync(
                    _fromAccount.AccountId,
                    txtToAccountNumber.Text.Trim(),
                    amount,
                    txtDescription.Text.Trim()
                );

                lblMessage.Text = "Transfer başarıyla tamamlandı!";
                lblMessage.ForeColor = Color.Green;

                MessageBox.Show($"Transfer başarıyla tamamlandı!\n\nAlıcı: {txtToAccountNumber.Text}\nTutar: {amount:N2} ₺", 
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
                btnTransfer.Enabled = true;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}

