namespace bankacılıkuygulaması_v2.Forms
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblUsername;
        private Label lblPassword;
        private Label lblPasswordConfirm;
        private Label lblEmail;
        private Label lblFirstName;
        private Label lblLastName;
        private Label lblTCKN;
        private Label lblPhone;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtPasswordConfirm;
        private TextBox txtEmail;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtTCKN;
        private TextBox txtPhone;
        private Button btnRegister;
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
            this.lblUsername = new Label();
            this.lblPassword = new Label();
            this.lblPasswordConfirm = new Label();
            this.lblEmail = new Label();
            this.lblFirstName = new Label();
            this.lblLastName = new Label();
            this.lblTCKN = new Label();
            this.lblPhone = new Label();
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.txtPasswordConfirm = new TextBox();
            this.txtEmail = new TextBox();
            this.txtFirstName = new TextBox();
            this.txtLastName = new TextBox();
            this.txtTCKN = new TextBox();
            this.txtPhone = new TextBox();
            this.btnRegister = new Button();
            this.btnCancel = new Button();
            this.lblMessage = new Label();
            this.SuspendLayout();
            
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitle.Location = new Point(150, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(200, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Yeni Kullanıcı Kaydı";
            
            // lblUsername
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new Point(30, 70);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new Size(73, 15);
            this.lblUsername.TabIndex = 1;
            this.lblUsername.Text = "Kullanıcı Adı:";
            
            // txtUsername
            this.txtUsername.Location = new Point(150, 67);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new Size(200, 23);
            this.txtUsername.TabIndex = 2;
            
            // lblPassword
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new Point(30, 105);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new Size(36, 15);
            this.lblPassword.TabIndex = 3;
            this.lblPassword.Text = "Şifre:";
            
            // txtPassword
            this.txtPassword.Location = new Point(150, 102);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new Size(200, 23);
            this.txtPassword.TabIndex = 4;
            
            // lblPasswordConfirm
            this.lblPasswordConfirm.AutoSize = true;
            this.lblPasswordConfirm.Location = new Point(30, 140);
            this.lblPasswordConfirm.Name = "lblPasswordConfirm";
            this.lblPasswordConfirm.Size = new Size(70, 15);
            this.lblPasswordConfirm.TabIndex = 5;
            this.lblPasswordConfirm.Text = "Şifre Tekrar:";
            
            // txtPasswordConfirm
            this.txtPasswordConfirm.Location = new Point(150, 137);
            this.txtPasswordConfirm.Name = "txtPasswordConfirm";
            this.txtPasswordConfirm.PasswordChar = '*';
            this.txtPasswordConfirm.Size = new Size(200, 23);
            this.txtPasswordConfirm.TabIndex = 6;
            
            // lblEmail
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new Point(30, 175);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new Size(45, 15);
            this.lblEmail.TabIndex = 7;
            this.lblEmail.Text = "E-posta:";
            
            // txtEmail
            this.txtEmail.Location = new Point(150, 172);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new Size(200, 23);
            this.txtEmail.TabIndex = 8;
            
            // lblFirstName
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Location = new Point(30, 210);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new Size(28, 15);
            this.lblFirstName.TabIndex = 9;
            this.lblFirstName.Text = "Ad:";
            
            // txtFirstName
            this.txtFirstName.Location = new Point(150, 207);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new Size(200, 23);
            this.txtFirstName.TabIndex = 10;
            
            // lblLastName
            this.lblLastName.AutoSize = true;
            this.lblLastName.Location = new Point(30, 245);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new Size(50, 15);
            this.lblLastName.TabIndex = 11;
            this.lblLastName.Text = "Soyad:";
            
            // txtLastName
            this.txtLastName.Location = new Point(150, 242);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new Size(200, 23);
            this.txtLastName.TabIndex = 12;
            
            // lblTCKN
            this.lblTCKN.AutoSize = true;
            this.lblTCKN.Location = new Point(30, 280);
            this.lblTCKN.Name = "lblTCKN";
            this.lblTCKN.Size = new Size(40, 15);
            this.lblTCKN.TabIndex = 13;
            this.lblTCKN.Text = "TCKN:";
            
            // txtTCKN
            this.txtTCKN.Location = new Point(150, 277);
            this.txtTCKN.Name = "txtTCKN";
            this.txtTCKN.Size = new Size(200, 23);
            this.txtTCKN.TabIndex = 14;
            
            // lblPhone
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new Point(30, 315);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new Size(50, 15);
            this.lblPhone.TabIndex = 15;
            this.lblPhone.Text = "Telefon:";
            
            // txtPhone
            this.txtPhone.Location = new Point(150, 312);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new Size(200, 23);
            this.txtPhone.TabIndex = 16;
            
            // btnRegister
            this.btnRegister.BackColor = Color.FromArgb(16, 124, 16);
            this.btnRegister.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnRegister.ForeColor = Color.White;
            this.btnRegister.Location = new Point(150, 360);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new Size(90, 35);
            this.btnRegister.TabIndex = 17;
            this.btnRegister.Text = "Kayıt Ol";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new EventHandler(this.btnRegister_Click);
            
            // btnCancel
            this.btnCancel.BackColor = Color.FromArgb(192, 0, 0);
            this.btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnCancel.ForeColor = Color.White;
            this.btnCancel.Location = new Point(260, 360);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new Size(90, 35);
            this.btnCancel.TabIndex = 18;
            this.btnCancel.Text = "İptal";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
            
            // lblMessage
            this.lblMessage.AutoSize = true;
            this.lblMessage.Location = new Point(30, 410);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new Size(0, 15);
            this.lblMessage.TabIndex = 19;
            
            // RegisterForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(400, 450);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtTCKN);
            this.Controls.Add(this.lblTCKN);
            this.Controls.Add(this.txtLastName);
            this.Controls.Add(this.lblLastName);
            this.Controls.Add(this.txtFirstName);
            this.Controls.Add(this.lblFirstName);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtPasswordConfirm);
            this.Controls.Add(this.lblPasswordConfirm);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RegisterForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Dijital Bankacılık - Kayıt";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

