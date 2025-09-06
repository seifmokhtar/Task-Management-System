using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TaskManagementSystem.Models;

namespace TaskManagementSystem
{
    public partial class LoginForm : Form
    {
        public static User CurrentUser { get; private set; }
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // make al/ text boxes empty
            txtEmail.Text = "";
            txtPassword.Text = "";
            txtPassword.PasswordChar = '•';
            checkBoxShowPassword.Checked = false;
            //AutoControl = 
            ActiveControl = labelLoginTitle;


        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter both email and password.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // lets suppose we have a user with email and password in data base"
            var context = new TaskManagmentContext();
            var user = context.Users.FirstOrDefault(u => u.Email == txtEmail.Text && u.Password == txtPassword.Text);
            if (user == null)
            {
                MessageBox.Show("Invalid email or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                // open main form
                CurrentUser = user;
                this.Close();
            }

        }

        private void checkBoxShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = checkBoxShowPassword.Checked ? '\0' : '•';
        }

        private void txtEmail_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Tab)
            {
                e.Handled = true;
                txtPassword.Focus();
            }
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Tab || e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                // click on login button
                btnLogin.PerformClick();
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            //var registerForm = new RegisterForm();
            //this.Hide();
            //registerForm.ShowDialog();
            //// this.Close();
            var registerForm = new RegisterForm();
            registerForm.Owner = this; // Set this form as the owner
            this.Hide(); // Hide login form
            registerForm.ShowDialog(); // Show registration form modally
            this.Show();
        }

        private void panelRight_Paint(object sender, PaintEventArgs e)
        {

        }

        private void labelLoginTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
