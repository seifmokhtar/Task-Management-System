using Microsoft.EntityFrameworkCore;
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
    public partial class UpdateForm : Form
    {
        string tempName;
        string tempTitle;
        string tempDescription;
        DateTime tempDueDate;
        string tempCategory;
        Models.Priority tempPriority;
        Models.Status tempStatus;

        public UpdateForm()
        {
            InitializeComponent();
            //if (LoginForm.CurrentUser.UserType == UserType.User)
            //{
            //    comboBox2.SelectedItem = LoginForm.CurrentUser.Name;
            //    comboBox2.Enabled = false;
            //    ActiveControl = textBox2;
            //}
            // add values of category names to combo box
            var context = new Models.TaskManagmentContext();
            var categories = context.Categories.OrderBy(c => c.Name).ToList();
            comboBox1.Items.Insert(0, "Select Category");

            foreach (var category in categories)
            {
                comboBox1.Items.Add(category.Name);
            }
            var users = context.Users.OrderBy(u => u.Name).ToList();
            // if user type is admin then add users to combo box
            if (LoginForm.CurrentUser.UserType == UserType.Admin)
            {
                comboBox1.Enabled = true;
                comboBox2.Items.Insert(0, "Select User");
                //comboBox2.SelectedIndex = 0;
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

        public void UpdateForm_Load(object sender, EventArgs e)
        {
            // get the id from the main form to load the data in textboxes and maked as read only
            int taskId = Form1.selectedTaskId;
            var context = new Models.TaskManagmentContext();
            var task = context.TaskItems.Include(t => t.User).Include(t => t.Category).FirstOrDefault(t => t.Id == taskId);
            if (task != null)
            {
                comboBox2.SelectedItem = task.User.Name;

                textBox2.PlaceholderText = task.Title;

                textBox3.PlaceholderText = task.Description;

                dateTimePicker1.Value = task.DueDate;

                // make the selected category in combo box = task.Category.Name

                comboBox1.SelectedItem = task.Category.Name;

                //textBox6.PlaceholderText = task.Category.Name;

                switch (task.Priority)
                {
                    case Models.Priority.Low:
                        radioButton3.Checked = true;
                        break;
                    case Models.Priority.Medium:
                        radioButton2.Checked = true;
                        break;

                    case Models.Priority.High:
                        radioButton1.Checked = true;
                        break;
                }

                switch (task.Status)
                {
                    case Models.Status.Pending:
                        radioButton6.Checked = true;
                        break;
                    case Models.Status.InProgress:
                        radioButton5.Checked = true;
                        break;
                    case Models.Status.Completed:
                        radioButton4.Checked = true;
                        break;
                }
                // Store the original values in temporary variables
                tempName = task.User.Name;
                tempTitle = task.Title;
                tempDescription = task.Description;
                tempDueDate = task.DueDate;
                tempCategory = task.Category.Name;
                tempPriority = task.Priority;
                tempStatus = task.Status;
            }
            this.ActiveControl = label1;


        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Close the form without saving changes
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Save changes and close the form
            int taskId = Form1.selectedTaskId;
            var context = new Models.TaskManagmentContext();
            var task = context.TaskItems.Include(t => t.User).Include(t => t.Category).FirstOrDefault(t => t.Id == taskId);
            if (task != null)
            {
                // Update only if the value has changed
                // Update user if changed and if admin
                if (LoginForm.CurrentUser.UserType == UserType.Admin)
                {
                    if (comboBox2.SelectedIndex > 0)
                    {
                        var user = context.Users.FirstOrDefault(u => u.Name == comboBox2.SelectedItem.ToString());
                        if (user != null)
                        {
                            task.UserId = user.Id;
                        }
            
                    }
                    else
                    {
                        MessageBox.Show("Please select a valid user name.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                // if user is normal user then set the user id to current user id
                else
                {
                    task.UserId = LoginForm.CurrentUser.Id;
                }

                //if (!string.IsNullOrWhiteSpace(textBox1.Text))
                //{
                //    var user = context.Users.FirstOrDefault(u => u.Name == textBox1.Text);
                //    if (user != null)
                //    {
                //        task.UserId = user.Id;
                //    }
                //    else
                //    {
                //        MessageBox.Show("User not found. Please enter a valid user name.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //        return;
                //    }
                //}
                if (!string.IsNullOrWhiteSpace(textBox2.Text))
                {
                    task.Title = textBox2.Text;
                }
                if (!string.IsNullOrWhiteSpace(textBox3.Text))
                {
                    task.Description = textBox3.Text;
                }

                task.DueDate = dateTimePicker1.Value;
                // Update category if changed
                if (comboBox1.SelectedIndex > 0)
                {
                    task.CategoryId = context.Categories.FirstOrDefault(c => c.Name == comboBox1.SelectedItem.ToString()).Id;

                }
                else
                {
                    // warning msg to make him seclet cateogry from combo box

                    MessageBox.Show("Please Select category name.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Models.Priority selectedPriority = tempPriority;
                if (radioButton1.Checked) selectedPriority = Models.Priority.High;
                else if (radioButton2.Checked) selectedPriority = Models.Priority.Medium;
                else if (radioButton3.Checked) selectedPriority = Models.Priority.Low;

                task.Priority = selectedPriority;

                Models.Status selectedStatus = tempStatus;
                if (radioButton4.Checked) selectedStatus = Models.Status.Completed;
                else if (radioButton5.Checked) selectedStatus = Models.Status.InProgress;
                else if (radioButton6.Checked) selectedStatus = Models.Status.Pending;

                task.Status = selectedStatus;

                context.SaveChanges();
                MessageBox.Show("Task updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void UpdateForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}
