namespace bankacılıkuygulaması_v2.Forms
{
    partial class CreateAccountForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblAccountType;
        private ComboBox cmbAccountType;
        private Button btnCreate;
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
            this.lblAccountType = new Label();
            this.cmbAccountType = new ComboBox();
            this.btnCreate = new Button();
            this.btnCancel = new Button();
            this.lblMessage = new Label();
            this.SuspendLayout();
            
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitle.Location = new Point(80, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(180, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Yeni Hesap Oluştur";
            
            // lblAccountType
            this.lblAccountType.AutoSize = true;
            this.lblAccountType.Location = new Point(50, 100);
            this.lblAccountType.Name = "lblAccountType";
            this.lblAccountType.Size = new Size(70, 15);
            this.lblAccountType.TabIndex = 1;
            this.lblAccountType.Text = "Hesap Tipi:";
            
            // cmbAccountType
            this.cmbAccountType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbAccountType.FormattingEnabled = true;
            this.cmbAccountType.Location = new Point(130, 97);
            this.cmbAccountType.Name = "cmbAccountType";
            this.cmbAccountType.Size = new Size(150, 23);
            this.cmbAccountType.TabIndex = 2;
            
            // btnCreate
            this.btnCreate.BackColor = Color.FromArgb(16, 124, 16);
            this.btnCreate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnCreate.ForeColor = Color.White;
            this.btnCreate.Location = new Point(80, 150);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new Size(90, 35);
            this.btnCreate.TabIndex = 3;
            this.btnCreate.Text = "Oluştur";
            this.btnCreate.UseVisualStyleBackColor = false;
            this.btnCreate.Click += new EventHandler(this.btnCreate_Click);
            
            // btnCancel
            this.btnCancel.BackColor = Color.FromArgb(192, 0, 0);
            this.btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnCancel.ForeColor = Color.White;
            this.btnCancel.Location = new Point(190, 150);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new Size(90, 35);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "İptal";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
            
            // lblMessage
            this.lblMessage.AutoSize = true;
            this.lblMessage.Location = new Point(50, 210);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new Size(0, 15);
            this.lblMessage.TabIndex = 5;
            
            // CreateAccountForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(360, 280);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.cmbAccountType);
            this.Controls.Add(this.lblAccountType);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CreateAccountForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Yeni Hesap Oluştur";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

