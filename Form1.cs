using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Drawing.Drawing2D;
using System.Windows.Forms.VisualStyles;
using TaskManagementSystem.Models;

namespace TaskManagementSystem
{
    public partial class Form1 : Form
    {
        public static int selectedTaskId = -1;
        private int pageSize = 5;      // number of records per page
        private int currentPage = 1;   // current page index
        private int totalRecords = 0;
        private int totalPages = 1;
        private User currentUser;

        public void loadData()
        {
            UpdateStatusCounts();
            FilterChaining();
        }
        public Form1()
        {
            InitializeComponent();
            dataGridView1.DataBindingComplete += DataGridView1_DataBindingComplete;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            currentUser = LoginForm.CurrentUser;
            label1.Location = new Point((870 - 382) / 2, 9); // Center horizontally
            loadData();
            this.ActiveControl = label1;

            // set comboxes to first index
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
            comboBox3.SelectedIndex = 0;
        }

        // coloring the status and priority columns
        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Status column formatting (keep your existing code)
            if (dataGridView1.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string status = e.Value.ToString();
                var cell = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex];

                switch (status)
                {
                    case "Completed":
                        e.CellStyle.BackColor = Color.FromArgb(225, 245, 225);
                        e.CellStyle.ForeColor = Color.FromArgb(0, 100, 0);
                        e.CellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                        cell.ToolTipText = "Task completed";
                        break;

                    case "InProgress":
                        e.CellStyle.BackColor = Color.FromArgb(225, 235, 255);
                        e.CellStyle.ForeColor = Color.FromArgb(0, 70, 150);
                        e.CellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                        cell.ToolTipText = "Task in progress";
                        break;

                    case "Pending":
                        e.CellStyle.BackColor = Color.FromArgb(255, 245, 200);
                        e.CellStyle.ForeColor = Color.FromArgb(150, 100, 0);
                        e.CellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                        cell.ToolTipText = "Task pending";
                        break;
                }
            }

            // Priority column formatting (keep your existing code)
            if (dataGridView1.Columns[e.ColumnIndex].Name == "Priority" && e.Value != null)
            {
                string priority = e.Value.ToString();
                var cell = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex];

                switch (priority)
                {
                    case "High":
                        e.CellStyle.BackColor = Color.FromArgb(255, 220, 220);
                        e.CellStyle.ForeColor = Color.FromArgb(180, 0, 0);
                        e.CellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                        cell.ToolTipText = "High priority task";
                        break;

                    case "Medium":
                        e.CellStyle.BackColor = Color.FromArgb(255, 235, 200);
                        e.CellStyle.ForeColor = Color.FromArgb(180, 90, 0);
                        e.CellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                        cell.ToolTipText = "Medium priority task";
                        break;

                    case "Low":
                        e.CellStyle.BackColor = Color.FromArgb(220, 240, 255);
                        e.CellStyle.ForeColor = Color.FromArgb(0, 90, 150);
                        e.CellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                        cell.ToolTipText = "Low priority task";
                        break;
                }
            }

            // Due Date formatting with multiple conditions
            if (dataGridView1.Columns[e.ColumnIndex].Name == "DueDate" && e.Value != null && e.Value is DateTime)
            {
                DateTime dueDate = (DateTime)e.Value;
                DateTime dueDateDateOnly = dueDate.Date;

                var statusCellValue = dataGridView1.Rows[e.RowIndex].Cells["Status"].Value?.ToString();
                var cell = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex];

                // Skip if task is already completed
                if (statusCellValue == "Completed")
                {
                    e.CellStyle.BackColor = Color.FromArgb(240, 240, 240);
                    e.CellStyle.ForeColor = Color.FromArgb(100, 100, 100);
                    cell.ToolTipText = "Task completed";
                    return;
                }

                DateTime today = DateTime.Today;
                int daysDifference = (dueDateDateOnly - today).Days;

                switch (daysDifference)
                {
                    case < 0: // Overdue
                        e.CellStyle.BackColor = Color.FromArgb(255, 200, 200);
                        e.CellStyle.ForeColor = Color.FromArgb(180, 0, 0);
                        e.CellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                        cell.ToolTipText = $"Overdue by {Math.Abs(daysDifference)} days!";
                        break;

                    case 0: // Due today
                        //e.CellStyle.BackColor = Color.FromArgb(255, 150, 150); // Bright red/orange for urgency
                        //e.CellStyle.ForeColor = Color.White;
                        e.CellStyle.BackColor = Color.FromArgb(255, 140, 0);    // Dark orange
                        e.CellStyle.ForeColor = Color.White;
                        e.CellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                        cell.ToolTipText = "DUE TODAY!";
                        break;

                    case 1: // Due tomorrow
                        e.CellStyle.BackColor = Color.FromArgb(255, 200, 100); // Orange
                        e.CellStyle.ForeColor = Color.Black;
                        e.CellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                        cell.ToolTipText = "Due tomorrow!";
                        break;

                    case <= 7: // Due within next 7 days
                        e.CellStyle.BackColor = Color.FromArgb(220, 240, 255); // Light blue
                        e.CellStyle.ForeColor = Color.FromArgb(0, 80, 150);
                        cell.ToolTipText = $"Due in {daysDifference} days";
                        break;

                    default: // More than 7 days
                        e.CellStyle.BackColor = Color.FromArgb(240, 245, 240); // Light green
                        e.CellStyle.ForeColor = Color.FromArgb(0, 100, 0);
                        cell.ToolTipText = $"Due in {daysDifference} days";
                        break;
                }
            }


        }
        
        // fitting the columns to the content
        private void DataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dataGridView1.Rows.Count == 0) return;

            // Hide User column for regular users
            if (currentUser.UserType == UserType.User && dataGridView1.Columns.Contains("User"))
            {
                dataGridView1.Columns["User"].Visible = false;
            }

            // Format DueDate column
            if (dataGridView1.Columns.Contains("DueDate"))
            {
                dataGridView1.Columns["DueDate"].DefaultCellStyle.Format = "yyyy-MM-dd";
                dataGridView1.Columns["DueDate"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns["DueDate"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            // Center align Status and Priority columns
            CenterColumn("Status");
            CenterColumn("Priority");
            CenterColumn("DueDate");

            // Set column widths and styles
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 65, 90);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 5, 10, 5);

            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.GridColor = Color.FromArgb(240, 240, 240);

            // Set row styles
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dataGridView1.DefaultCellStyle.Padding = new Padding(5, 3, 5, 3);
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);

            // Selection style
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 240, 240);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Black;

            // Auto-size columns
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Manual column sizing for better appearance
            if (dataGridView1.Columns.Contains("User"))
                dataGridView1.Columns["User"].Width = 120;
            if (dataGridView1.Columns.Contains("Category"))
                dataGridView1.Columns["Category"].Width = 120;
            if (dataGridView1.Columns.Contains("DueDate"))
                dataGridView1.Columns["DueDate"].Width = 100;
            if (dataGridView1.Columns.Contains("Status"))
                dataGridView1.Columns["Status"].Width = 100;
            if (dataGridView1.Columns.Contains("Priority"))
                dataGridView1.Columns["Priority"].Width = 100;

            // Fill remaining space with Title and Description
            if (dataGridView1.Columns.Contains("Title"))
                dataGridView1.Columns["Title"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            if (dataGridView1.Columns.Contains("Description"))
                dataGridView1.Columns["Description"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            // Hide ID column
            if (dataGridView1.Columns.Contains("Id"))
                dataGridView1.Columns["Id"].Visible = false;

            // Row height
            dataGridView1.RowTemplate.Height = 35;

            // Enable row headers with numbers
            dataGridView1.RowHeadersVisible = true;
            dataGridView1.RowHeadersWidth = 50;
        }

        private void CenterColumn(string columnName)
        {
            if (dataGridView1.Columns.Contains(columnName))
            {
                dataGridView1.Columns[columnName].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns[columnName].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentPage = 1;
            FilterChaining();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentPage = 1;
            FilterChaining();
        }
        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentPage = 1;
            FilterChaining();
        }

        private void FilterChaining()
        {
            var context = new TaskManagmentContext();
            IQueryable<TaskItem> query = context.TaskItems;

            // check if the user is admin or normal user
            if (currentUser.UserType == UserType.User)
            {
                query = query.Where(t => t.UserId == currentUser.Id);
            }
            // Apply search filter FIRST (from textBox1)
            string searchText = textBox1.Text;
            if (!string.IsNullOrEmpty(searchText))
            {
                query = query.Where(t => t.Title.ToLower().Contains(searchText.ToLower()) ||
                                        t.Description.ToLower().Contains(searchText.ToLower()));
            }
            // Apply status filter
            if (comboBox1.SelectedIndex == 1) // Pending
            {
                query = query.Where(t => t.Status == Models.Status.Pending);
            }
            else if (comboBox1.SelectedIndex == 2) // InProgress
            {
                query = query.Where(t => t.Status == Models.Status.InProgress);
            }
            else if (comboBox1.SelectedIndex == 3) // Completed
            {
                query = query.Where(t => t.Status == Models.Status.Completed);
            }
            // Apply priority filter
            if (comboBox2.SelectedIndex == 1) // low
            {
                query = query.Where(t => t.Priority == Priority.Low);

            }
            else if (comboBox2.SelectedIndex == 2) // medium
            {
                query = query.Where(t => t.Priority == Priority.Medium);

            }
            else if (comboBox2.SelectedIndex == 3) // High
            {
                query = query.Where(t => t.Priority == Priority.High);

            }

            // Apply Sorting by date
            if (comboBox3.SelectedIndex == 1)
            {
                query = query.OrderBy(t => t.DueDate);
            }
            else if (comboBox3.SelectedIndex == 2)
            {
                query = query.OrderByDescending(t => t.DueDate);
            }

            UpdateStatusCounts();
            // to get total records and pages after filtering
            totalRecords = query.Count();
            totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            UpdatePageInfo();

            var final = query.Select(t => new
            {
                t.Id,
                User = t.User.Name,
                t.Title,
                t.Description,
                t.DueDate,
                Priority = t.Priority.ToString(),
                Status = t.Status.ToString(),
                Category = t.Category.Name
            }).Skip((currentPage - 1) * pageSize).Take(pageSize).ToList();
            dataGridView1.DataSource = final;
            AdjustRowHeights();
            dataGridView1.Columns["Id"].Visible = false;
            //if he is a normal user hide the user column
            if (currentUser.UserType == UserType.User)
            {
                dataGridView1.Columns["User"].Visible = false;
            }
            else
            {
                dataGridView1.Columns["User"].Visible = true;
            }


        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        // gets id when select a row in the gridview
        private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            // selection a row
            if (e.RowIndex >= 0)
            {
                var context = new TaskManagmentContext();
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                selectedTaskId = int.Parse(row.Cells["Id"].Value?.ToString());
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            // delete task
            if (selectedTaskId == -1)
            {
                MessageBox.Show("Please select a task to delete.", "No Task Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var context = new TaskManagmentContext();
            var taskToDelete = context.TaskItems.FirstOrDefault(t => t.Id == selectedTaskId);
            if (taskToDelete != null)
            {
                var confirmResult = MessageBox.Show("Are you sure to delete this task?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmResult == DialogResult.Yes)
                {
                    context.TaskItems.Remove(taskToDelete);
                    context.SaveChanges();
                    MessageBox.Show("Task deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    selectedTaskId = -1; // Reset selection
                    loadData();
                }
            }
            //else
            //{
            //    MessageBox.Show("Selected task not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }

        private void button6_Click(object sender, EventArgs e)
        {
            // view task details
            if (selectedTaskId == -1)
            {
                MessageBox.Show("Please select a task to view.", "No Task Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Open ViewForm
            ViewForm viewForm = new ViewForm();
            viewForm.Load += viewForm.ViewForm_Load; // Attach the load event handler
            viewForm.ShowDialog();
            selectedTaskId = -1; // Reset selection after viewing
            loadData();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            // update task
            if (selectedTaskId == -1)
            {
                MessageBox.Show("Please select a task to update.", "No Task Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Open UpdateForm

            UpdateForm updateForm = new UpdateForm();
            updateForm.Load += updateForm.UpdateForm_Load; // Attach the load event handler
            updateForm.ShowDialog();
            selectedTaskId = -1; // Reset selection after updating
            loadData();

        }

        // next button
        private void button8_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                FilterChaining();
            }
        }

        // previous button
        private void button9_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                FilterChaining();

            }
        }
        private void AdjustRowHeights()
        {
            // First, disable automatic row height adjustment
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            if (dataGridView1.Rows.Count > 0)
            {
                int availableHeight = dataGridView1.ClientSize.Height - dataGridView1.ColumnHeadersHeight;
                int rowHeight = availableHeight / dataGridView1.Rows.Count;

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    row.Height = rowHeight;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // clear text box and reset every thing
            textBox1.Clear();
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
            comboBox3.SelectedIndex = 0;
            currentPage = 1;
            loadData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // get tasks that match the text written in textbox 1 in des and title
            currentPage = 1;
            FilterChaining();

        }
        private void UpdatePageInfo()
        {
            if (totalPages == 0)
            {
                currentPage = 1;
                totalPages = 1;
            }
            else if (currentPage > totalPages)
            {
                currentPage = totalPages;
            }
            label14.Text = $"Page {currentPage} of {totalPages}";

            // Update button states
            button9.Enabled = (currentPage > 1); // Previous button
            button8.Enabled = (currentPage < totalPages); // Next button

            label14.Text = $"Page {currentPage} of {totalPages}";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // add new task
            AddForm addForm = new AddForm();
            addForm.ShowDialog();
            loadData();

        }
        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            if (grid != null && grid.Rows[e.RowIndex].IsNewRow == false)
            {
                // Calculate global row number (considering pagination)
                int globalRowNumber = (currentPage - 1) * pageSize + e.RowIndex + 1;

                using (SolidBrush brush = new SolidBrush(grid.RowHeadersDefaultCellStyle.ForeColor))
                {
                    string rowNumber = globalRowNumber.ToString();
                    SizeF textSize = e.Graphics.MeasureString(rowNumber, grid.Font);

                    // Center the text in the row header
                    e.Graphics.DrawString(
                        rowNumber,
                        grid.Font,
                        brush,
                        e.RowBounds.Location.X + (grid.RowHeadersWidth / 2 - textSize.Width / 2),
                        e.RowBounds.Location.Y + (e.RowBounds.Height / 2 - textSize.Height / 2)
                    );
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            // generate report
            if (selectedTaskId == -1)
            {
                MessageBox.Show("Please select a task to update.", "No Task Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ReportForm reportForm = new ReportForm();
            reportForm.ShowDialog();
            loadData();
            selectedTaskId = -1; // Reset selection after updating


        }
        private void UpdateStatusCounts()
        {
            //var context = new TaskManagmentContext();
            //label8.Text = context.TaskItems.Count(t => t.Status == Status.Pending).ToString();
            //label10.Text = context.TaskItems.Count(t => t.Status == Status.InProgress).ToString();
            //label12.Text = context.TaskItems.Count(t => t.Status == Status.Completed).ToString();
            var context = new TaskManagmentContext();
            IQueryable<TaskItem> query = context.TaskItems;

            // check if the user is admin or normal user
            if (currentUser.UserType == UserType.User)
            {
                query = query.Where(t => t.UserId == currentUser.Id);
            }

            var counts = query
                .GroupBy(t => t.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToList();

            label8.Text = counts.FirstOrDefault(c => c.Status == Status.Pending)?.Count.ToString() ?? "0";
            label10.Text = counts.FirstOrDefault(c => c.Status == Status.InProgress)?.Count.ToString() ?? "0";
            label12.Text = counts.FirstOrDefault(c => c.Status == Status.Completed)?.Count.ToString() ?? "0";
        }

        private void buttonLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to logout?",
           "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Restart the application completely
                Application.Restart();
                Environment.Exit(0);
            }
        }

    }
}
