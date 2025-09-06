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
    public partial class AddForm : Form
    {
        public AddForm()
        {
            InitializeComponent();
            this.ActiveControl = label1;

            // add values of category names to combo box
            var context = new Models.TaskManagmentContext();
            var categories = context.Categories.OrderBy(c => c.Name).ToList();
            comboBox1.Items.Insert(0, "Select Category");
            comboBox1.SelectedIndex = 0;
            foreach (var category in categories)
            {
                comboBox1.Items.Add(category.Name);
            }
            comboBox1.SelectedIndex = 0;
            var users = context.Users.OrderBy(u => u.Name).ToList();
            // if user type is admin then add users to combo box
            if (LoginForm.CurrentUser.UserType == UserType.Admin)
            {
                comboBox1.Enabled = true;
                comboBox2.Items.Insert(0, "Select User");
                comboBox2.SelectedIndex = 0;
                foreach (var user in users)
                {
                    // skip adding admin to the combo box
                    if (user.UserType == UserType.Admin) continue;
                    comboBox2.Items.Add(user.Name);
                }
            }
            else
            {
                comboBox2.Items.Add(LoginForm.CurrentUser.Name);
                comboBox2.SelectedIndex = 0;
                comboBox2.Enabled = false;
                ActiveControl = textBox2;

            }

        }

        private void AddForm_Load(object sender, EventArgs e)
        {


        }

        private void button1_Click(object sender, EventArgs e)
        {
            comboBox2.SelectedIndex = 0;
            textBox2.Clear();
            textBox3.Clear();
            comboBox1.SelectedIndex = 0;
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var context = new Models.TaskManagmentContext();
            var user = new Models.User();
            var category = new Models.Category();
            int count = 0; // if it's four then add to database
            string userName = comboBox2.SelectedItem.ToString();
            string title = textBox2.Text;
            string description = textBox3.Text;
            // get category by name from combo box
            string categoryName = comboBox1.SelectedItem.ToString();

            if (!string.IsNullOrEmpty(userName) && comboBox2.SelectedIndex != 0)
            {
                user = context.Users.FirstOrDefault(u => u.Name == userName);
                if (user != null)
                {
                    count++;
                }
                else
                {
                    MessageBox.Show("User not found");
                }
            }
            if (LoginForm.CurrentUser.UserType != UserType.Admin)
            {
                user = context.Users.FirstOrDefault(u => u.Name == LoginForm.CurrentUser.Name);
                if (user != null)
                {
                    count++;
                }
                else
                {
                    MessageBox.Show("User not found");
                }
            }

            if (!string.IsNullOrEmpty(title))
            {
                count++;
            }

            if (!string.IsNullOrEmpty(description))
            {
                count++;
            }

            // make sure category is selected and not the default value index 0
            if (comboBox1.SelectedIndex != 0)
            {
                category = context.Categories.FirstOrDefault(c => c.Name == categoryName);
                if (category != null)
                {
                    count++;
                }
                else
                {
                    MessageBox.Show("Category not found");
                }
            }
            //else
            //{
            //    MessageBox.Show("Please select a category");
            //}


            Priority priority = Priority.Low;
            Status status = Status.Pending;
            if (radioButton1.Checked) priority = Models.Priority.High;
            else if (radioButton2.Checked) priority = Models.Priority.Medium;
            else if (radioButton3.Checked) priority = Models.Priority.Low;

            if (radioButton4.Checked) status = Models.Status.Completed;
            else if (radioButton5.Checked) status = Models.Status.InProgress;
            else if (radioButton6.Checked) status = Models.Status.Pending;

            if (count == 4)
            {
                var task = new TaskItem()
                {
                    Title = title,
                    Description = description,
                    DueDate = dateTimePicker1.Value,
                    Priority = priority,
                    Status = status,
                    UserId = user.Id,
                    CategoryId = category.Id

                };
                context.TaskItems.Add(task);
                context.SaveChanges();
                MessageBox.Show("Task added successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                comboBox2.SelectedIndex = 0;
                textBox2.Clear();
                textBox3.Clear();
                comboBox1.SelectedIndex = 0;
                this.Close();


            }
            else
            {
                MessageBox.Show("Please fill all required fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}
