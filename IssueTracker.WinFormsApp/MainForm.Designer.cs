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

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            panelMenu = new Panel();
            chkDarkMode = new CheckBox();
            btnExit = new Button();
            btnReports = new Button();
            btnStatuses = new Button();
            btnPriorities = new Button();
            btnIssueType = new Button();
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
            panelIssueForm = new Panel();
            btnClearForm = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnSave = new Button();
            btnNew = new Button();
            txtDescription = new TextBox();
            label13 = new Label();
            txtOwner = new TextBox();
            label12 = new Label();
            cmbFormDepartment = new ComboBox();
            label11 = new Label();
            cmbFormIssueType = new ComboBox();
            label10 = new Label();
            cmbFormPriority = new ComboBox();
            label9 = new Label();
            cmbFormStatus = new ComboBox();
            label8 = new Label();
            txtTitle = new TextBox();
            lbl = new Label();
            label7 = new Label();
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
            panelIssueForm.SuspendLayout();
            panelFilter.SuspendLayout();
            panelTitle.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.White;
            panelMenu.Controls.Add(chkDarkMode);
            panelMenu.Controls.Add(btnExit);
            panelMenu.Controls.Add(btnReports);
            panelMenu.Controls.Add(btnStatuses);
            panelMenu.Controls.Add(btnPriorities);
            panelMenu.Controls.Add(btnIssueType);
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
            chkDarkMode.Location = new Point(20, 700);
            chkDarkMode.Name = "chkDarkMode";
            chkDarkMode.Size = new Size(93, 21);
            chkDarkMode.TabIndex = 2;
            chkDarkMode.Text = "Dark Mode";
            chkDarkMode.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 9.5F);
            btnExit.ForeColor = Color.FromArgb(239, 68, 68);
            btnExit.Location = new Point(12, 596);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(196, 40);
            btnExit.TabIndex = 1;
            btnExit.Text = "Exit System";
            btnExit.TextAlign = ContentAlignment.MiddleLeft;
            btnExit.UseVisualStyleBackColor = true;
            // 
            // btnReports
            // 
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI", 9.5F);
            btnReports.ForeColor = Color.FromArgb(71, 85, 105);
            btnReports.Location = new Point(12, 486);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(196, 40);
            btnReports.TabIndex = 1;
            btnReports.Text = "Reports (Excel)";
            btnReports.TextAlign = ContentAlignment.MiddleLeft;
            btnReports.UseVisualStyleBackColor = true;
            // 
            // btnStatuses
            // 
            btnStatuses.FlatAppearance.BorderSize = 0;
            btnStatuses.FlatStyle = FlatStyle.Flat;
            btnStatuses.Font = new Font("Segoe UI", 9.5F);
            btnStatuses.ForeColor = Color.FromArgb(71, 85, 105);
            btnStatuses.Location = new Point(12, 440);
            btnStatuses.Name = "btnStatuses";
            btnStatuses.Size = new Size(196, 40);
            btnStatuses.TabIndex = 1;
            btnStatuses.Text = "Statuses";
            btnStatuses.TextAlign = ContentAlignment.MiddleLeft;
            btnStatuses.UseVisualStyleBackColor = true;
            // 
            // btnPriorities
            // 
            btnPriorities.FlatAppearance.BorderSize = 0;
            btnPriorities.FlatStyle = FlatStyle.Flat;
            btnPriorities.Font = new Font("Segoe UI", 9.5F);
            btnPriorities.ForeColor = Color.FromArgb(71, 85, 105);
            btnPriorities.Location = new Point(12, 394);
            btnPriorities.Name = "btnPriorities";
            btnPriorities.Size = new Size(196, 40);
            btnPriorities.TabIndex = 1;
            btnPriorities.Text = "Priorities";
            btnPriorities.TextAlign = ContentAlignment.MiddleLeft;
            btnPriorities.UseVisualStyleBackColor = true;
            // 
            // btnIssueType
            // 
            btnIssueType.FlatAppearance.BorderSize = 0;
            btnIssueType.FlatStyle = FlatStyle.Flat;
            btnIssueType.Font = new Font("Segoe UI", 9.5F);
            btnIssueType.ForeColor = Color.FromArgb(71, 85, 105);
            btnIssueType.Location = new Point(12, 348);
            btnIssueType.Name = "btnIssueType";
            btnIssueType.Size = new Size(196, 40);
            btnIssueType.TabIndex = 1;
            btnIssueType.Text = "Issue Types";
            btnIssueType.TextAlign = ContentAlignment.MiddleLeft;
            btnIssueType.UseVisualStyleBackColor = true;
            // 
            // btnStaff
            // 
            btnStaff.FlatAppearance.BorderSize = 0;
            btnStaff.FlatStyle = FlatStyle.Flat;
            btnStaff.Font = new Font("Segoe UI", 9.5F);
            btnStaff.ForeColor = Color.FromArgb(71, 85, 105);
            btnStaff.Location = new Point(12, 302);
            btnStaff.Name = "btnStaff";
            btnStaff.Size = new Size(196, 40);
            btnStaff.TabIndex = 1;
            btnStaff.Text = "Staff";
            btnStaff.TextAlign = ContentAlignment.MiddleLeft;
            btnStaff.UseVisualStyleBackColor = true;
            // 
            // btnDepartment
            // 
            btnDepartment.FlatAppearance.BorderSize = 0;
            btnDepartment.FlatStyle = FlatStyle.Flat;
            btnDepartment.Font = new Font("Segoe UI", 9.5F);
            btnDepartment.ForeColor = Color.FromArgb(71, 85, 105);
            btnDepartment.Location = new Point(12, 256);
            btnDepartment.Name = "btnDepartment";
            btnDepartment.Size = new Size(196, 40);
            btnDepartment.TabIndex = 1;
            btnDepartment.Text = "Departments";
            btnDepartment.TextAlign = ContentAlignment.MiddleLeft;
            btnDepartment.UseVisualStyleBackColor = true;
            // 
            // btnCreateIssue
            // 
            btnCreateIssue.FlatAppearance.BorderSize = 0;
            btnCreateIssue.FlatStyle = FlatStyle.Flat;
            btnCreateIssue.Font = new Font("Segoe UI", 9.5F);
            btnCreateIssue.ForeColor = Color.FromArgb(71, 85, 105);
            btnCreateIssue.Location = new Point(12, 210);
            btnCreateIssue.Name = "btnCreateIssue";
            btnCreateIssue.Size = new Size(196, 40);
            btnCreateIssue.TabIndex = 1;
            btnCreateIssue.Text = "Create Issue";
            btnCreateIssue.TextAlign = ContentAlignment.MiddleLeft;
            btnCreateIssue.UseVisualStyleBackColor = true;
            // 
            // btnIssueLists
            // 
            btnIssueLists.BackColor = Color.FromArgb(238, 242, 255);
            btnIssueLists.FlatAppearance.BorderSize = 0;
            btnIssueLists.FlatStyle = FlatStyle.Flat;
            btnIssueLists.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnIssueLists.ForeColor = Color.FromArgb(79, 70, 229);
            btnIssueLists.Location = new Point(12, 164);
            btnIssueLists.Name = "btnIssueLists";
            btnIssueLists.Size = new Size(196, 40);
            btnIssueLists.TabIndex = 1;
            btnIssueLists.Text = "Issues";
            btnIssueLists.TextAlign = ContentAlignment.MiddleLeft;
            btnIssueLists.UseVisualStyleBackColor = false;
            // 
            // btnDashboard
            // 
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 9.5F);
            btnDashboard.ForeColor = Color.FromArgb(71, 85, 105);
            btnDashboard.Location = new Point(12, 75);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(196, 40);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = true;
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
            panelContent.Controls.Add(panelIssueForm);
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
            panelIssueList.BackColor = Color.White;
            panelIssueList.Controls.Add(dgvIssues);
            panelIssueList.Controls.Add(btnRefresh);
            panelIssueList.Controls.Add(lblIssueList);
            panelIssueList.Dock = DockStyle.Fill;
            panelIssueList.Location = new Point(15, 410);
            panelIssueList.Name = "panelIssueList";
            panelIssueList.Size = new Size(1084, 324);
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
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(55, 65, 81);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(55, 65, 81);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvIssues.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvIssues.ColumnHeadersHeight = 40;
            dgvIssues.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvIssues.Columns.AddRange(new DataGridViewColumn[] { colIssueId, colTitle, colStatus, colPriority, colIssueType, colDepartment, colOwner, colCreatedDate });
            dgvIssues.EnableHeadersVisualStyles = false;
            dgvIssues.Location = new Point(20, 50);
            dgvIssues.MultiSelect = false;
            dgvIssues.Name = "dgvIssues";
            dgvIssues.ReadOnly = true;
            dgvIssues.RowHeadersVisible = false;
            dgvIssues.RowTemplate.Height = 38;
            dgvIssues.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvIssues.Size = new Size(1044, 250);
            dgvIssues.TabIndex = 2;
            // 
            // colIssueId
            // 
            colIssueId.DataPropertyName = "IssueId";
            colIssueId.FillWeight = 40F;
            colIssueId.HeaderText = "ID";
            colIssueId.Name = "colIssueId";
            colIssueId.ReadOnly = true;
            // 
            // colTitle
            // 
            colTitle.DataPropertyName = "Title";
            colTitle.FillWeight = 160F;
            colTitle.HeaderText = "Title";
            colTitle.Name = "colTitle";
            colTitle.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.DataPropertyName = "StatusName";
            colStatus.FillWeight = 85F;
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // colPriority
            // 
            colPriority.DataPropertyName = "PriorityName";
            colPriority.FillWeight = 80F;
            colPriority.HeaderText = "Priority";
            colPriority.Name = "colPriority";
            colPriority.ReadOnly = true;
            // 
            // colIssueType
            // 
            colIssueType.DataPropertyName = "IssueTypeName";
            colIssueType.FillWeight = 90F;
            colIssueType.HeaderText = "Issue Type";
            colIssueType.Name = "colIssueType";
            colIssueType.ReadOnly = true;
            // 
            // colDepartment
            // 
            colDepartment.DataPropertyName = "DepartmentName";
            colDepartment.FillWeight = 90F;
            colDepartment.HeaderText = "Department";
            colDepartment.Name = "colDepartment";
            colDepartment.ReadOnly = true;
            // 
            // colOwner
            // 
            colOwner.DataPropertyName = "IssueOwner";
            colOwner.HeaderText = "Owner";
            colOwner.Name = "colOwner";
            colOwner.ReadOnly = true;
            // 
            // colCreatedDate
            // 
            colCreatedDate.DataPropertyName = "CreatedDate";
            colCreatedDate.FillWeight = 90F;
            colCreatedDate.HeaderText = "Created Date";
            colCreatedDate.Name = "colCreatedDate";
            colCreatedDate.ReadOnly = true;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.BackColor = Color.White;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F);
            btnRefresh.ForeColor = Color.FromArgb(51, 65, 85);
            btnRefresh.Location = new Point(974, 12);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(90, 32);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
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
            // panelIssueForm
            // 
            panelIssueForm.BackColor = Color.White;
            panelIssueForm.Controls.Add(btnClearForm);
            panelIssueForm.Controls.Add(btnDelete);
            panelIssueForm.Controls.Add(btnUpdate);
            panelIssueForm.Controls.Add(btnSave);
            panelIssueForm.Controls.Add(btnNew);
            panelIssueForm.Controls.Add(txtDescription);
            panelIssueForm.Controls.Add(label13);
            panelIssueForm.Controls.Add(txtOwner);
            panelIssueForm.Controls.Add(label12);
            panelIssueForm.Controls.Add(cmbFormDepartment);
            panelIssueForm.Controls.Add(label11);
            panelIssueForm.Controls.Add(cmbFormIssueType);
            panelIssueForm.Controls.Add(label10);
            panelIssueForm.Controls.Add(cmbFormPriority);
            panelIssueForm.Controls.Add(label9);
            panelIssueForm.Controls.Add(cmbFormStatus);
            panelIssueForm.Controls.Add(label8);
            panelIssueForm.Controls.Add(txtTitle);
            panelIssueForm.Controls.Add(lbl);
            panelIssueForm.Controls.Add(label7);
            panelIssueForm.Dock = DockStyle.Top;
            panelIssueForm.Location = new Point(15, 205);
            panelIssueForm.Name = "panelIssueForm";
            panelIssueForm.Size = new Size(1084, 205);
            panelIssueForm.TabIndex = 2;
            // 
            // btnClearForm
            // 
            btnClearForm.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClearForm.BackColor = Color.White;
            btnClearForm.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnClearForm.FlatStyle = FlatStyle.Flat;
            btnClearForm.Font = new Font("Segoe UI", 9F);
            btnClearForm.ForeColor = Color.FromArgb(71, 85, 105);
            btnClearForm.Location = new Point(984, 160);
            btnClearForm.Name = "btnClearForm";
            btnClearForm.Size = new Size(80, 32);
            btnClearForm.TabIndex = 19;
            btnClearForm.Text = "Clear";
            btnClearForm.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(239, 68, 68);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(290, 160);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(80, 32);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Visible = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(249, 115, 22);
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(200, 160);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(80, 32);
            btnUpdate.TabIndex = 18;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(34, 197, 94);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(110, 160);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(80, 32);
            btnSave.TabIndex = 17;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnNew
            // 
            btnNew.BackColor = Color.FromArgb(79, 70, 229);
            btnNew.FlatAppearance.BorderSize = 0;
            btnNew.FlatStyle = FlatStyle.Flat;
            btnNew.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNew.ForeColor = Color.White;
            btnNew.Location = new Point(20, 160);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(80, 32);
            btnNew.TabIndex = 16;
            btnNew.Text = "+ New";
            btnNew.UseVisualStyleBackColor = false;
            // 
            // txtDescription
            // 
            txtDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDescription.Font = new Font("Segoe UI", 9.5F);
            txtDescription.Location = new Point(460, 105);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(604, 40);
            txtDescription.TabIndex = 15;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label13.ForeColor = Color.FromArgb(71, 85, 105);
            label13.Location = new Point(460, 85);
            label13.Name = "label13";
            label13.Size = new Size(71, 15);
            label13.TabIndex = 14;
            label13.Text = "Description";
            // 
            // txtOwner
            // 
            txtOwner.Font = new Font("Segoe UI", 9.5F);
            txtOwner.Location = new Point(240, 105);
            txtOwner.Name = "txtOwner";
            txtOwner.Size = new Size(200, 24);
            txtOwner.TabIndex = 13;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label12.ForeColor = Color.FromArgb(71, 85, 105);
            label12.Location = new Point(240, 85);
            label12.Name = "label12";
            label12.Size = new Size(84, 15);
            label12.TabIndex = 11;
            label12.Text = "Issue Owner *";
            // 
            // cmbFormDepartment
            // 
            cmbFormDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFormDepartment.Font = new Font("Segoe UI", 9.5F);
            cmbFormDepartment.FormattingEnabled = true;
            cmbFormDepartment.Location = new Point(20, 105);
            cmbFormDepartment.Name = "cmbFormDepartment";
            cmbFormDepartment.Size = new Size(200, 25);
            cmbFormDepartment.TabIndex = 10;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label11.ForeColor = Color.FromArgb(71, 85, 105);
            label11.Location = new Point(20, 85);
            label11.Name = "label11";
            label11.Size = new Size(84, 15);
            label11.TabIndex = 9;
            label11.Text = "Department *";
            // 
            // cmbFormIssueType
            // 
            cmbFormIssueType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFormIssueType.Font = new Font("Segoe UI", 9.5F);
            cmbFormIssueType.FormattingEnabled = true;
            cmbFormIssueType.Location = new Point(680, 48);
            cmbFormIssueType.Name = "cmbFormIssueType";
            cmbFormIssueType.Size = new Size(200, 25);
            cmbFormIssueType.TabIndex = 8;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label10.ForeColor = Color.FromArgb(71, 85, 105);
            label10.Location = new Point(680, 30);
            label10.Name = "label10";
            label10.Size = new Size(72, 15);
            label10.TabIndex = 7;
            label10.Text = "Issue Type *";
            // 
            // cmbFormPriority
            // 
            cmbFormPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFormPriority.Font = new Font("Segoe UI", 9.5F);
            cmbFormPriority.FormattingEnabled = true;
            cmbFormPriority.Location = new Point(460, 48);
            cmbFormPriority.Name = "cmbFormPriority";
            cmbFormPriority.Size = new Size(200, 25);
            cmbFormPriority.TabIndex = 6;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label9.ForeColor = Color.FromArgb(71, 85, 105);
            label9.Location = new Point(460, 30);
            label9.Name = "label9";
            label9.Size = new Size(56, 15);
            label9.TabIndex = 5;
            label9.Text = "Priority *";
            // 
            // cmbFormStatus
            // 
            cmbFormStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFormStatus.Font = new Font("Segoe UI", 9.5F);
            cmbFormStatus.FormattingEnabled = true;
            cmbFormStatus.Location = new Point(240, 48);
            cmbFormStatus.Name = "cmbFormStatus";
            cmbFormStatus.Size = new Size(200, 25);
            cmbFormStatus.TabIndex = 4;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(71, 85, 105);
            label8.Location = new Point(240, 30);
            label8.Name = "label8";
            label8.Size = new Size(50, 15);
            label8.TabIndex = 3;
            label8.Text = "Status *";
            // 
            // txtTitle
            // 
            txtTitle.Font = new Font("Segoe UI", 9.5F);
            txtTitle.Location = new Point(20, 48);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(200, 24);
            txtTitle.TabIndex = 2;
            // 
            // lbl
            // 
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(71, 85, 105);
            lbl.Location = new Point(20, 30);
            lbl.Name = "lbl";
            lbl.Size = new Size(40, 15);
            lbl.TabIndex = 1;
            lbl.Text = "Title *";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(15, 23, 42);
            label7.Location = new Point(20, 8);
            label7.Name = "label7";
            label7.Size = new Size(86, 20);
            label7.TabIndex = 0;
            label7.Text = "Issue Form";
            // 
            // panelFilter
            // 
            panelFilter.BackColor = Color.White;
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
            btnClear.BackColor = Color.White;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9F);
            btnClear.ForeColor = Color.FromArgb(71, 85, 105);
            btnClear.Location = new Point(984, 75);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(80, 32);
            btnClear.TabIndex = 10;
            btnClear.Text = "Clear";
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
            btnSearch.Location = new Point(894, 75);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(80, 32);
            btnSearch.TabIndex = 9;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click_1;
            // 
            // cmbDepartment
            // 
            cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDepartment.Font = new Font("Segoe UI", 9.5F);
            cmbDepartment.FormattingEnabled = true;
            cmbDepartment.Location = new Point(570, 78);
            cmbDepartment.Name = "cmbDepartment";
            cmbDepartment.Size = new Size(160, 25);
            cmbDepartment.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(71, 85, 105);
            label6.Location = new Point(570, 58);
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
            cmbPriority.Location = new Point(410, 78);
            cmbPriority.Name = "cmbPriority";
            cmbPriority.Size = new Size(140, 25);
            cmbPriority.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(71, 85, 105);
            label5.Location = new Point(410, 58);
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
            label4.Location = new Point(250, 58);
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
            cmbStatus.Location = new Point(250, 78);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(140, 25);
            cmbStatus.TabIndex = 3;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.Location = new Point(20, 78);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(210, 24);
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
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(15, 23, 42);
            label2.Location = new Point(20, 15);
            label2.Name = "label2";
            label2.Size = new Size(112, 20);
            label2.TabIndex = 0;
            label2.Text = "Search && Filter";
            // 
            // panelTitle
            // 
            panelTitle.BackColor = Color.White;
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
            lblDescription.Location = new Point(20, 38);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(223, 15);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "View and manage all issues in the system";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(18, 5);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(83, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Issues";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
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
            panelIssueForm.ResumeLayout(false);
            panelIssueForm.PerformLayout();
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
        private Button btnStatuses;
        private Button btnPriorities;
        private Button btnIssueType;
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
        private Panel panelIssueForm;
        private Label lbl;
        private Label label7;
        private Label label8;
        private TextBox txtTitle;
        private ComboBox cmbFormPriority;
        private Label label9;
        private ComboBox cmbFormStatus;
        private ComboBox cmbFormIssueType;
        private Label label10;
        private Label label12;
        private ComboBox cmbFormDepartment;
        private Label label11;
        private TextBox txtDescription;
        private Label label13;
        private TextBox txtOwner;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnSave;
        private Button btnNew;
        private Button btnClearForm;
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
