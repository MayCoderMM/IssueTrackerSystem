namespace IssueTracker.WinFormsApp
{
    partial class DepartmentForm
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
            panelHeader = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            panelForm = new Panel();
            btnDelete = new Button();
            btnClear = new Button();
            btnSave = new Button();
            txtDepartmentName = new TextBox();
            lblDeptName = new Label();
            txtDepartmentId = new TextBox();
            lblDeptId = new Label();
            panelGrid = new Panel();
            dgvDepartments = new DataGridView();
            colDepartmentId = new DataGridViewTextBoxColumn();
            colDepartmentName = new DataGridViewTextBoxColumn();
            lblGridTitle = new Label();
            panelHeader.SuspendLayout();
            panelForm.SuspendLayout();
            panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDepartments).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(79, 70, 229);
            panelHeader.Controls.Add(lblSubtitle);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(740, 75);
            panelHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(224, 231, 255);
            lblSubtitle.Location = new Point(22, 42);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(276, 15);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Add, update, and manage department records";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(244, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Department Management";
            // 
            // panelForm
            // 
            panelForm.BackColor = Color.White;
            panelForm.Controls.Add(btnDelete);
            panelForm.Controls.Add(btnClear);
            panelForm.Controls.Add(btnSave);
            panelForm.Controls.Add(txtDepartmentName);
            panelForm.Controls.Add(lblDeptName);
            panelForm.Controls.Add(txtDepartmentId);
            panelForm.Controls.Add(lblDeptId);
            panelForm.Location = new Point(16, 91);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(290, 395);
            panelForm.TabIndex = 1;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(254, 226, 226);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnDelete.ForeColor = Color.FromArgb(185, 28, 28);
            btnDelete.Location = new Point(18, 255);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(254, 38);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Delete Department";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(241, 245, 249);
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnClear.ForeColor = Color.FromArgb(71, 85, 105);
            btnClear.Location = new Point(18, 206);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(254, 38);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear Form";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(79, 70, 229);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(18, 157);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(254, 38);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save Department";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // txtDepartmentName
            // 
            txtDepartmentName.Font = new Font("Segoe UI", 10F);
            txtDepartmentName.Location = new Point(18, 107);
            txtDepartmentName.Name = "txtDepartmentName";
            txtDepartmentName.Size = new Size(254, 25);
            txtDepartmentName.TabIndex = 3;
            // 
            // lblDeptName
            // 
            lblDeptName.AutoSize = true;
            lblDeptName.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblDeptName.ForeColor = Color.FromArgb(51, 65, 85);
            lblDeptName.Location = new Point(16, 86);
            lblDeptName.Name = "lblDeptName";
            lblDeptName.Size = new Size(125, 17);
            lblDeptName.TabIndex = 2;
            lblDeptName.Text = "Department Name *";
            // 
            // txtDepartmentId
            // 
            txtDepartmentId.BackColor = Color.FromArgb(248, 250, 252);
            txtDepartmentId.Font = new Font("Segoe UI", 10F);
            txtDepartmentId.Location = new Point(18, 42);
            txtDepartmentId.Name = "txtDepartmentId";
            txtDepartmentId.ReadOnly = true;
            txtDepartmentId.Size = new Size(254, 25);
            txtDepartmentId.TabIndex = 1;
            // 
            // lblDeptId
            // 
            lblDeptId.AutoSize = true;
            lblDeptId.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblDeptId.ForeColor = Color.FromArgb(51, 65, 85);
            lblDeptId.Location = new Point(16, 21);
            lblDeptId.Name = "lblDeptId";
            lblDeptId.Size = new Size(100, 17);
            lblDeptId.TabIndex = 0;
            lblDeptId.Text = "Department ID";
            // 
            // panelGrid
            // 
            panelGrid.BackColor = Color.White;
            panelGrid.Controls.Add(dgvDepartments);
            panelGrid.Controls.Add(lblGridTitle);
            panelGrid.Location = new Point(322, 91);
            panelGrid.Name = "panelGrid";
            panelGrid.Size = new Size(402, 395);
            panelGrid.TabIndex = 2;
            // 
            // dgvDepartments
            // 
            dgvDepartments.AllowUserToAddRows = false;
            dgvDepartments.AllowUserToDeleteRows = false;
            dgvDepartments.AllowUserToResizeRows = false;
            dgvDepartments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDepartments.BackgroundColor = Color.White;
            dgvDepartments.BorderStyle = BorderStyle.None;
            dgvDepartments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDepartments.Columns.AddRange(new DataGridViewColumn[] { colDepartmentId, colDepartmentName });
            dgvDepartments.Location = new Point(16, 47);
            dgvDepartments.MultiSelect = false;
            dgvDepartments.Name = "dgvDepartments";
            dgvDepartments.ReadOnly = true;
            dgvDepartments.RowHeadersVisible = false;
            dgvDepartments.RowTemplate.Height = 36;
            dgvDepartments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDepartments.Size = new Size(370, 330);
            dgvDepartments.TabIndex = 1;
            // 
            // colDepartmentId
            // 
            colDepartmentId.DataPropertyName = "DepartmentId";
            colDepartmentId.FillWeight = 40F;
            colDepartmentId.HeaderText = "ID";
            colDepartmentId.Name = "colDepartmentId";
            colDepartmentId.ReadOnly = true;
            // 
            // colDepartmentName
            // 
            colDepartmentName.DataPropertyName = "DepartmentName";
            colDepartmentName.FillWeight = 160F;
            colDepartmentName.HeaderText = "Department Name";
            colDepartmentName.Name = "colDepartmentName";
            colDepartmentName.ReadOnly = true;
            // 
            // lblGridTitle
            // 
            lblGridTitle.AutoSize = true;
            lblGridTitle.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblGridTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblGridTitle.Location = new Point(14, 18);
            lblGridTitle.Name = "lblGridTitle";
            lblGridTitle.Size = new Size(137, 20);
            lblGridTitle.TabIndex = 0;
            lblGridTitle.Text = "Department List";
            // 
            // DepartmentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(740, 502);
            Controls.Add(panelGrid);
            Controls.Add(panelForm);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DepartmentForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Department Info Management";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            panelGrid.ResumeLayout(false);
            panelGrid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDepartments).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel panelForm;
        private Label lblDeptId;
        private TextBox txtDepartmentId;
        private Label lblDeptName;
        private TextBox txtDepartmentName;
        private Button btnSave;
        private Button btnClear;
        private Button btnDelete;
        private Panel panelGrid;
        private Label lblGridTitle;
        private DataGridView dgvDepartments;
        private DataGridViewTextBoxColumn colDepartmentId;
        private DataGridViewTextBoxColumn colDepartmentName;
    }
}
