namespace bankacılıkuygulaması_v2.Forms
{
    partial class TransferForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblFromAccount;
        private Label lblBalance;
        private Label lblToAccountNumber;
        private Label lblAmount;
        private Label lblDescription;
        private TextBox txtToAccountNumber;
        private TextBox txtAmount;
        private TextBox txtDescription;
        private Button btnTransfer;
        private Button btnCancel;
        private Label lblMessage;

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
            this.lblFromAccount = new Label();
            this.lblBalance = new Label();
            this.lblToAccountNumber = new Label();
            this.lblAmount = new Label();
            this.lblDescription = new Label();
            this.txtToAccountNumber = new TextBox();
            this.txtAmount = new TextBox();
            this.txtDescription = new TextBox();
            this.btnTransfer = new Button();
            this.btnCancel = new Button();
            this.lblMessage = new Label();
            this.SuspendLayout();
            
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitle.Location = new Point(120, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(130, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Para Transferi";
            
            // lblFromAccount
            this.lblFromAccount.AutoSize = true;
            this.lblFromAccount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblFromAccount.Location = new Point(30, 70);
            this.lblFromAccount.Name = "lblFromAccount";
            this.lblFromAccount.Size = new Size(0, 19);
            this.lblFromAccount.TabIndex = 1;
            
            // lblBalance
            this.lblBalance.AutoSize = true;
            this.lblBalance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblBalance.ForeColor = Color.FromArgb(0, 120, 215);
            this.lblBalance.Location = new Point(30, 100);
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.Size = new Size(0, 19);
            this.lblBalance.TabIndex = 2;
            
            // lblToAccountNumber
            this.lblToAccountNumber.AutoSize = true;
            this.lblToAccountNumber.Location = new Point(30, 140);
            this.lblToAccountNumber.Name = "lblToAccountNumber";
            this.lblToAccountNumber.Size = new Size(110, 15);
            this.lblToAccountNumber.TabIndex = 3;
            this.lblToAccountNumber.Text = "Alıcı Hesap Numarası:";
            
            // txtToAccountNumber
            this.txtToAccountNumber.Font = new Font("Segoe UI", 10F);
            this.txtToAccountNumber.Location = new Point(150, 137);
            this.txtToAccountNumber.MaxLength = 20;
            this.txtToAccountNumber.Name = "txtToAccountNumber";
            this.txtToAccountNumber.Size = new Size(200, 25);
            this.txtToAccountNumber.TabIndex = 4;
            
            // lblAmount
            this.lblAmount.AutoSize = true;
            this.lblAmount.Location = new Point(30, 180);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new Size(40, 15);
            this.lblAmount.TabIndex = 5;
            this.lblAmount.Text = "Tutar:";
            
            // txtAmount
            this.txtAmount.Font = new Font("Segoe UI", 10F);
            this.txtAmount.Location = new Point(150, 177);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new Size(200, 25);
            this.txtAmount.TabIndex = 6;
            
            // lblDescription
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new Point(30, 220);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new Size(65, 15);
            this.lblDescription.TabIndex = 7;
            this.lblDescription.Text = "Açıklama:";
            
            // txtDescription
            this.txtDescription.Font = new Font("Segoe UI", 10F);
            this.txtDescription.Location = new Point(150, 217);
            this.txtDescription.MaxLength = 500;
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new Size(200, 60);
            this.txtDescription.TabIndex = 8;
            
            // btnTransfer
            this.btnTransfer.BackColor = Color.FromArgb(0, 120, 215);
            this.btnTransfer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnTransfer.ForeColor = Color.White;
            this.btnTransfer.Location = new Point(150, 300);
            this.btnTransfer.Name = "btnTransfer";
            this.btnTransfer.Size = new Size(90, 35);
            this.btnTransfer.TabIndex = 9;
            this.btnTransfer.Text = "Transfer Et";
            this.btnTransfer.UseVisualStyleBackColor = false;
            this.btnTransfer.Click += new EventHandler(this.btnTransfer_Click);
            
            // btnCancel
            this.btnCancel.BackColor = Color.FromArgb(192, 0, 0);
            this.btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnCancel.ForeColor = Color.White;
            this.btnCancel.Location = new Point(260, 300);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new Size(90, 35);
            this.btnCancel.TabIndex = 10;
            this.btnCancel.Text = "İptal";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
            
            // lblMessage
            this.lblMessage.AutoSize = true;
            this.lblMessage.Location = new Point(30, 350);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new Size(0, 15);
            this.lblMessage.TabIndex = 11;
            
            // TransferForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(400, 400);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnTransfer);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.txtToAccountNumber);
            this.Controls.Add(this.lblToAccountNumber);
            this.Controls.Add(this.lblBalance);
            this.Controls.Add(this.lblFromAccount);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TransferForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Para Transferi";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

