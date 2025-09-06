namespace TaskManagementSystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            panelHeader = new Panel();
            buttonLogout = new Button();
            label1 = new Label();
            panelSearch = new Panel();
            button2 = new Button();
            button1 = new Button();
            textBox1 = new TextBox();
            label2 = new Label();
            panelFilters = new Panel();
            comboBox3 = new ComboBox();
            label6 = new Label();
            comboBox2 = new ComboBox();
            label5 = new Label();
            comboBox1 = new ComboBox();
            label4 = new Label();
            label3 = new Label();
            dataGridView1 = new DataGridView();
            panelPagination = new Panel();
            button9 = new Button();
            label14 = new Label();
            button8 = new Button();
            panelActions = new Panel();
            button7 = new Button();
            button6 = new Button();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            panelStats = new Panel();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            panelHeader.SuspendLayout();
            panelSearch.SuspendLayout();
            panelFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panelPagination.SuspendLayout();
            panelActions.SuspendLayout();
            panelStats.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(45, 65, 90);
            panelHeader.Controls.Add(label1);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(982, 60);
            panelHeader.TabIndex = 0;
            // 
            // buttonLogout
            // 
            buttonLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonLogout.BackColor = Color.Transparent;
            buttonLogout.FlatAppearance.BorderSize = 0;
            buttonLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 240, 240);
            buttonLogout.FlatStyle = FlatStyle.Flat;
            buttonLogout.Font = new Font("Segoe UI", 9F);
            buttonLogout.ForeColor = Color.FromArgb(64, 64, 64);
            buttonLogout.Image = (Image)resources.GetObject("buttonLogout.Image");
            buttonLogout.ImageAlign = ContentAlignment.MiddleLeft;
            buttonLogout.Location = new Point(893, 5);
            buttonLogout.Name = "buttonLogout";
            buttonLogout.Size = new Size(84, 51);
            buttonLogout.TabIndex = 24;
            buttonLogout.Text = "Logout";
            buttonLogout.TextImageRelation = TextImageRelation.ImageBeforeText;
            buttonLogout.UseVisualStyleBackColor = false;
            buttonLogout.Click += buttonLogout_Click;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(982, 60);
            label1.TabIndex = 0;
            label1.Text = "TASK MANAGEMENT SYSTEM";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelSearch
            // 
            panelSearch.BackColor = Color.White;
            panelSearch.Controls.Add(button2);
            panelSearch.Controls.Add(button1);
            panelSearch.Controls.Add(textBox1);
            panelSearch.Controls.Add(label2);
            panelSearch.Dock = DockStyle.Top;
            panelSearch.Location = new Point(0, 60);
            panelSearch.Name = "panelSearch";
            panelSearch.Padding = new Padding(20);
            panelSearch.Size = new Size(982, 80);
            panelSearch.TabIndex = 1;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(108, 117, 125);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(380, 25);
            button2.Name = "button2";
            button2.Size = new Size(100, 32);
            button2.TabIndex = 4;
            button2.Text = "Reset";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(0, 120, 135);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(270, 25);
            button1.Name = "button1";
            button1.Size = new Size(100, 32);
            button1.TabIndex = 3;
            button1.Text = "Search";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Segoe UI", 10F);
            textBox1.Location = new Point(90, 25);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Search tasks...";
            textBox1.Size = new Size(170, 30);
            textBox1.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(64, 64, 64);
            label2.Location = new Point(20, 28);
            label2.Name = "label2";
            label2.Size = new Size(68, 23);
            label2.TabIndex = 1;
            label2.Text = "Search:";
            // 
            // panelFilters
            // 
            panelFilters.BackColor = Color.FromArgb(248, 249, 250);
            panelFilters.Controls.Add(comboBox3);
            panelFilters.Controls.Add(label6);
            panelFilters.Controls.Add(comboBox2);
            panelFilters.Controls.Add(label5);
            panelFilters.Controls.Add(comboBox1);
            panelFilters.Controls.Add(label4);
            panelFilters.Controls.Add(label3);
            panelFilters.Dock = DockStyle.Top;
            panelFilters.Location = new Point(0, 140);
            panelFilters.Name = "panelFilters";
            panelFilters.Padding = new Padding(20, 10, 20, 10);
            panelFilters.Size = new Size(982, 60);
            panelFilters.TabIndex = 2;
            // 
            // comboBox3
            // 
            comboBox3.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox3.Font = new Font("Segoe UI", 9F);
            comboBox3.FormattingEnabled = true;
            comboBox3.Items.AddRange(new object[] { "Due Date", "Date (Ascending)", "Date (Descending)" });
            comboBox3.Location = new Point(737, 15);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(160, 28);
            comboBox3.TabIndex = 9;
            comboBox3.SelectedIndexChanged += comboBox3_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(64, 64, 64);
            label6.Location = new Point(667, 18);
            label6.Name = "label6";
            label6.Size = new Size(64, 20);
            label6.TabIndex = 8;
            label6.Text = "Sort By:";
            // 
            // comboBox2
            // 
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.Font = new Font("Segoe UI", 9F);
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "Priority", "Low", "Medium", "High" });
            comboBox2.Location = new Point(490, 15);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(120, 28);
            comboBox2.TabIndex = 1;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(64, 64, 64);
            label5.Location = new Point(400, 18);
            label5.Name = "label5";
            label5.Size = new Size(87, 20);
            label5.TabIndex = 7;
            label5.Text = "By Priority:";
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Font = new Font("Segoe UI", 9F);
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Status", "Pending", "In Progress", "Completed" });
            comboBox1.Location = new Point(224, 15);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(130, 28);
            comboBox1.TabIndex = 0;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(64, 64, 64);
            label4.Location = new Point(136, 18);
            label4.Name = "label4";
            label4.Size = new Size(79, 20);
            label4.TabIndex = 6;
            label4.Text = "By Status:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(64, 64, 64);
            label3.Location = new Point(19, 16);
            label3.Name = "label3";
            label3.Size = new Size(104, 23);
            label3.TabIndex = 5;
            label3.Text = "Filter Tasks:";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(45, 65, 90);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.Padding = new Padding(10, 5, 0, 5);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(45, 65, 90);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeight = 40;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.Padding = new Padding(5, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(240, 240, 240);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(240, 240, 240);
            dataGridView1.Location = new Point(0, 200);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridView1.RowHeadersWidth = 50;
            dataGridView1.RowTemplate.Height = 35;
            dataGridView1.Size = new Size(982, 250);
            dataGridView1.TabIndex = 3;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
            dataGridView1.RowHeaderMouseClick += dataGridView1_RowHeaderMouseClick;
            dataGridView1.RowPostPaint += dataGridView1_RowPostPaint;
            // 
            // panelPagination
            // 
            panelPagination.BackColor = Color.White;
            panelPagination.Controls.Add(button9);
            panelPagination.Controls.Add(label14);
            panelPagination.Controls.Add(button8);
            panelPagination.Dock = DockStyle.Bottom;
            panelPagination.Location = new Point(0, 450);
            panelPagination.Name = "panelPagination";
            panelPagination.Padding = new Padding(20, 10, 20, 10);
            panelPagination.Size = new Size(982, 60);
            panelPagination.TabIndex = 4;
            // 
            // button9
            // 
            button9.BackColor = Color.FromArgb(108, 117, 125);
            button9.FlatAppearance.BorderSize = 0;
            button9.FlatStyle = FlatStyle.Flat;
            button9.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button9.ForeColor = Color.White;
            button9.Location = new Point(20, 10);
            button9.Name = "button9";
            button9.Size = new Size(100, 32);
            button9.TabIndex = 22;
            button9.Text = "← Previous";
            button9.UseVisualStyleBackColor = false;
            button9.Click += button9_Click;
            // 
            // label14
            // 
            label14.Anchor = AnchorStyles.Top;
            label14.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label14.ForeColor = Color.FromArgb(64, 64, 64);
            label14.Location = new Point(391, 10);
            label14.Name = "label14";
            label14.Size = new Size(200, 32);
            label14.TabIndex = 23;
            label14.Text = "Page 1 of 1";
            label14.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button8
            // 
            button8.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button8.BackColor = Color.FromArgb(33, 150, 243);
            button8.FlatAppearance.BorderSize = 0;
            button8.FlatStyle = FlatStyle.Flat;
            button8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button8.ForeColor = Color.White;
            button8.Location = new Point(847, 10);
            button8.Name = "button8";
            button8.Size = new Size(100, 32);
            button8.TabIndex = 21;
            button8.Text = "Next →";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.White;
            panelActions.Controls.Add(button7);
            panelActions.Controls.Add(button6);
            panelActions.Controls.Add(button5);
            panelActions.Controls.Add(button4);
            panelActions.Controls.Add(button3);
            panelActions.Dock = DockStyle.Bottom;
            panelActions.Location = new Point(0, 510);
            panelActions.Name = "panelActions";
            panelActions.Padding = new Padding(20, 10, 20, 10);
            panelActions.Size = new Size(982, 70);
            panelActions.TabIndex = 5;
            // 
            // button7
            // 
            button7.BackColor = Color.FromArgb(102, 16, 242);
            button7.FlatAppearance.BorderSize = 0;
            button7.FlatStyle = FlatStyle.Flat;
            button7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button7.ForeColor = Color.White;
            button7.Location = new Point(737, 10);
            button7.Name = "button7";
            button7.Size = new Size(120, 40);
            button7.TabIndex = 15;
            button7.Text = "📊 Report";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(156, 39, 176);
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button6.ForeColor = Color.White;
            button6.Location = new Point(577, 10);
            button6.Name = "button6";
            button6.Size = new Size(120, 40);
            button6.TabIndex = 14;
            button6.Text = "👁 View";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(244, 67, 54);
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button5.ForeColor = Color.White;
            button5.Location = new Point(417, 10);
            button5.Name = "button5";
            button5.Size = new Size(120, 40);
            button5.TabIndex = 13;
            button5.Text = "🗑️ Delete";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(33, 150, 243);
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button4.ForeColor = Color.White;
            button4.Location = new Point(257, 10);
            button4.Name = "button4";
            button4.Size = new Size(120, 40);
            button4.TabIndex = 12;
            button4.Text = "✏️ Update";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(76, 175, 80);
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button3.ForeColor = Color.White;
            button3.Location = new Point(97, 10);
            button3.Name = "button3";
            button3.Size = new Size(120, 40);
            button3.TabIndex = 11;
            button3.Text = "➕ Add";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // panelStats
            // 
            panelStats.BackColor = Color.FromArgb(248, 249, 250);
            panelStats.Controls.Add(buttonLogout);
            panelStats.Controls.Add(label12);
            panelStats.Controls.Add(label11);
            panelStats.Controls.Add(label10);
            panelStats.Controls.Add(label9);
            panelStats.Controls.Add(label8);
            panelStats.Controls.Add(label7);
            panelStats.Dock = DockStyle.Bottom;
            panelStats.Location = new Point(0, 580);
            panelStats.Name = "panelStats";
            panelStats.Padding = new Padding(20, 10, 20, 10);
            panelStats.Size = new Size(982, 60);
            panelStats.TabIndex = 6;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label12.ForeColor = Color.FromArgb(0, 128, 0);
            label12.Location = new Point(674, 18);
            label12.Name = "label12";
            label12.Size = new Size(20, 23);
            label12.TabIndex = 20;
            label12.Text = "0";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label11.ForeColor = Color.FromArgb(0, 128, 0);
            label11.Location = new Point(574, 18);
            label11.Name = "label11";
            label11.Size = new Size(104, 23);
            label11.TabIndex = 19;
            label11.Text = "Completed:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label10.ForeColor = Color.FromArgb(0, 71, 171);
            label10.Location = new Point(524, 18);
            label10.Name = "label10";
            label10.Size = new Size(20, 23);
            label10.TabIndex = 18;
            label10.Text = "0";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label9.ForeColor = Color.FromArgb(0, 71, 171);
            label9.Location = new Point(424, 18);
            label9.Name = "label9";
            label9.Size = new Size(103, 23);
            label9.TabIndex = 17;
            label9.Text = "In Progress:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(192, 0, 0);
            label8.Location = new Point(374, 18);
            label8.Name = "label8";
            label8.Size = new Size(20, 23);
            label8.TabIndex = 16;
            label8.Text = "0";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(192, 0, 0);
            label7.Location = new Point(294, 18);
            label7.Name = "label7";
            label7.Size = new Size(80, 23);
            label7.TabIndex = 15;
            label7.Text = "Pending:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(982, 640);
            Controls.Add(dataGridView1);
            Controls.Add(panelPagination);
            Controls.Add(panelActions);
            Controls.Add(panelStats);
            Controls.Add(panelFilters);
            Controls.Add(panelSearch);
            Controls.Add(panelHeader);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MinimumSize = new Size(1000, 600);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Task Management System";
            Load += Form1_Load;
            panelHeader.ResumeLayout(false);
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            panelFilters.ResumeLayout(false);
            panelFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panelPagination.ResumeLayout(false);
            panelActions.ResumeLayout(false);
            panelStats.ResumeLayout(false);
            panelStats.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label label1;
        private Panel panelSearch;
        private Button button2;
        private Button button1;
        private TextBox textBox1;
        private Label label2;
        private Panel panelFilters;
        private ComboBox comboBox3;
        private Label label6;
        private ComboBox comboBox2;
        private Label label5;
        private ComboBox comboBox1;
        private Label label4;
        private Label label3;
        private DataGridView dataGridView1;
        private Panel panelPagination;
        private Label label14;
        private Button button8;
        private Button button9;
        private Panel panelActions;
        private Button button7;
        private Button button6;
        private Button button5;
        private Button button4;
        private Button button3;
        private Panel panelStats;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Button buttonLogout;
    }
}