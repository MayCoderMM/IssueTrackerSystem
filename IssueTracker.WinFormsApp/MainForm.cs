using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using IssueTracker.WinFormsApp.Services;

namespace IssueTracker.WinFormsApp
{
    public partial class MainForm : Form
    {
        private readonly IssueApiService _apiService;
        private List<IssueViewModel> _currentIssues = new List<IssueViewModel>();
        private int? _selectedIssueId = null;
        private bool _isDarkMode = false;

        public MainForm()
        {
            InitializeComponent();
            _apiService = new IssueApiService();
            SetupFormEvents();
            ConfigureDataGridView();
        }

        private void SetupFormEvents()
        {
            this.Load += MainForm_Load;

            // Filter actions
            btnSearch.Click += btnSearch_Click;
            btnClear.Click += btnClear_Click;
            txtSearch.KeyDown += TxtSearch_KeyDown;

            // Form actions
            btnNew.Click += btnNew_Click;
            btnSave.Click += btnSave_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClearForm.Click += btnClearForm_Click;

            // List actions
            btnRefresh.Click += btnRefresh_Click;
            dgvIssues.SelectionChanged += dgvIssues_SelectionChanged;
            dgvIssues.CellPainting += dgvIssues_CellPainting;

            // Navigation & Extra features
            btnReports.Click += btnReports_Click;
            btnExit.Click += (s, e) => Application.Exit();
            btnIssueLists.Click += async (s, e) => await LoadIssuesAsync();
            btnCreateIssue.Click += (s, e) => btnNew_Click(s, e);
            chkDarkMode.CheckedChanged += chkDarkMode_CheckedChanged;
        }

        private int GetSelectedLookupId(ComboBox combo)
        {
            if (combo.SelectedItem is LookupItem item) return item.Id;
            if (combo.SelectedValue is int id) return id;
            if (combo.SelectedValue != null && int.TryParse(combo.SelectedValue.ToString(), out int parsedId)) return parsedId;
            return 0;
        }

        private void ConfigureDataGridView()
        {
            dgvIssues.AutoGenerateColumns = false;
            dgvIssues.RowTemplate.Height = 38;
            dgvIssues.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvIssues.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvIssues.ColumnHeadersHeight = 40;
            dgvIssues.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvIssues.MultiSelect = false;

            // Map data property names correctly
            colIssueId.DataPropertyName = "IssueId";
            colTitle.DataPropertyName = "Title";
            colStatus.DataPropertyName = "StatusName";
            colPriority.DataPropertyName = "PriorityName";
            colIssueType.DataPropertyName = "IssueTypeName";
            colDepartment.DataPropertyName = "DepartmentName";
            colOwner.DataPropertyName = "IssueOwner";
            colCreatedDate.DataPropertyName = "CreatedDate";
        }

        private async void MainForm_Load(object? sender, EventArgs e)
        {
            await LoadLookupDataAsync();
            await LoadIssuesAsync();

            // Wire combo box selection changes after initial load
            cmbStatus.SelectedIndexChanged += async (s, ev) => await LoadIssuesAsync();
            cmbPriority.SelectedIndexChanged += async (s, ev) => await LoadIssuesAsync();
            cmbDepartment.SelectedIndexChanged += async (s, ev) => await LoadIssuesAsync();

            ApplyTheme();
        }

        private async Task LoadLookupDataAsync()
        {
            try
            {
                var statuses = await _apiService.GetStatusesAsync();
                var priorities = await _apiService.GetPrioritiesAsync();
                var issueTypes = await _apiService.GetIssueTypesAsync();
                var departments = await _apiService.GetDepartmentsAsync();

                // Setup Filter Status Combo
                var filterStatuses = new List<LookupItem> { new LookupItem { Id = 0, Name = "All" } };
                filterStatuses.AddRange(statuses);
                cmbStatus.DataSource = filterStatuses;
                cmbStatus.DisplayMember = "Name";
                cmbStatus.ValueMember = "Id";

                // Setup Filter Priority Combo
                var filterPriorities = new List<LookupItem> { new LookupItem { Id = 0, Name = "All" } };
                filterPriorities.AddRange(priorities);
                cmbPriority.DataSource = filterPriorities;
                cmbPriority.DisplayMember = "Name";
                cmbPriority.ValueMember = "Id";

                // Setup Filter Department Combo
                var filterDepartments = new List<LookupItem> { new LookupItem { Id = 0, Name = "All" } };
                filterDepartments.AddRange(departments);
                cmbDepartment.DataSource = filterDepartments;
                cmbDepartment.DisplayMember = "Name";
                cmbDepartment.ValueMember = "Id";

                // Setup Form Status Combo
                cmbFormStatus.DataSource = new List<LookupItem>(statuses);
                cmbFormStatus.DisplayMember = "Name";
                cmbFormStatus.ValueMember = "Id";

                // Setup Form Priority Combo
                cmbFormPriority.DataSource = new List<LookupItem>(priorities);
                cmbFormPriority.DisplayMember = "Name";
                cmbFormPriority.ValueMember = "Id";

                // Setup Form Issue Type Combo
                cmbFormIssueType.DataSource = new List<LookupItem>(issueTypes);
                cmbFormIssueType.DisplayMember = "Name";
                cmbFormIssueType.ValueMember = "Id";

                // Setup Form Department Combo
                cmbFormDepartment.DataSource = new List<LookupItem>(departments);
                cmbFormDepartment.DisplayMember = "Name";
                cmbFormDepartment.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading lookup data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadIssuesAsync()
        {
            try
            {
                string? search = !string.IsNullOrWhiteSpace(txtSearch.Text) && txtSearch.Text != "Search by title or description..." ? txtSearch.Text.Trim() : null;
                int sId = GetSelectedLookupId(cmbStatus);
                int pId = GetSelectedLookupId(cmbPriority);
                int dId = GetSelectedLookupId(cmbDepartment);

                int? statusId = sId > 0 ? sId : null;
                int? priorityId = pId > 0 ? pId : null;
                int? departmentId = dId > 0 ? dId : null;

                _currentIssues = await _apiService.GetIssuesAsync(search, statusId, priorityId, departmentId);

                dgvIssues.DataSource = null;
                dgvIssues.DataSource = _currentIssues;

                lblIssueList.Text = $"Issues List (Total: {_currentIssues.Count})";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading issues: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSearch_Click(sender, e);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            await LoadIssuesAsync();
        }

        private async void btnClear_Click(object? sender, EventArgs e)
        {
            txtSearch.Text = "";
            if (cmbStatus.Items.Count > 0) cmbStatus.SelectedIndex = 0;
            if (cmbPriority.Items.Count > 0) cmbPriority.SelectedIndex = 0;
            if (cmbDepartment.Items.Count > 0) cmbDepartment.SelectedIndex = 0;
            await LoadIssuesAsync();
        }

        private void btnNew_Click(object? sender, EventArgs e)
        {
            ClearFormFields();
        }

        private void btnClearForm_Click(object? sender, EventArgs e)
        {
            ClearFormFields();
        }

        private void ClearFormFields()
        {
            _selectedIssueId = null;
            txtTitle.Text = "";
            txtOwner.Text = "";
            txtDescription.Text = "";

            if (cmbFormStatus.Items.Count > 0) cmbFormStatus.SelectedIndex = 0;
            if (cmbFormPriority.Items.Count > 0) cmbFormPriority.SelectedIndex = 0;
            if (cmbFormIssueType.Items.Count > 0) cmbFormIssueType.SelectedIndex = 0;
            if (cmbFormDepartment.Items.Count > 0) cmbFormDepartment.SelectedIndex = 0;

            dgvIssues.ClearSelection();
        }

        private async void btnSave_Click(object? sender, EventArgs e)
        {
            if (!ValidateFormInput()) return;

            var model = new IssueViewModel
            {
                Title = txtTitle.Text.Trim(),
                StatusId = cmbFormStatus.SelectedValue is int sId ? sId : 0,
                PriorityId = cmbFormPriority.SelectedValue is int pId ? pId : 0,
                IssueTypeId = cmbFormIssueType.SelectedValue is int tId ? tId : 0,
                DepartmentId = cmbFormDepartment.SelectedValue is int dId ? dId : 0,
                IssueOwner = txtOwner.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                CreatedBy = "Admin User"
            };

            var result = await _apiService.CreateIssueAsync(model);
            if (result.IsSuccess)
            {
                MessageBox.Show(result.Message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFormFields();
                await LoadIssuesAsync();
            }
            else
            {
                MessageBox.Show(result.Message, "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!_selectedIssueId.HasValue)
            {
                MessageBox.Show("Please select an issue from the list to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateFormInput()) return;

            var model = new IssueViewModel
            {
                IssueId = _selectedIssueId.Value,
                Title = txtTitle.Text.Trim(),
                StatusId = cmbFormStatus.SelectedValue is int sId ? sId : 0,
                PriorityId = cmbFormPriority.SelectedValue is int pId ? pId : 0,
                IssueTypeId = cmbFormIssueType.SelectedValue is int tId ? tId : 0,
                DepartmentId = cmbFormDepartment.SelectedValue is int dId ? dId : 0,
                IssueOwner = txtOwner.Text.Trim(),
                Description = txtDescription.Text.Trim()
            };

            var result = await _apiService.UpdateIssueAsync(_selectedIssueId.Value, model);
            if (result.IsSuccess)
            {
                MessageBox.Show(result.Message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadIssuesAsync();
            }
            else
            {
                MessageBox.Show(result.Message, "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!_selectedIssueId.HasValue)
            {
                MessageBox.Show("Please select an issue from the list to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Are you sure you want to delete Issue #{_selectedIssueId.Value} ({txtTitle.Text})?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            var result = await _apiService.DeleteIssueAsync(_selectedIssueId.Value);
            if (result.IsSuccess)
            {
                MessageBox.Show(result.Message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFormFields();
                await LoadIssuesAsync();
            }
            else
            {
                MessageBox.Show(result.Message, "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnRefresh_Click(object? sender, EventArgs e)
        {
            await LoadIssuesAsync();
        }

        private bool ValidateFormInput()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Title is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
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

        private void dgvIssues_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvIssues.SelectedRows.Count > 0)
            {
                var row = dgvIssues.SelectedRows[0];
                if (row.DataBoundItem is IssueViewModel issue)
                {
                    _selectedIssueId = issue.IssueId;
                    txtTitle.Text = issue.Title;
                    txtOwner.Text = issue.IssueOwner ?? "";
                    txtDescription.Text = issue.Description ?? "";

                    cmbFormStatus.SelectedValue = issue.StatusId;
                    cmbFormPriority.SelectedValue = issue.PriorityId;
                    cmbFormIssueType.SelectedValue = issue.IssueTypeId;
                    cmbFormDepartment.SelectedValue = issue.DepartmentId;
                }
            }
        }

        private void dgvIssues_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string columnName = dgvIssues.Columns[e.ColumnIndex].Name;

            if (columnName == "colStatus" || columnName == "colPriority")
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentForeground);

                string val = e.Value?.ToString() ?? "";
                if (string.IsNullOrWhiteSpace(val))
                {
                    e.Handled = true;
                    return;
                }

                Color bgColor;
                Color textColor;

                if (columnName == "colStatus")
                {
                    switch (val.ToLower())
                    {
                        case "open":
                            bgColor = Color.FromArgb(220, 252, 231); // Soft Green
                            textColor = Color.FromArgb(21, 128, 61);
                            break;
                        case "processing":
                            bgColor = Color.FromArgb(219, 234, 254); // Soft Blue
                            textColor = Color.FromArgb(29, 78, 216);
                            break;
                        case "pending":
                            bgColor = Color.FromArgb(255, 237, 213); // Soft Orange
                            textColor = Color.FromArgb(194, 65, 12);
                            break;
                        case "closed":
                        default:
                            bgColor = Color.FromArgb(243, 244, 246); // Soft Grey
                            textColor = Color.FromArgb(75, 85, 99);
                            break;
                    }
                }
                else // colPriority
                {
                    switch (val.ToLower())
                    {
                        case "high":
                            bgColor = Color.FromArgb(254, 226, 226); // Soft Red
                            textColor = Color.FromArgb(185, 28, 28);
                            break;
                        case "medium":
                            bgColor = Color.FromArgb(254, 249, 195); // Soft Yellow
                            textColor = Color.FromArgb(161, 98, 7);
                            break;
                        case "low":
                        default:
                            bgColor = Color.FromArgb(220, 252, 231); // Soft Green
                            textColor = Color.FromArgb(21, 128, 61);
                            break;
                    }
                }

                // Measure Text and Draw Rounded Pill Badge
                using (Font font = new Font("Segoe UI", 8.5F, FontStyle.Bold))
                {
                    Size textSize = TextRenderer.MeasureText(val, font);
                    int badgeWidth = Math.Max(textSize.Width + 16, 75);
                    int badgeHeight = 22;

                    int rectX = e.CellBounds.X + (e.CellBounds.Width - badgeWidth) / 2;
                    int rectY = e.CellBounds.Y + (e.CellBounds.Height - badgeHeight) / 2;
                    Rectangle pillRect = new Rectangle(rectX, rectY, badgeWidth, badgeHeight);

                    using (GraphicsPath path = GetRoundedRectPath(pillRect, 10))
                    using (SolidBrush bgBrush = new SolidBrush(bgColor))
                    using (SolidBrush textBrush = new SolidBrush(textColor))
                    {
                        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        e.Graphics.FillPath(bgBrush, path);

                        TextRenderer.DrawText(e.Graphics, val, font, pillRect, textColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    }
                }

                e.Handled = true;
            }
        }

        private GraphicsPath GetRoundedRectPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;
            Rectangle arc = new Rectangle(rect.X, rect.Y, diameter, diameter);

            // top left arc
            path.AddArc(arc, 180, 90);

            // top right arc
            arc.X = rect.Right - diameter;
            path.AddArc(arc, 270, 90);

            // bottom right arc
            arc.Y = rect.Bottom - diameter;
            path.AddArc(arc, 0, 90);

            // bottom left arc
            arc.X = rect.X;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }

        private void btnReports_Click(object? sender, EventArgs e)
        {
            if (_currentIssues.Count == 0)
            {
                MessageBox.Show("No issue records available to export.", "Export Reports", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "CSV File (*.csv)|*.csv|All Files (*.*)|*.*",
                FileName = $"Issue_Tracker_Report_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    ExcelExporter.ExportToCsv(_currentIssues, sfd.FileName);
                    MessageBox.Show("Report exported successfully to:\n" + sfd.FileName, "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error exporting report: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void chkDarkMode_CheckedChanged(object? sender, EventArgs e)
        {
            _isDarkMode = chkDarkMode.Checked;
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            if (_isDarkMode)
            {
                // Dark Theme
                this.BackColor = Color.FromArgb(15, 23, 42); // slate-900
                panelContent.BackColor = Color.FromArgb(15, 23, 42);
                panelMenu.BackColor = Color.FromArgb(30, 41, 59); // slate-800
                panelTitle.BackColor = Color.FromArgb(30, 41, 59);
                panelFilter.BackColor = Color.FromArgb(30, 41, 59);
                panelIssueForm.BackColor = Color.FromArgb(30, 41, 59);
                panelIssueList.BackColor = Color.FromArgb(30, 41, 59);

                lblTitle.ForeColor = Color.White;
                lblDescription.ForeColor = Color.FromArgb(148, 163, 184);
                label1.ForeColor = Color.White;
                label2.ForeColor = Color.White;
                label3.ForeColor = Color.White;
                label4.ForeColor = Color.White;
                label5.ForeColor = Color.White;
                label6.ForeColor = Color.White;
                label7.ForeColor = Color.White;
                lbl.ForeColor = Color.White;
                label8.ForeColor = Color.White;
                label9.ForeColor = Color.White;
                label10.ForeColor = Color.White;
                label11.ForeColor = Color.White;
                label12.ForeColor = Color.White;
                label13.ForeColor = Color.White;
                lblIssueList.ForeColor = Color.White;

                dgvIssues.BackgroundColor = Color.FromArgb(30, 41, 59);
                dgvIssues.DefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
                dgvIssues.DefaultCellStyle.ForeColor = Color.White;
                dgvIssues.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 65, 85);
                dgvIssues.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgvIssues.GridColor = Color.FromArgb(51, 65, 85);
            }
            else
            {
                // Light Theme (Matching Mockup Image 2)
                this.BackColor = Color.FromArgb(248, 250, 252);
                panelContent.BackColor = Color.FromArgb(248, 250, 252);
                panelMenu.BackColor = Color.White;
                panelTitle.BackColor = Color.White;
                panelFilter.BackColor = Color.White;
                panelIssueForm.BackColor = Color.White;
                panelIssueList.BackColor = Color.White;

                lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
                lblDescription.ForeColor = Color.FromArgb(100, 116, 139);
                label1.ForeColor = Color.FromArgb(79, 70, 229);
                label2.ForeColor = Color.FromArgb(15, 23, 42);
                label3.ForeColor = Color.FromArgb(71, 85, 105);
                label4.ForeColor = Color.FromArgb(71, 85, 105);
                label5.ForeColor = Color.FromArgb(71, 85, 105);
                label6.ForeColor = Color.FromArgb(71, 85, 105);
                label7.ForeColor = Color.FromArgb(15, 23, 42);
                lbl.ForeColor = Color.FromArgb(71, 85, 105);
                label8.ForeColor = Color.FromArgb(71, 85, 105);
                label9.ForeColor = Color.FromArgb(71, 85, 105);
                label10.ForeColor = Color.FromArgb(71, 85, 105);
                label11.ForeColor = Color.FromArgb(71, 85, 105);
                label12.ForeColor = Color.FromArgb(71, 85, 105);
                label13.ForeColor = Color.FromArgb(71, 85, 105);
                lblIssueList.ForeColor = Color.FromArgb(15, 23, 42);

                dgvIssues.BackgroundColor = Color.White;
                dgvIssues.DefaultCellStyle.BackColor = Color.White;
                dgvIssues.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
                dgvIssues.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
                dgvIssues.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(55, 65, 81);
                dgvIssues.GridColor = Color.FromArgb(243, 244, 246);
            }
        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {

        }
    }
}
