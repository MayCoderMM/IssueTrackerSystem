namespace IssueTracker.WinFormsApp
{
    partial class IssueForm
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
            panelMain = new Panel();
            btnCancel = new Button();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnSave = new Button();
            txtResolutionRemark = new TextBox();
            lblResolutionRemark = new Label();
            txtDescription = new TextBox();
            lblDescription = new Label();
            btnBrowseAttachment = new Button();
            txtAttachmentPath = new TextBox();
            lblAttachmentPath = new Label();
            dtpResponseDate = new DateTimePicker();
            lblResponseDate = new Label();
            dtpDueDate = new DateTimePicker();
            lblDueDate = new Label();
            dtpStartDate = new DateTimePicker();
            lblStartDate = new Label();
            cmbFormSupervisor = new ComboBox();
            lblSupervisor = new Label();
            cmbFormAssignee = new ComboBox();
            lblAssignee = new Label();
            cmbFormIssueType = new ComboBox();
            lblIssueType = new Label();
            cmbFormPriority = new ComboBox();
            lblPriority = new Label();
            cmbFormStatus = new ComboBox();
            lblStatus = new Label();
            cmbFormDepartment = new ComboBox();
            lblDepartment = new Label();
            cmbContactChannel = new ComboBox();
            lblContactChannel = new Label();
            txtOwner = new TextBox();
            lblOwner = new Label();
            txtTitle = new TextBox();
            lblIssueTitle = new Label();
            panelHeader.SuspendLayout();
            panelMain.SuspendLayout();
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
            panelHeader.Size = new Size(820, 75);
            panelHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(224, 231, 255);
            lblSubtitle.Location = new Point(22, 42);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(328, 15);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Enter issue details, dates, staff assignments, and resolution notes";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(265, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Issue Details & Management";
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.White;
            panelMain.Controls.Add(btnCancel);
            panelMain.Controls.Add(btnClear);
            panelMain.Controls.Add(btnDelete);
            panelMain.Controls.Add(btnUpdate);
            panelMain.Controls.Add(btnSave);
            panelMain.Controls.Add(txtResolutionRemark);
            panelMain.Controls.Add(lblResolutionRemark);
            panelMain.Controls.Add(txtDescription);
            panelMain.Controls.Add(lblDescription);
            panelMain.Controls.Add(btnBrowseAttachment);
            panelMain.Controls.Add(txtAttachmentPath);
            panelMain.Controls.Add(lblAttachmentPath);
            panelMain.Controls.Add(dtpResponseDate);
            panelMain.Controls.Add(lblResponseDate);
            panelMain.Controls.Add(dtpDueDate);
            panelMain.Controls.Add(lblDueDate);
            panelMain.Controls.Add(dtpStartDate);
            panelMain.Controls.Add(lblStartDate);
            panelMain.Controls.Add(cmbFormSupervisor);
            panelMain.Controls.Add(lblSupervisor);
            panelMain.Controls.Add(cmbFormAssignee);
            panelMain.Controls.Add(lblAssignee);
            panelMain.Controls.Add(cmbFormIssueType);
            panelMain.Controls.Add(lblIssueType);
            panelMain.Controls.Add(cmbFormPriority);
            panelMain.Controls.Add(lblPriority);
            panelMain.Controls.Add(cmbFormStatus);
            panelMain.Controls.Add(lblStatus);
            panelMain.Controls.Add(cmbFormDepartment);
            panelMain.Controls.Add(lblDepartment);
            panelMain.Controls.Add(cmbContactChannel);
            panelMain.Controls.Add(lblContactChannel);
            panelMain.Controls.Add(txtOwner);
            panelMain.Controls.Add(lblOwner);
            panelMain.Controls.Add(txtTitle);
            panelMain.Controls.Add(lblIssueTitle);
            panelMain.Location = new Point(16, 91);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(788, 520);
            panelMain.TabIndex = 1;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(241, 245, 249);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(71, 85, 105);
            btnCancel.Location = new Point(480, 462);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(95, 38);
            btnCancel.TabIndex = 35;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(241, 245, 249);
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnClear.ForeColor = Color.FromArgb(71, 85, 105);
            btnClear.Location = new Point(375, 462);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(95, 38);
            btnClear.TabIndex = 34;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(239, 68, 68);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(270, 462);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(95, 38);
            btnDelete.TabIndex = 33;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Visible = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(249, 115, 22);
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(155, 462);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(105, 38);
            btnUpdate.TabIndex = 32;
            btnUpdate.Text = "Update Issue";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Visible = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(34, 197, 94);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(20, 462);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(125, 38);
            btnSave.TabIndex = 31;
            btnSave.Text = "Save Issue";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // txtResolutionRemark
            // 
            txtResolutionRemark.Font = new Font("Segoe UI", 9.5F);
            txtResolutionRemark.Location = new Point(410, 360);
            txtResolutionRemark.Multiline = true;
            txtResolutionRemark.Name = "txtResolutionRemark";
            txtResolutionRemark.Size = new Size(355, 80);
            txtResolutionRemark.TabIndex = 30;
            // 
            // lblResolutionRemark
            // 
            lblResolutionRemark.AutoSize = true;
            lblResolutionRemark.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblResolutionRemark.ForeColor = Color.FromArgb(51, 65, 85);
            lblResolutionRemark.Location = new Point(410, 342);
            lblResolutionRemark.Name = "lblResolutionRemark";
            lblResolutionRemark.Size = new Size(108, 15);
            lblResolutionRemark.TabIndex = 29;
            lblResolutionRemark.Text = "Resolution Remark";
            // 
            // txtDescription
            // 
            txtDescription.Font = new Font("Segoe UI", 9.5F);
            txtDescription.Location = new Point(20, 360);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(370, 80);
            txtDescription.TabIndex = 28;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblDescription.ForeColor = Color.FromArgb(51, 65, 85);
            lblDescription.Location = new Point(20, 342);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(68, 15);
            lblDescription.TabIndex = 27;
            lblDescription.Text = "Description";
            // 
            // btnBrowseAttachment
            // 
            btnBrowseAttachment.BackColor = Color.FromArgb(241, 245, 249);
            btnBrowseAttachment.FlatAppearance.BorderSize = 0;
            btnBrowseAttachment.FlatStyle = FlatStyle.Flat;
            btnBrowseAttachment.Font = new Font("Segoe UI", 8.5F);
            btnBrowseAttachment.ForeColor = Color.FromArgb(71, 85, 105);
            btnBrowseAttachment.Location = new Point(710, 280);
            btnBrowseAttachment.Name = "btnBrowseAttachment";
            btnBrowseAttachment.Size = new Size(55, 25);
            btnBrowseAttachment.TabIndex = 26;
            btnBrowseAttachment.Text = "Browse";
            btnBrowseAttachment.UseVisualStyleBackColor = false;
            // 
            // txtAttachmentPath
            // 
            txtAttachmentPath.Font = new Font("Segoe UI", 9.5F);
            txtAttachmentPath.Location = new Point(510, 280);
            txtAttachmentPath.Name = "txtAttachmentPath";
            txtAttachmentPath.Size = new Size(195, 25);
            txtAttachmentPath.TabIndex = 25;
            // 
            // lblAttachmentPath
            // 
            lblAttachmentPath.AutoSize = true;
            lblAttachmentPath.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblAttachmentPath.ForeColor = Color.FromArgb(51, 65, 85);
            lblAttachmentPath.Location = new Point(510, 262);
            lblAttachmentPath.Name = "lblAttachmentPath";
            lblAttachmentPath.Size = new Size(96, 15);
            lblAttachmentPath.TabIndex = 24;
            lblAttachmentPath.Text = "Attachment Path";
            // 
            // dtpResponseDate
            // 
            dtpResponseDate.CustomFormat = "yyyy-MM-dd";
            dtpResponseDate.Font = new Font("Segoe UI", 9.5F);
            dtpResponseDate.Format = DateTimePickerFormat.Custom;
            dtpResponseDate.Location = new Point(345, 280);
            dtpResponseDate.Name = "dtpResponseDate";
            dtpResponseDate.ShowCheckBox = true;
            dtpResponseDate.Size = new Size(145, 25);
            dtpResponseDate.TabIndex = 23;
            // 
            // lblResponseDate
            // 
            lblResponseDate.AutoSize = true;
            lblResponseDate.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblResponseDate.ForeColor = Color.FromArgb(51, 65, 85);
            lblResponseDate.Location = new Point(345, 262);
            lblResponseDate.Name = "lblResponseDate";
            lblResponseDate.Size = new Size(86, 15);
            lblResponseDate.TabIndex = 22;
            lblResponseDate.Text = "Response Date";
            // 
            // dtpDueDate
            // 
            dtpDueDate.CustomFormat = "yyyy-MM-dd";
            dtpDueDate.Font = new Font("Segoe UI", 9.5F);
            dtpDueDate.Format = DateTimePickerFormat.Custom;
            dtpDueDate.Location = new Point(180, 280);
            dtpDueDate.Name = "dtpDueDate";
            dtpDueDate.ShowCheckBox = true;
            dtpDueDate.Size = new Size(145, 25);
            dtpDueDate.TabIndex = 21;
            // 
            // lblDueDate
            // 
            lblDueDate.AutoSize = true;
            lblDueDate.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblDueDate.ForeColor = Color.FromArgb(51, 65, 85);
            lblDueDate.Location = new Point(180, 262);
            lblDueDate.Name = "lblDueDate";
            lblDueDate.Size = new Size(58, 15);
            lblDueDate.TabIndex = 20;
            lblDueDate.Text = "Due Date";
            // 
            // dtpStartDate
            // 
            dtpStartDate.CustomFormat = "yyyy-MM-dd";
            dtpStartDate.Font = new Font("Segoe UI", 9.5F);
            dtpStartDate.Format = DateTimePickerFormat.Custom;
            dtpStartDate.Location = new Point(20, 280);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.ShowCheckBox = true;
            dtpStartDate.Size = new Size(145, 25);
            dtpStartDate.TabIndex = 19;
            // 
            // lblStartDate
            // 
            lblStartDate.AutoSize = true;
            lblStartDate.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblStartDate.ForeColor = Color.FromArgb(51, 65, 85);
            lblStartDate.Location = new Point(20, 262);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(61, 15);
            lblStartDate.TabIndex = 18;
            lblStartDate.Text = "Start Date";
            // 
            // cmbFormSupervisor
            // 
            cmbFormSupervisor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFormSupervisor.Font = new Font("Segoe UI", 9.5F);
            cmbFormSupervisor.FormattingEnabled = true;
            cmbFormSupervisor.Location = new Point(575, 198);
            cmbFormSupervisor.Name = "cmbFormSupervisor";
            cmbFormSupervisor.Size = new Size(190, 25);
            cmbFormSupervisor.TabIndex = 17;
            // 
            // lblSupervisor
            // 
            lblSupervisor.AutoSize = true;
            lblSupervisor.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblSupervisor.ForeColor = Color.FromArgb(51, 65, 85);
            lblSupervisor.Location = new Point(575, 180);
            lblSupervisor.Name = "lblSupervisor";
            lblSupervisor.Size = new Size(100, 15);
            lblSupervisor.TabIndex = 16;
            lblSupervisor.Text = "Supervisor (Staff)";
            // 
            // cmbFormAssignee
            // 
            cmbFormAssignee.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFormAssignee.Font = new Font("Segoe UI", 9.5F);
            cmbFormAssignee.FormattingEnabled = true;
            cmbFormAssignee.Location = new Point(370, 198);
            cmbFormAssignee.Name = "cmbFormAssignee";
            cmbFormAssignee.Size = new Size(190, 25);
            cmbFormAssignee.TabIndex = 15;
            // 
            // lblAssignee
            // 
            lblAssignee.AutoSize = true;
            lblAssignee.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblAssignee.ForeColor = Color.FromArgb(51, 65, 85);
            lblAssignee.Location = new Point(370, 180);
            lblAssignee.Name = "lblAssignee";
            lblAssignee.Size = new Size(91, 15);
            lblAssignee.TabIndex = 14;
            lblAssignee.Text = "Assignee (Staff)";
            // 
            // cmbFormIssueType
            // 
            cmbFormIssueType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFormIssueType.Font = new Font("Segoe UI", 9.5F);
            cmbFormIssueType.FormattingEnabled = true;
            cmbFormIssueType.Location = new Point(195, 198);
            cmbFormIssueType.Name = "cmbFormIssueType";
            cmbFormIssueType.Size = new Size(160, 25);
            cmbFormIssueType.TabIndex = 13;
            // 
            // lblIssueType
            // 
            lblIssueType.AutoSize = true;
            lblIssueType.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblIssueType.ForeColor = Color.FromArgb(51, 65, 85);
            lblIssueType.Location = new Point(195, 180);
            lblIssueType.Name = "lblIssueType";
            lblIssueType.Size = new Size(71, 15);
            lblIssueType.TabIndex = 12;
            lblIssueType.Text = "Issue Type *";
            // 
            // cmbFormPriority
            // 
            cmbFormPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFormPriority.Font = new Font("Segoe UI", 9.5F);
            cmbFormPriority.FormattingEnabled = true;
            cmbFormPriority.Location = new Point(20, 198);
            cmbFormPriority.Name = "cmbFormPriority";
            cmbFormPriority.Size = new Size(160, 25);
            cmbFormPriority.TabIndex = 11;
            // 
            // lblPriority
            // 
            lblPriority.AutoSize = true;
            lblPriority.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblPriority.ForeColor = Color.FromArgb(51, 65, 85);
            lblPriority.Location = new Point(20, 180);
            lblPriority.Name = "lblPriority";
            lblPriority.Size = new Size(54, 15);
            lblPriority.TabIndex = 10;
            lblPriority.Text = "Priority *";
            // 
            // cmbFormStatus
            // 
            cmbFormStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFormStatus.Font = new Font("Segoe UI", 9.5F);
            cmbFormStatus.FormattingEnabled = true;
            cmbFormStatus.Location = new Point(605, 118);
            cmbFormStatus.Name = "cmbFormStatus";
            cmbFormStatus.Size = new Size(160, 25);
            cmbFormStatus.TabIndex = 9;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(51, 65, 85);
            lblStatus.Location = new Point(605, 100);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(49, 15);
            lblStatus.TabIndex = 8;
            lblStatus.Text = "Status *";
            // 
            // cmbFormDepartment
            // 
            cmbFormDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFormDepartment.Font = new Font("Segoe UI", 9.5F);
            cmbFormDepartment.FormattingEnabled = true;
            cmbFormDepartment.Location = new Point(415, 118);
            cmbFormDepartment.Name = "cmbFormDepartment";
            cmbFormDepartment.Size = new Size(175, 25);
            cmbFormDepartment.TabIndex = 7;
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblDepartment.ForeColor = Color.FromArgb(51, 65, 85);
            lblDepartment.Location = new Point(415, 100);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(80, 15);
            lblDepartment.TabIndex = 6;
            lblDepartment.Text = "Department *";
            // 
            // cmbContactChannel
            // 
            cmbContactChannel.Font = new Font("Segoe UI", 9.5F);
            cmbContactChannel.FormattingEnabled = true;
            cmbContactChannel.Items.AddRange(new object[] { "Email", "Phone", "Teams", "Portal", "In Person", "Other" });
            cmbContactChannel.Location = new Point(245, 118);
            cmbContactChannel.Name = "cmbContactChannel";
            cmbContactChannel.Size = new Size(155, 25);
            cmbContactChannel.TabIndex = 5;
            // 
            // lblContactChannel
            // 
            lblContactChannel.AutoSize = true;
            lblContactChannel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblContactChannel.ForeColor = Color.FromArgb(51, 65, 85);
            lblContactChannel.Location = new Point(245, 100);
            lblContactChannel.Name = "lblContactChannel";
            lblContactChannel.Size = new Size(95, 15);
            lblContactChannel.TabIndex = 4;
            lblContactChannel.Text = "Contact Channel";
            // 
            // txtOwner
            // 
            txtOwner.Font = new Font("Segoe UI", 9.5F);
            txtOwner.Location = new Point(20, 118);
            txtOwner.Name = "txtOwner";
            txtOwner.Size = new Size(210, 25);
            txtOwner.TabIndex = 3;
            // 
            // lblOwner
            // 
            lblOwner.AutoSize = true;
            lblOwner.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblOwner.ForeColor = Color.FromArgb(51, 65, 85);
            lblOwner.Location = new Point(20, 100);
            lblOwner.Name = "lblOwner";
            lblOwner.Size = new Size(81, 15);
            lblOwner.TabIndex = 2;
            lblOwner.Text = "Issue Owner *";
            // 
            // txtTitle
            // 
            txtTitle.Font = new Font("Segoe UI", 9.5F);
            txtTitle.Location = new Point(20, 42);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(745, 25);
            txtTitle.TabIndex = 1;
            // 
            // lblIssueTitle
            // 
            lblIssueTitle.AutoSize = true;
            lblIssueTitle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblIssueTitle.ForeColor = Color.FromArgb(51, 65, 85);
            lblIssueTitle.Location = new Point(20, 24);
            lblIssueTitle.Name = "lblIssueTitle";
            lblIssueTitle.Size = new Size(71, 15);
            lblIssueTitle.TabIndex = 0;
            lblIssueTitle.Text = "Issue Title *";
            // 
            // IssueForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(820, 626);
            Controls.Add(panelMain);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "IssueForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Issue Management";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel panelMain;
        private Label lblIssueTitle;
        private TextBox txtTitle;
        private Label lblOwner;
        private TextBox txtOwner;
        private Label lblContactChannel;
        private ComboBox cmbContactChannel;
        private Label lblDepartment;
        private ComboBox cmbFormDepartment;
        private Label lblStatus;
        private ComboBox cmbFormStatus;
        private Label lblPriority;
        private ComboBox cmbFormPriority;
        private Label lblIssueType;
        private ComboBox cmbFormIssueType;
        private Label lblAssignee;
        private ComboBox cmbFormAssignee;
        private Label lblSupervisor;
        private ComboBox cmbFormSupervisor;
        private Label lblStartDate;
        private DateTimePicker dtpStartDate;
        private Label lblDueDate;
        private DateTimePicker dtpDueDate;
        private Label lblResponseDate;
        private DateTimePicker dtpResponseDate;
        private Label lblAttachmentPath;
        private TextBox txtAttachmentPath;
        private Button btnBrowseAttachment;
        private Label lblDescription;
        private TextBox txtDescription;
        private Label lblResolutionRemark;
        private TextBox txtResolutionRemark;
        private Button btnSave;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnCancel;
    }
}
