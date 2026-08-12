using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using IssueTracker.WinFormsApp.Services;

namespace IssueTracker.WinFormsApp
{
    public partial class IssueForm : Form
    {
        private readonly IssueApiService _apiService;
        private readonly IssueViewModel? _existingIssue;
        private bool _isDarkMode;

        public IssueForm(IssueApiService apiService, bool isDarkMode = false)
        {
            InitializeComponent();
            _apiService = apiService;
            _existingIssue = null;
            _isDarkMode = isDarkMode;

            SetupEvents();
        }

        public IssueForm(IssueApiService apiService, IssueViewModel existingIssue, bool isDarkMode = false)
        {
            InitializeComponent();
            _apiService = apiService;
            _existingIssue = existingIssue;
            _isDarkMode = isDarkMode;

            SetupEvents();
        }

        private void SetupEvents()
        {
            this.Load += IssueForm_Load;
            btnSave.Click += btnSave_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            btnBrowseAttachment.Click += btnBrowseAttachment_Click;
        }

        private async void IssueForm_Load(object? sender, EventArgs e)
        {
            ApplyTheme();
            await LoadLookupDataAsync();

            if (_existingIssue != null)
            {
                lblTitle.Text = $"Edit Issue #{_existingIssue.IssueId}";
                this.Text = $"Edit Issue #{_existingIssue.IssueId}";

                txtTitle.Text = _existingIssue.Title;
                txtOwner.Text = _existingIssue.IssueOwner ?? "";
                cmbContactChannel.Text = _existingIssue.ContactChannel ?? "";
                txtDescription.Text = _existingIssue.Description ?? "";
                txtAttachmentPath.Text = _existingIssue.AttachmentPath ?? "";
                txtResolutionRemark.Text = _existingIssue.ResolutionRemark ?? "";

                cmbFormStatus.SelectedValue = _existingIssue.StatusId;
                cmbFormPriority.SelectedValue = _existingIssue.PriorityId;
                cmbFormIssueType.SelectedValue = _existingIssue.IssueTypeId;
                cmbFormDepartment.SelectedValue = _existingIssue.DepartmentId;
                cmbFormAssignee.SelectedValue = _existingIssue.AssigneeId ?? 0;
                cmbFormSupervisor.SelectedValue = _existingIssue.SupervisorId ?? 0;

                if (_existingIssue.StartDate.HasValue)
                {
                    dtpStartDate.Value = _existingIssue.StartDate.Value;
                    dtpStartDate.Checked = true;
                }
                else dtpStartDate.Checked = false;

                if (_existingIssue.DueDate.HasValue)
                {
                    dtpDueDate.Value = _existingIssue.DueDate.Value;
                    dtpDueDate.Checked = true;
                }
                else dtpDueDate.Checked = false;

                if (_existingIssue.ResponseDate.HasValue)
                {
                    dtpResponseDate.Value = _existingIssue.ResponseDate.Value;
                    dtpResponseDate.Checked = true;
                }
                else dtpResponseDate.Checked = false;

                btnSave.Visible = false;
                btnUpdate.Visible = true;
                btnDelete.Visible = true;
            }
            else
            {
                lblTitle.Text = "Create New Issue";
                this.Text = "Create New Issue";

                dtpStartDate.Value = DateTime.Now;
                dtpStartDate.Checked = false;
                dtpDueDate.Value = DateTime.Now.AddDays(7);
                dtpDueDate.Checked = false;
                dtpResponseDate.Value = DateTime.Now;
                dtpResponseDate.Checked = false;

                btnSave.Visible = true;
                btnUpdate.Visible = false;
                btnDelete.Visible = false;
            }
        }

        private async Task LoadLookupDataAsync()
        {
            try
            {
                var statuses = await _apiService.GetStatusesAsync();
                var priorities = await _apiService.GetPrioritiesAsync();
                var issueTypes = await _apiService.GetIssueTypesAsync();
                var departments = await _apiService.GetDepartmentsAsync();
                var staffs = await _apiService.GetStaffsAsync();

                cmbFormStatus.DataSource = new List<LookupItem>(statuses);
                cmbFormStatus.DisplayMember = "Name";
                cmbFormStatus.ValueMember = "Id";

                cmbFormPriority.DataSource = new List<LookupItem>(priorities);
                cmbFormPriority.DisplayMember = "Name";
                cmbFormPriority.ValueMember = "Id";

                cmbFormIssueType.DataSource = new List<LookupItem>(issueTypes);
                cmbFormIssueType.DisplayMember = "Name";
                cmbFormIssueType.ValueMember = "Id";

                cmbFormDepartment.DataSource = new List<LookupItem>(departments);
                cmbFormDepartment.DisplayMember = "Name";
                cmbFormDepartment.ValueMember = "Id";

                var assigneeList = new List<LookupItem> { new LookupItem { Id = 0, Name = "-- Unassigned --" } };
                assigneeList.AddRange(staffs);
                cmbFormAssignee.DataSource = assigneeList;
                cmbFormAssignee.DisplayMember = "Name";
                cmbFormAssignee.ValueMember = "Id";

                var supervisorList = new List<LookupItem> { new LookupItem { Id = 0, Name = "-- None --" } };
                supervisorList.AddRange(staffs);
                cmbFormSupervisor.DataSource = supervisorList;
                cmbFormSupervisor.DisplayMember = "Name";
                cmbFormSupervisor.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading lookup data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBrowseAttachment_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Select Attachment File",
                Filter = "All Files (*.*)|*.*|Document Files (*.pdf;*.docx;*.xlsx)|*.pdf;*.docx;*.xlsx|Image Files (*.jpg;*.png)|*.jpg;*.png"
            };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtAttachmentPath.Text = ofd.FileName;
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            txtTitle.Text = "";
            txtOwner.Text = "";
            cmbContactChannel.Text = "";
            txtDescription.Text = "";
            txtAttachmentPath.Text = "";
            txtResolutionRemark.Text = "";

            if (cmbFormStatus.Items.Count > 0) cmbFormStatus.SelectedIndex = 0;
            if (cmbFormPriority.Items.Count > 0) cmbFormPriority.SelectedIndex = 0;
            if (cmbFormIssueType.Items.Count > 0) cmbFormIssueType.SelectedIndex = 0;
            if (cmbFormDepartment.Items.Count > 0) cmbFormDepartment.SelectedIndex = 0;
            if (cmbFormAssignee.Items.Count > 0) cmbFormAssignee.SelectedIndex = 0;
            if (cmbFormSupervisor.Items.Count > 0) cmbFormSupervisor.SelectedIndex = 0;

            dtpStartDate.Value = DateTime.Now;
            dtpStartDate.Checked = false;
            dtpDueDate.Value = DateTime.Now.AddDays(7);
            dtpDueDate.Checked = false;
            dtpResponseDate.Value = DateTime.Now;
            dtpResponseDate.Checked = false;
        }

        private bool ValidateFormInput()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Title is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtOwner.Text))
            {
                MessageBox.Show("Issue Owner is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOwner.Focus();
                return false;
            }

            if (cmbFormStatus.SelectedValue == null)
            {
                MessageBox.Show("Status is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbFormPriority.SelectedValue == null)
            {
                MessageBox.Show("Priority is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbFormIssueType.SelectedValue == null)
            {
                MessageBox.Show("Issue Type is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbFormDepartment.SelectedValue == null)
            {
                MessageBox.Show("Department is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private async void btnSave_Click(object? sender, EventArgs e)
        {
            if (!ValidateFormInput()) return;

            int assigneeId = cmbFormAssignee.SelectedValue is int aId ? aId : 0;
            int supervisorId = cmbFormSupervisor.SelectedValue is int supId ? supId : 0;

            var model = new IssueViewModel
            {
                Title = txtTitle.Text.Trim(),
                StatusId = cmbFormStatus.SelectedValue is int sId ? sId : 0,
                PriorityId = cmbFormPriority.SelectedValue is int pId ? pId : 0,
                IssueTypeId = cmbFormIssueType.SelectedValue is int tId ? tId : 0,
                DepartmentId = cmbFormDepartment.SelectedValue is int dId ? dId : 0,
                AssigneeId = assigneeId > 0 ? assigneeId : null,
                SupervisorId = supervisorId > 0 ? supervisorId : null,
                IssueOwner = txtOwner.Text.Trim(),
                ContactChannel = string.IsNullOrWhiteSpace(cmbContactChannel.Text) ? null : cmbContactChannel.Text.Trim(),
                StartDate = dtpStartDate.Checked ? dtpStartDate.Value : null,
                DueDate = dtpDueDate.Checked ? dtpDueDate.Value : null,
                ResponseDate = dtpResponseDate.Checked ? dtpResponseDate.Value : null,
                AttachmentPath = string.IsNullOrWhiteSpace(txtAttachmentPath.Text) ? null : txtAttachmentPath.Text.Trim(),
                ResolutionRemark = string.IsNullOrWhiteSpace(txtResolutionRemark.Text) ? null : txtResolutionRemark.Text.Trim(),
                Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim(),
                CreatedBy = "Admin User"
            };

            var result = await _apiService.CreateIssueAsync(model);
            if (result.IsSuccess)
            {
                MessageBox.Show(result.Message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(result.Message, "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (_existingIssue == null) return;
            if (!ValidateFormInput()) return;

            int assigneeId = cmbFormAssignee.SelectedValue is int aId ? aId : 0;
            int supervisorId = cmbFormSupervisor.SelectedValue is int supId ? supId : 0;

            var model = new IssueViewModel
            {
                IssueId = _existingIssue.IssueId,
                Title = txtTitle.Text.Trim(),
                StatusId = cmbFormStatus.SelectedValue is int sId ? sId : 0,
                PriorityId = cmbFormPriority.SelectedValue is int pId ? pId : 0,
                IssueTypeId = cmbFormIssueType.SelectedValue is int tId ? tId : 0,
                DepartmentId = cmbFormDepartment.SelectedValue is int dId ? dId : 0,
                AssigneeId = assigneeId > 0 ? assigneeId : null,
                SupervisorId = supervisorId > 0 ? supervisorId : null,
                IssueOwner = txtOwner.Text.Trim(),
                ContactChannel = string.IsNullOrWhiteSpace(cmbContactChannel.Text) ? null : cmbContactChannel.Text.Trim(),
                StartDate = dtpStartDate.Checked ? dtpStartDate.Value : null,
                DueDate = dtpDueDate.Checked ? dtpDueDate.Value : null,
                ResponseDate = dtpResponseDate.Checked ? dtpResponseDate.Value : null,
                AttachmentPath = string.IsNullOrWhiteSpace(txtAttachmentPath.Text) ? null : txtAttachmentPath.Text.Trim(),
                ResolutionRemark = string.IsNullOrWhiteSpace(txtResolutionRemark.Text) ? null : txtResolutionRemark.Text.Trim(),
                Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim()
            };

            var result = await _apiService.UpdateIssueAsync(_existingIssue.IssueId, model);
            if (result.IsSuccess)
            {
                MessageBox.Show(result.Message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(result.Message, "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (_existingIssue == null) return;

            var confirm = MessageBox.Show($"Are you sure you want to delete Issue #{_existingIssue.IssueId} ({txtTitle.Text})?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            var result = await _apiService.DeleteIssueAsync(_existingIssue.IssueId);
            if (result.IsSuccess)
            {
                MessageBox.Show(result.Message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(result.Message, "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyTheme()
        {
            if (_isDarkMode)
            {
                this.BackColor = Color.FromArgb(15, 23, 42);
                panelMain.BackColor = Color.FromArgb(30, 41, 59);

                lblIssueTitle.ForeColor = Color.White;
                lblOwner.ForeColor = Color.White;
                lblContactChannel.ForeColor = Color.White;
                lblDepartment.ForeColor = Color.White;
                lblStatus.ForeColor = Color.White;
                lblPriority.ForeColor = Color.White;
                lblIssueType.ForeColor = Color.White;
                lblAssignee.ForeColor = Color.White;
                lblSupervisor.ForeColor = Color.White;
                lblStartDate.ForeColor = Color.White;
                lblDueDate.ForeColor = Color.White;
                lblResponseDate.ForeColor = Color.White;
                lblAttachmentPath.ForeColor = Color.White;
                lblDescription.ForeColor = Color.White;
                lblResolutionRemark.ForeColor = Color.White;

                txtTitle.BackColor = Color.FromArgb(51, 65, 85); txtTitle.ForeColor = Color.White;
                txtOwner.BackColor = Color.FromArgb(51, 65, 85); txtOwner.ForeColor = Color.White;
                txtAttachmentPath.BackColor = Color.FromArgb(51, 65, 85); txtAttachmentPath.ForeColor = Color.White;
                txtDescription.BackColor = Color.FromArgb(51, 65, 85); txtDescription.ForeColor = Color.White;
                txtResolutionRemark.BackColor = Color.FromArgb(51, 65, 85); txtResolutionRemark.ForeColor = Color.White;
            }
            else
            {
                this.BackColor = Color.FromArgb(248, 250, 252);
                panelMain.BackColor = Color.White;

                lblIssueTitle.ForeColor = Color.FromArgb(51, 65, 85);
                lblOwner.ForeColor = Color.FromArgb(51, 65, 85);
                lblContactChannel.ForeColor = Color.FromArgb(51, 65, 85);
                lblDepartment.ForeColor = Color.FromArgb(51, 65, 85);
                lblStatus.ForeColor = Color.FromArgb(51, 65, 85);
                lblPriority.ForeColor = Color.FromArgb(51, 65, 85);
                lblIssueType.ForeColor = Color.FromArgb(51, 65, 85);
                lblAssignee.ForeColor = Color.FromArgb(51, 65, 85);
                lblSupervisor.ForeColor = Color.FromArgb(51, 65, 85);
                lblStartDate.ForeColor = Color.FromArgb(51, 65, 85);
                lblDueDate.ForeColor = Color.FromArgb(51, 65, 85);
                lblResponseDate.ForeColor = Color.FromArgb(51, 65, 85);
                lblAttachmentPath.ForeColor = Color.FromArgb(51, 65, 85);
                lblDescription.ForeColor = Color.FromArgb(51, 65, 85);
                lblResolutionRemark.ForeColor = Color.FromArgb(51, 65, 85);

                txtTitle.BackColor = Color.White; txtTitle.ForeColor = Color.Black;
                txtOwner.BackColor = Color.White; txtOwner.ForeColor = Color.Black;
                txtAttachmentPath.BackColor = Color.White; txtAttachmentPath.ForeColor = Color.Black;
                txtDescription.BackColor = Color.White; txtDescription.ForeColor = Color.Black;
                txtResolutionRemark.BackColor = Color.White; txtResolutionRemark.ForeColor = Color.Black;
            }
        }
    }
}
