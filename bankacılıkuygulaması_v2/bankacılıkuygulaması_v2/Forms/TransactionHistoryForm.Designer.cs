namespace bankacılıkuygulaması_v2.Forms
{
    partial class TransactionHistoryForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblAccountInfo;
        private DataGridView dgvTransactions;
        private Label lblTransactionCount;
        private Button btnRefresh;
        private Button btnClose;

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
            this.lblTitle = new Label();
            this.lblAccountInfo = new Label();
            this.dgvTransactions = new DataGridView();
            this.lblTransactionCount = new Label();
            this.btnRefresh = new Button();
            this.btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).BeginInit();
            this.SuspendLayout();
            
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitle.Location = new Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(140, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "İşlem Geçmişi";
            
            // lblAccountInfo
            this.lblAccountInfo.AutoSize = true;
            this.lblAccountInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblAccountInfo.Location = new Point(20, 60);
            this.lblAccountInfo.Name = "lblAccountInfo";
            this.lblAccountInfo.Size = new Size(0, 19);
            this.lblAccountInfo.TabIndex = 1;
            
            // dgvTransactions
            this.dgvTransactions.AllowUserToAddRows = false;
            this.dgvTransactions.AllowUserToDeleteRows = false;
            this.dgvTransactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTransactions.Location = new Point(20, 100);
            this.dgvTransactions.Name = "dgvTransactions";
            this.dgvTransactions.ReadOnly = true;
            this.dgvTransactions.Size = new Size(900, 400);
            this.dgvTransactions.TabIndex = 2;
            
            // lblTransactionCount
            this.lblTransactionCount.AutoSize = true;
            this.lblTransactionCount.Location = new Point(20, 520);
            this.lblTransactionCount.Name = "lblTransactionCount";
            this.lblTransactionCount.Size = new Size(0, 15);
            this.lblTransactionCount.TabIndex = 3;
            
            // btnRefresh
            this.btnRefresh.BackColor = Color.FromArgb(0, 120, 215);
            this.btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnRefresh.ForeColor = Color.White;
            this.btnRefresh.Location = new Point(750, 515);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new Size(80, 35);
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Text = "Yenile";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new EventHandler(this.btnRefresh_Click);
            
            // btnClose
            this.btnClose.BackColor = Color.FromArgb(192, 0, 0);
            this.btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnClose.ForeColor = Color.White;
            this.btnClose.Location = new Point(840, 515);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new Size(80, 35);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Kapat";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new EventHandler(this.btnClose_Click);
            
            // TransactionHistoryForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(940, 570);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.lblTransactionCount);
            this.Controls.Add(this.dgvTransactions);
            this.Controls.Add(this.lblAccountInfo);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "TransactionHistoryForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "İşlem Geçmişi";
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

