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

namespace TaskManagementSystem
{
    public partial class ViewForm : Form
    {
        public ViewForm()
        {
            InitializeComponent();
            this.ActiveControl = label1;

        }
        public void ViewForm_Load(object sender, EventArgs e)
        {
            // get the id from the main form to load the data in textboxes and maked as read only
            int taskId = Form1.selectedTaskId;
            var context = new Models.TaskManagmentContext();
            var task = context.TaskItems.Include(t => t.User).Include(t => t.Category).FirstOrDefault(t => t.Id == taskId);
            if (task != null)
            {

                textBox1.Text = task.User.Name;
                textBox1.ReadOnly = true;

                textBox2.Text = task.Title;
                textBox2.ReadOnly = true;
                textBox3.Text = task.Description;
                textBox3.ReadOnly = true;
                dateTimePicker1.Value = task.DueDate;
                dateTimePicker1.Enabled = false;
                textBox4.Text = task.Priority.ToString();
                textBox4.ReadOnly = true;
                textBox4.TextAlign = HorizontalAlignment.Center;

                textBox5.Text = task.Status.ToString();
                textBox5.ReadOnly = true;
                textBox5.TextAlign = HorizontalAlignment.Center;

                textBox6.Text = task.Category.Name;
                textBox6.ReadOnly = true;
                textBox6.TextAlign = HorizontalAlignment.Center;
            }
            #region Changing Colors
            // Change colors based on Priority
            switch (task.Priority)
            {
                case Models.Priority.High:
                    textBox4.BackColor = Color.FromArgb(255, 199, 206); // Light Red
                    textBox4.ForeColor = Color.FromArgb(192, 0, 0);     // Dark Red Text
                    break;
                case Models.Priority.Medium:
                    textBox4.BackColor = Color.FromArgb(255, 243, 205); // Light Yellow
                    textBox4.ForeColor = Color.FromArgb(153, 102, 0);   // Dark Yellow Text
                    break;
                case Models.Priority.Low:
                    textBox4.BackColor = Color.FromArgb(212, 237, 255); // Light Blue
                    textBox4.ForeColor = Color.FromArgb(0, 71, 171);    // Dark Blue Text
                    break;
            }

            // Change colors based on Status
            switch (task.Status)
            {
                case Models.Status.Pending:
                    textBox5.BackColor = Color.FromArgb(255, 242, 204); // Light Yellow
                    textBox5.ForeColor = Color.FromArgb(192, 0, 0);     // Dark Red Text
                    break;
                case Models.Status.InProgress:
                    textBox5.BackColor = Color.FromArgb(217, 225, 242); // Light Blue
                    textBox5.ForeColor = Color.FromArgb(0, 71, 171);    // Dark Blue Text
                    break;
                case Models.Status.Completed:
                    textBox5.BackColor = Color.FromArgb(226, 239, 218); // Light Green
                    textBox5.ForeColor = Color.FromArgb(0, 128, 0);     // Dark Green Text
                    break;
            }

            // Optional: Also color the DueDate if it's overdue
            if (task.DueDate < DateTime.Today && task.Status != Models.Status.Completed)
            {
                dateTimePicker1.CalendarTitleBackColor = Color.LightCoral;
                dateTimePicker1.CalendarForeColor = Color.DarkRed;
            }
            #endregion
        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void ApplyingUI()
        {

        }

        private void ViewForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}
