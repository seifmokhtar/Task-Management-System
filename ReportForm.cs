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
    public partial class ReportForm : Form
    {
        public ReportForm()
        {
            InitializeComponent();
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {

            label2.Location = new Point((this.ClientSize.Width - label2.Width) / 2, 20);
            ActiveControl = label1;

            var selectedTaskId = Form1.selectedTaskId;
            var context = new Models.TaskManagmentContext();
            var task = context.TaskItems.FirstOrDefault(t => t.Id == selectedTaskId);
            if (task != null)
            {
                if(!string.IsNullOrEmpty(task.Report))
                {
                    textBox1.Text = task.Report;
                }
                else
                {
                    textBox1.PlaceholderText = "Enter your report here...";
                }
            }

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            this.Close();

        }

        private void buttonGenerate_Click(object sender, EventArgs e)
        {
            int selectedTaskId = Form1.selectedTaskId;
            var context = new Models.TaskManagmentContext();
            var task = context.TaskItems.FirstOrDefault(t => t.Id == selectedTaskId);
            if (task != null)
            {
                if(!string.IsNullOrEmpty(textBox1.Text))
                {
                    task.Report = textBox1.Text;
                    context.SaveChanges();
                    MessageBox.Show("Report saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Report text cannot be empty.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }


            }
            else
            {
                MessageBox.Show("Task not found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
