namespace TaskManagementSystem
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelRight;
        private Label labelLoginTitle;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label labelOr;
        private Button btnRegister;
        private Label labelNoAccount;
        private CheckBox checkBoxShowPassword;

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
            panelRight = new Panel();
            checkBoxShowPassword = new CheckBox();
            labelNoAccount = new Label();
            btnRegister = new Button();
            labelOr = new Label();
            btnLogin = new Button();
            txtPassword = new TextBox();
            txtEmail = new TextBox();
            labelLoginTitle = new Label();
            panelRight.SuspendLayout();
            SuspendLayout();
            // 
            // panelRight
            // 
            panelRight.BackColor = Color.White;
            panelRight.Controls.Add(checkBoxShowPassword);
            panelRight.Controls.Add(labelNoAccount);
            panelRight.Controls.Add(btnRegister);
            panelRight.Controls.Add(labelOr);
            panelRight.Controls.Add(btnLogin);
            panelRight.Controls.Add(txtPassword);
            panelRight.Controls.Add(txtEmail);
            panelRight.Controls.Add(labelLoginTitle);
            panelRight.Dock = DockStyle.Fill;
            panelRight.Location = new Point(0, 0);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(351, 450);
            panelRight.TabIndex = 1;
            panelRight.Paint += panelRight_Paint;
            // 
            // checkBoxShowPassword
            // 
            checkBoxShowPassword.AutoSize = true;
            checkBoxShowPassword.Font = new Font("Segoe UI", 9F);
            checkBoxShowPassword.ForeColor = Color.FromArgb(64, 64, 64);
            checkBoxShowPassword.Location = new Point(40, 230);
            checkBoxShowPassword.Name = "checkBoxShowPassword";
            checkBoxShowPassword.Size = new Size(132, 24);
            checkBoxShowPassword.TabIndex = 3;
            checkBoxShowPassword.Text = "Show Password";
            checkBoxShowPassword.UseVisualStyleBackColor = true;
            checkBoxShowPassword.CheckedChanged += checkBoxShowPassword_CheckedChanged;
            // 
            // labelNoAccount
            // 
            labelNoAccount.AutoSize = true;
            labelNoAccount.Font = new Font("Segoe UI", 9F);
            labelNoAccount.ForeColor = Color.FromArgb(64, 64, 64);
            labelNoAccount.Location = new Point(70, 350);
            labelNoAccount.Name = "labelNoAccount";
            labelNoAccount.Size = new Size(187, 20);
            labelNoAccount.TabIndex = 7;
            labelNoAccount.Text = "Don't have an account yet?";
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.White;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegister.ForeColor = Color.FromArgb(0, 120, 135);
            btnRegister.Location = new Point(40, 380);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(270, 40);
            btnRegister.TabIndex = 5;
            btnRegister.Text = "Create New Account";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // labelOr
            // 
            labelOr.AutoSize = true;
            labelOr.Font = new Font("Segoe UI", 9F);
            labelOr.ForeColor = Color.FromArgb(128, 128, 128);
            labelOr.Location = new Point(165, 320);
            labelOr.Name = "labelOr";
            labelOr.Size = new Size(23, 20);
            labelOr.TabIndex = 6;
            labelOr.Text = "or";
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(0, 120, 135);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(40, 270);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(270, 40);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(245, 245, 245);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(40, 190);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '•';
            txtPassword.PlaceholderText = "Enter your password";
            txtPassword.Size = new Size(270, 30);
            txtPassword.TabIndex = 2;
            txtPassword.KeyPress += txtPassword_KeyPress;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(245, 245, 245);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.Location = new Point(40, 130);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Enter your email";
            txtEmail.Size = new Size(270, 30);
            txtEmail.TabIndex = 1;
            txtEmail.KeyPress += txtEmail_KeyPress;
            // 
            // labelLoginTitle
            // 
            labelLoginTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelLoginTitle.ForeColor = Color.FromArgb(45, 65, 90);
            labelLoginTitle.Location = new Point(40, 50);
            labelLoginTitle.Name = "labelLoginTitle";
            labelLoginTitle.Size = new Size(270, 40);
            labelLoginTitle.TabIndex = 0;
            labelLoginTitle.Text = "Login to Continue";
            labelLoginTitle.TextAlign = ContentAlignment.MiddleCenter;
            labelLoginTitle.Click += labelLoginTitle_Click;
            // 
            // LoginForm
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(351, 450);
            Controls.Add(panelRight);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Task Management System - Login";
            Load += LoginForm_Load;
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            ResumeLayout(false);
        }
    }
}