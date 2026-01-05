namespace bankacılıkuygulaması_v2.Forms
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblWelcome;
        private Label lblUsername;
        private Label lblEmail;
        private Label lblAccounts;
        private DataGridView dgvAccounts;
        private Label lblSelectAccount;
        private ComboBox cmbAccounts;
        private Label lblSelectedBalance;
        private Button btnCreateAccount;
        private Button btnTransfer;
        private Button btnTransactionHistory;
        private Button btnLogout;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblWelcome = new Label();
            this.lblUsername = new Label();
            this.lblEmail = new Label();
            this.lblAccounts = new Label();
            this.dgvAccounts = new DataGridView();
            this.lblSelectAccount = new Label();
            this.cmbAccounts = new ComboBox();
            this.lblSelectedBalance = new Label();
            this.btnCreateAccount = new Button();
            this.btnTransfer = new Button();
            this.btnTransactionHistory = new Button();
            this.btnLogout = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccounts)).BeginInit();
            this.SuspendLayout();
            
            // lblWelcome
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblWelcome.Location = new Point(20, 20);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new Size(0, 25);
            this.lblWelcome.TabIndex = 0;
            
            // lblUsername
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new Point(20, 55);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new Size(0, 15);
            this.lblUsername.TabIndex = 1;
            
            // lblEmail
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new Point(20, 80);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new Size(0, 15);
            this.lblEmail.TabIndex = 2;
            
            // lblAccounts
            this.lblAccounts.AutoSize = true;
            this.lblAccounts.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblAccounts.Location = new Point(20, 120);
            this.lblAccounts.Name = "lblAccounts";
            this.lblAccounts.Size = new Size(120, 21);
            this.lblAccounts.TabIndex = 3;
            this.lblAccounts.Text = "Hesaplarım:";
            
            // dgvAccounts
            this.dgvAccounts.AllowUserToAddRows = false;
            this.dgvAccounts.AllowUserToDeleteRows = false;
            this.dgvAccounts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAccounts.Location = new Point(20, 150);
            this.dgvAccounts.Name = "dgvAccounts";
            this.dgvAccounts.ReadOnly = true;
            this.dgvAccounts.Size = new Size(600, 150);
            this.dgvAccounts.TabIndex = 4;
            
            // lblSelectAccount
            this.lblSelectAccount.AutoSize = true;
            this.lblSelectAccount.Location = new Point(20, 320);
            this.lblSelectAccount.Name = "lblSelectAccount";
            this.lblSelectAccount.Size = new Size(78, 15);
            this.lblSelectAccount.TabIndex = 5;
            this.lblSelectAccount.Text = "Hesap Seçiniz:";
            
            // cmbAccounts
            this.cmbAccounts.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbAccounts.FormattingEnabled = true;
            this.cmbAccounts.Location = new Point(120, 317);
            this.cmbAccounts.Name = "cmbAccounts";
            this.cmbAccounts.Size = new Size(300, 23);
            this.cmbAccounts.TabIndex = 6;
            this.cmbAccounts.SelectedIndexChanged += new EventHandler(this.cmbAccounts_SelectedIndexChanged);
            
            // lblSelectedBalance
            this.lblSelectedBalance.AutoSize = true;
            this.lblSelectedBalance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblSelectedBalance.ForeColor = Color.FromArgb(0, 120, 215);
            this.lblSelectedBalance.Location = new Point(20, 350);
            this.lblSelectedBalance.Name = "lblSelectedBalance";
            this.lblSelectedBalance.Size = new Size(0, 19);
            this.lblSelectedBalance.TabIndex = 7;
            
            // btnCreateAccount
            this.btnCreateAccount.BackColor = Color.FromArgb(16, 124, 16);
            this.btnCreateAccount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnCreateAccount.ForeColor = Color.White;
            this.btnCreateAccount.Location = new Point(20, 390);
            this.btnCreateAccount.Name = "btnCreateAccount";
            this.btnCreateAccount.Size = new Size(140, 40);
            this.btnCreateAccount.TabIndex = 8;
            this.btnCreateAccount.Text = "Yeni Hesap Oluştur";
            this.btnCreateAccount.UseVisualStyleBackColor = false;
            this.btnCreateAccount.Click += new EventHandler(this.btnCreateAccount_Click);
            
            // btnTransfer
            this.btnTransfer.BackColor = Color.FromArgb(0, 120, 215);
            this.btnTransfer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnTransfer.ForeColor = Color.White;
            this.btnTransfer.Location = new Point(180, 390);
            this.btnTransfer.Name = "btnTransfer";
            this.btnTransfer.Size = new Size(140, 40);
            this.btnTransfer.TabIndex = 9;
            this.btnTransfer.Text = "Para Transferi";
            this.btnTransfer.UseVisualStyleBackColor = false;
            this.btnTransfer.Click += new EventHandler(this.btnTransfer_Click);
            
            // btnTransactionHistory
            this.btnTransactionHistory.BackColor = Color.FromArgb(255, 140, 0);
            this.btnTransactionHistory.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnTransactionHistory.ForeColor = Color.White;
            this.btnTransactionHistory.Location = new Point(340, 390);
            this.btnTransactionHistory.Name = "btnTransactionHistory";
            this.btnTransactionHistory.Size = new Size(140, 40);
            this.btnTransactionHistory.TabIndex = 10;
            this.btnTransactionHistory.Text = "İşlem Geçmişi";
            this.btnTransactionHistory.UseVisualStyleBackColor = false;
            this.btnTransactionHistory.Click += new EventHandler(this.btnTransactionHistory_Click);
            
            // btnLogout
            this.btnLogout.BackColor = Color.FromArgb(192, 0, 0);
            this.btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnLogout.ForeColor = Color.White;
            this.btnLogout.Location = new Point(500, 390);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new Size(120, 40);
            this.btnLogout.TabIndex = 11;
            this.btnLogout.Text = "Çıkış Yap";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new EventHandler(this.btnLogout_Click);
            
            // DashboardForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(640, 450);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnTransactionHistory);
            this.Controls.Add(this.btnTransfer);
            this.Controls.Add(this.btnCreateAccount);
            this.Controls.Add(this.lblSelectedBalance);
            this.Controls.Add(this.cmbAccounts);
            this.Controls.Add(this.lblSelectAccount);
            this.Controls.Add(this.dgvAccounts);
            this.Controls.Add(this.lblAccounts);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.lblWelcome);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "DashboardForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Dijital Bankacılık - Ana Sayfa";
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccounts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

