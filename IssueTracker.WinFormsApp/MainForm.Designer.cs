namespace IssueTracker.WinFormsApp
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            panelMenu = new Panel();
            chkDarkMode = new CheckBox();
            btnExit = new Button();
            btnReports = new Button();
            btnStaff = new Button();
            btnDepartment = new Button();
            btnCreateIssue = new Button();
            btnIssueLists = new Button();
            btnDashboard = new Button();
            label1 = new Label();
            panelContent = new Panel();
            panelIssueList = new Panel();
            dgvIssues = new DataGridView();
            colIssueId = new DataGridViewTextBoxColumn();
            colTitle = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colPriority = new DataGridViewTextBoxColumn();
            colIssueType = new DataGridViewTextBoxColumn();
            colDepartment = new DataGridViewTextBoxColumn();
            colOwner = new DataGridViewTextBoxColumn();
            colCreatedDate = new DataGridViewTextBoxColumn();
            btnRefresh = new Button();
            lblIssueList = new Label();
            panelFilter = new Panel();
            btnClear = new Button();
            btnSearch = new Button();
            cmbDepartment = new ComboBox();
            label6 = new Label();
            cmbPriority = new ComboBox();
            label5 = new Label();
            label4 = new Label();
            cmbStatus = new ComboBox();
            txtSearch = new TextBox();
            label3 = new Label();
            label2 = new Label();
            panelTitle = new Panel();
            lblDescription = new Label();
            lblTitle = new Label();
            panelMenu.SuspendLayout();
            panelContent.SuspendLayout();
            panelIssueList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIssues).BeginInit();
            panelFilter.SuspendLayout();
            panelTitle.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = SystemColors.ButtonHighlight;
            panelMenu.Controls.Add(chkDarkMode);
            panelMenu.Controls.Add(btnExit);
            panelMenu.Controls.Add(btnReports);
            panelMenu.Controls.Add(btnStaff);
            panelMenu.Controls.Add(btnDepartment);
            panelMenu.Controls.Add(btnCreateIssue);
            panelMenu.Controls.Add(btnIssueLists);
            panelMenu.Controls.Add(btnDashboard);
            panelMenu.Controls.Add(label1);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(220, 749);
            panelMenu.TabIndex = 0;
            // 
            // chkDarkMode
            // 
            chkDarkMode.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            chkDarkMode.AutoSize = true;
            chkDarkMode.Font = new Font("Segoe UI", 9.5F);
            chkDarkMode.ForeColor = Color.FromArgb(71, 85, 105);
            chkDarkMode.Location = new Point(12, 656);
            chkDarkMode.Name = "chkDarkMode";
            chkDarkMode.Size = new Size(93, 21);
            chkDarkMode.TabIndex = 2;
            chkDarkMode.Text = "Dark Mode";
            chkDarkMode.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(192, 192, 255);
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 9.5F);
            btnExit.ForeColor = Color.FromArgb(239, 68, 68);
            btnExit.Location = new Point(12, 483);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(196, 40);
            btnExit.TabIndex = 1;
            btnExit.Text = "Exit System";
            btnExit.TextAlign = ContentAlignment.MiddleLeft;
            btnExit.UseVisualStyleBackColor = false;
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.FromArgb(192, 192, 255);
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI", 9.5F);
            btnReports.ForeColor = Color.FromArgb(71, 85, 105);
            btnReports.Location = new Point(12, 394);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(196, 40);
            btnReports.TabIndex = 1;
            btnReports.Text = "Reports (Excel)";
            btnReports.TextAlign = ContentAlignment.MiddleLeft;
            btnReports.UseVisualStyleBackColor = false;
            // 
            // btnStaff
            // 
            btnStaff.BackColor = Color.FromArgb(192, 192, 255);
            btnStaff.FlatAppearance.BorderSize = 0;
            btnStaff.FlatStyle = FlatStyle.Flat;
            btnStaff.Font = new Font("Segoe UI", 9.5F);
            btnStaff.ForeColor = Color.FromArgb(71, 85, 105);
            btnStaff.Location = new Point(12, 348);
            btnStaff.Name = "btnStaff";
            btnStaff.Size = new Size(196, 40);
            btnStaff.TabIndex = 1;
            btnStaff.Text = "Staff";
            btnStaff.TextAlign = ContentAlignment.MiddleLeft;
            btnStaff.UseVisualStyleBackColor = false;
            // 
            // btnDepartment
            // 
            btnDepartment.BackColor = Color.FromArgb(192, 192, 255);
            btnDepartment.FlatAppearance.BorderSize = 0;
            btnDepartment.FlatStyle = FlatStyle.Flat;
            btnDepartment.Font = new Font("Segoe UI", 9.5F);
            btnDepartment.ForeColor = Color.FromArgb(71, 85, 105);
            btnDepartment.Location = new Point(12, 302);
            btnDepartment.Name = "btnDepartment";
            btnDepartment.Size = new Size(196, 40);
            btnDepartment.TabIndex = 1;
            btnDepartment.Text = "Departments";
            btnDepartment.TextAlign = ContentAlignment.MiddleLeft;
            btnDepartment.UseVisualStyleBackColor = false;
            // 
            // btnCreateIssue
            // 
            btnCreateIssue.BackColor = Color.FromArgb(192, 192, 255);
            btnCreateIssue.FlatAppearance.BorderSize = 0;
            btnCreateIssue.FlatStyle = FlatStyle.Flat;
            btnCreateIssue.Font = new Font("Segoe UI", 9.5F);
            btnCreateIssue.ForeColor = Color.FromArgb(71, 85, 105);
            btnCreateIssue.Location = new Point(12, 217);
            btnCreateIssue.Name = "btnCreateIssue";
            btnCreateIssue.Size = new Size(196, 40);
            btnCreateIssue.TabIndex = 1;
            btnCreateIssue.Text = "+ Create Issue";
            btnCreateIssue.TextAlign = ContentAlignment.MiddleLeft;
            btnCreateIssue.UseVisualStyleBackColor = false;
            // 
            // btnIssueLists
            // 
            btnIssueLists.BackColor = Color.FromArgb(192, 192, 255);
            btnIssueLists.FlatAppearance.BorderSize = 0;
            btnIssueLists.FlatStyle = FlatStyle.Flat;
            btnIssueLists.Font = new Font("Segoe UI", 9.5F);
            btnIssueLists.ForeColor = Color.FromArgb(71, 85, 105);
            btnIssueLists.Location = new Point(12, 126);
            btnIssueLists.Name = "btnIssueLists";
            btnIssueLists.Size = new Size(196, 40);
            btnIssueLists.TabIndex = 1;
            btnIssueLists.Text = "Issues List";
            btnIssueLists.TextAlign = ContentAlignment.MiddleLeft;
            btnIssueLists.UseVisualStyleBackColor = false;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(192, 192, 255);
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 9.5F);
            btnDashboard.ForeColor = Color.FromArgb(71, 85, 105);
            btnDashboard.Location = new Point(12, 80);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(196, 40);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(79, 70, 229);
            label1.Location = new Point(20, 25);
            label1.Name = "label1";
            label1.Size = new Size(147, 30);
            label1.TabIndex = 1;
            label1.Text = "Issue Tracker";
            // 
            // panelContent
            // 
            panelContent.Controls.Add(panelIssueList);
            panelContent.Controls.Add(panelFilter);
            panelContent.Controls.Add(panelTitle);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(220, 0);
            panelContent.Name = "panelContent";
            panelContent.Padding = new Padding(15);
            panelContent.Size = new Size(1114, 749);
            panelContent.TabIndex = 2;
            // 
            // panelIssueList
            // 
            panelIssueList.BackColor = Color.FromArgb(192, 192, 255);
            panelIssueList.Controls.Add(dgvIssues);
            panelIssueList.Controls.Add(btnRefresh);
            panelIssueList.Controls.Add(lblIssueList);
            panelIssueList.Dock = DockStyle.Fill;
            panelIssueList.Location = new Point(15, 205);
            panelIssueList.Name = "panelIssueList";
            panelIssueList.Size = new Size(1084, 529);
            panelIssueList.TabIndex = 3;
            // 
            // dgvIssues
            // 
            dgvIssues.AllowUserToAddRows = false;
            dgvIssues.AllowUserToDeleteRows = false;
            dgvIssues.AllowUserToResizeRows = false;
            dgvIssues.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvIssues.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvIssues.BackgroundColor = Color.White;
            dgvIssues.BorderStyle = BorderStyle.None;
            dgvIssues.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvIssues.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(55, 65, 81);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(55, 65, 81);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvIssues.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvIssues.ColumnHeadersHeight = 40;
            dgvIssues.Columns.AddRange(new DataGridViewColumn[] { colIssueId, colTitle, colStatus, colPriority, colIssueType, colDepartment, colOwner, colCreatedDate });
            dgvIssues.EnableHeadersVisualStyles = false;
            dgvIssues.GridColor = Color.FromArgb(243, 244, 246);
            dgvIssues.Location = new Point(20, 50);
            dgvIssues.Name = "dgvIssues";
            dgvIssues.ReadOnly = true;
            dgvIssues.RowHeadersVisible = false;
            dgvIssues.RowTemplate.Height = 38;
            dgvIssues.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvIssues.Size = new Size(1044, 460);
            dgvIssues.TabIndex = 2;
            // 
            // colIssueId
            // 
            colIssueId.FillWeight = 50F;
            colIssueId.HeaderText = "ID";
            colIssueId.Name = "colIssueId";
            colIssueId.ReadOnly = true;
            // 
            // colTitle
            // 
            colTitle.FillWeight = 180F;
            colTitle.HeaderText = "Title";
            colTitle.Name = "colTitle";
            colTitle.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.FillWeight = 80F;
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // colPriority
            // 
            colPriority.FillWeight = 80F;
            colPriority.HeaderText = "Priority";
            colPriority.Name = "colPriority";
            colPriority.ReadOnly = true;
            // 
            // colIssueType
            // 
            colIssueType.HeaderText = "Issue Type";
            colIssueType.Name = "colIssueType";
            colIssueType.ReadOnly = true;
            // 
            // colDepartment
            // 
            colDepartment.FillWeight = 110F;
            colDepartment.HeaderText = "Department";
            colDepartment.Name = "colDepartment";
            colDepartment.ReadOnly = true;
            // 
            // colOwner
            // 
            colOwner.HeaderText = "Issue Owner";
            colOwner.Name = "colOwner";
            colOwner.ReadOnly = true;
            // 
            // colCreatedDate
            // 
            colCreatedDate.HeaderText = "Created Date";
            colCreatedDate.Name = "colCreatedDate";
            colCreatedDate.ReadOnly = true;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.FromArgb(79, 70, 229);
            btnRefresh.Location = new Point(984, 12);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(80, 28);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // lblIssueList
            // 
            lblIssueList.AutoSize = true;
            lblIssueList.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblIssueList.ForeColor = Color.FromArgb(15, 23, 42);
            lblIssueList.Location = new Point(20, 16);
            lblIssueList.Name = "lblIssueList";
            lblIssueList.Size = new Size(81, 20);
            lblIssueList.TabIndex = 0;
            lblIssueList.Text = "Issues List";
            // 
            // panelFilter
            // 
            panelFilter.BackColor = Color.FromArgb(192, 192, 255);
            panelFilter.Controls.Add(btnClear);
            panelFilter.Controls.Add(btnSearch);
            panelFilter.Controls.Add(cmbDepartment);
            panelFilter.Controls.Add(label6);
            panelFilter.Controls.Add(cmbPriority);
            panelFilter.Controls.Add(label5);
            panelFilter.Controls.Add(label4);
            panelFilter.Controls.Add(cmbStatus);
            panelFilter.Controls.Add(txtSearch);
            panelFilter.Controls.Add(label3);
            panelFilter.Controls.Add(label2);
            panelFilter.Dock = DockStyle.Top;
            panelFilter.Location = new Point(15, 75);
            panelFilter.Name = "panelFilter";
            panelFilter.Size = new Size(1084, 130);
            panelFilter.TabIndex = 1;
            // 
            // btnClear
            // 
            btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClear.BackColor = Color.FromArgb(241, 245, 249);
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9F);
            btnClear.ForeColor = Color.FromArgb(71, 85, 105);
            btnClear.Location = new Point(994, 75);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(70, 32);
            btnClear.TabIndex = 10;
            btnClear.Text = "Reset";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.BackColor = Color.FromArgb(79, 70, 229);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(904, 75);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(80, 32);
            btnSearch.TabIndex = 9;
            btnSearch.Text = "Filter";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // cmbDepartment
            // 
            cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDepartment.Font = new Font("Segoe UI", 9.5F);
            cmbDepartment.FormattingEnabled = true;
            cmbDepartment.Location = new Point(700, 78);
            cmbDepartment.Name = "cmbDepartment";
            cmbDepartment.Size = new Size(180, 25);
            cmbDepartment.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(71, 85, 105);
            label6.Location = new Point(700, 58);
            label6.Name = "label6";
            label6.Size = new Size(76, 15);
            label6.TabIndex = 7;
            label6.Text = "Department";
            // 
            // cmbPriority
            // 
            cmbPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPriority.Font = new Font("Segoe UI", 9.5F);
            cmbPriority.FormattingEnabled = true;
            cmbPriority.Location = new Point(520, 78);
            cmbPriority.Name = "cmbPriority";
            cmbPriority.Size = new Size(160, 25);
            cmbPriority.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(71, 85, 105);
            label5.Location = new Point(520, 58);
            label5.Name = "label5";
            label5.Size = new Size(48, 15);
            label5.TabIndex = 5;
            label5.Text = "Priority";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(71, 85, 105);
            label4.Location = new Point(340, 58);
            label4.Name = "label4";
            label4.Size = new Size(42, 15);
            label4.TabIndex = 4;
            label4.Text = "Status";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("Segoe UI", 9.5F);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(340, 78);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(160, 25);
            cmbStatus.TabIndex = 3;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.Location = new Point(20, 78);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(300, 24);
            txtSearch.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(71, 85, 105);
            label3.Location = new Point(20, 58);
            label3.Name = "label3";
            label3.Size = new Size(45, 15);
            label3.TabIndex = 1;
            label3.Text = "Search";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(15, 23, 42);
            label2.Location = new Point(20, 18);
            label2.Name = "label2";
            label2.Size = new Size(138, 19);
            label2.TabIndex = 0;
            label2.Text = "Filter & Search Issues";
            // 
            // panelTitle
            // 
            panelTitle.BackColor = Color.FromArgb(192, 192, 255);
            panelTitle.Controls.Add(lblDescription);
            panelTitle.Controls.Add(lblTitle);
            panelTitle.Dock = DockStyle.Top;
            panelTitle.Location = new Point(15, 15);
            panelTitle.Name = "panelTitle";
            panelTitle.Size = new Size(1084, 60);
            panelTitle.TabIndex = 0;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 9F);
            lblDescription.ForeColor = Color.FromArgb(100, 116, 139);
            lblDescription.Location = new Point(20, 34);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(339, 15);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Track, assign, and resolve customer and internal support issues.";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(20, 8);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(187, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Issues Management";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1334, 749);
            Controls.Add(panelContent);
            Controls.Add(panelMenu);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Issue Tracker System";
            panelMenu.ResumeLayout(false);
            panelMenu.PerformLayout();
            panelContent.ResumeLayout(false);
            panelIssueList.ResumeLayout(false);
            panelIssueList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIssues).EndInit();
            panelFilter.ResumeLayout(false);
            panelFilter.PerformLayout();
            panelTitle.ResumeLayout(false);
            panelTitle.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMenu;
        private CheckBox chkDarkMode;
        private Button btnDashboard;
        private Label label1;
        private Button btnExit;
        private Button btnReports;
        private Button btnStaff;
        private Button btnDepartment;
        private Button btnCreateIssue;
        private Button btnIssueLists;
        private Panel panelContent;
        private Panel panelTitle;
        private Label lblTitle;
        private Panel panelFilter;
        private Label label2;
        private Label lblDescription;
        private Label label4;
        private ComboBox cmbStatus;
        private TextBox txtSearch;
        private Label label3;
        private ComboBox cmbDepartment;
        private Label label6;
        private ComboBox cmbPriority;
        private Label label5;
        private Button btnClear;
        private Button btnSearch;
        private Panel panelIssueList;
        private DataGridView dgvIssues;
        private Button btnRefresh;
        private Label lblIssueList;
        private DataGridViewTextBoxColumn colIssueId;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colPriority;
        private DataGridViewTextBoxColumn colIssueType;
        private DataGridViewTextBoxColumn colDepartment;
        private DataGridViewTextBoxColumn colOwner;
        private DataGridViewTextBoxColumn colCreatedDate;
    }
}
