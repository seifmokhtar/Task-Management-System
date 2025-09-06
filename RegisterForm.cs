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
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            // Make all text boxes empty
            txtFullName.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";
            txtConfirmPassword.Text = "";
            txtPassword.PasswordChar = '•';
            txtConfirmPassword.PasswordChar = '•';
            checkBoxShowPassword.Checked = false;
            ActiveControl = labelTitle;

        }

        private void checkBoxShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            // Toggle password visibility
            txtPassword.PasswordChar = checkBoxShowPassword.Checked ? '\0' : '•';
            txtConfirmPassword.PasswordChar = checkBoxShowPassword.Checked ? '\0' : '•';
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Close the registration form and return to the login form
            //var loginForm = new LoginForm();
            //loginForm.Show();
            this.Close();

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // lets make email and user name unique to confirm that user is not already registered
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) || string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string userName = txtFullName.Text;
            string email = txtEmail.Text;
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            var context = new TaskManagmentContext();

            var existingEmail = context.Users.FirstOrDefault(u => u.Email == email);

            var existingUserName = context.Users.FirstOrDefault(u => u.Name == userName);
            if (existingEmail != null)
            {
                MessageBox.Show("This email is already registered. Please use a different email.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (existingUserName != null)
            {
                MessageBox.Show("This user name is already registered. Please use a different user name.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var newUser = new User
            {
                Name = userName,
                Email = email,
                Password = password,
                UserType = UserType.User
            };
            context.Users.Add(newUser);
            context.SaveChanges();
            MessageBox.Show("Registration successful! You can now log in with your credentials.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //var loginForm = new LoginForm();
            //loginForm.ShowDialog();
            //loginForm.Show();
            this.Close();



        }

        private void txtFullName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Tab)
            {
                e.Handled = true;
                txtEmail.Focus();
            }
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
            if (e.KeyChar == (char)Keys.Tab)
            {
                e.Handled = true;
                txtConfirmPassword.Focus();
            }
        }

        private void txtConfirmPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Tab || e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                // click on register button

                btnRegister.PerformClick();
            }
        }

        private void labelTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
