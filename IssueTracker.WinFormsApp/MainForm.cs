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

            btnSearch.Click += btnSearch_Click;
            btnClear.Click += btnClear_Click;
            txtSearch.KeyDown += TxtSearch_KeyDown;

            btnRefresh.Click += async (s, e) => await LoadIssuesAsync();
            dgvIssues.CellDoubleClick += async (s, e) => await OpenEditIssueFormAsync();
            dgvIssues.CellPainting += dgvIssues_CellPainting;

            btnReports.Click += btnReports_Click;
            btnDepartment.Click += btnDepartment_Click;
            btnExit.Click += (s, e) => Application.Exit();
            btnIssueLists.Click += async (s, e) => await LoadIssuesAsync();
            btnCreateIssue.Click += async (s, e) => await OpenCreateIssueFormAsync();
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
                var staffs = await _apiService.GetStaffsAsync();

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

                // Filter Department Combo
                var filterDepartments = new List<LookupItem> { new LookupItem { Id = 0, Name = "All" } };
                filterDepartments.AddRange(departments);
                cmbDepartment.DataSource = filterDepartments;
                cmbDepartment.DisplayMember = "Name";
                cmbDepartment.ValueMember = "Id";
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

        private async Task OpenCreateIssueFormAsync()
        {
            using var form = new IssueForm(_apiService, _isDarkMode);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                await LoadIssuesAsync();
            }
        }

        private async Task OpenEditIssueFormAsync()
        {
            if (dgvIssues.SelectedRows.Count > 0 && dgvIssues.SelectedRows[0].DataBoundItem is IssueViewModel issue)
            {
                using var form = new IssueForm(_apiService, issue, _isDarkMode);
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    await LoadIssuesAsync();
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
                            bgColor = Color.FromArgb(220, 252, 231);
                            textColor = Color.FromArgb(21, 128, 61);
                            break;
                        case "processing":
                            bgColor = Color.FromArgb(219, 234, 254); 
                            textColor = Color.FromArgb(29, 78, 216);
                            break;
                        case "pending":
                            bgColor = Color.FromArgb(255, 237, 213); 
                            textColor = Color.FromArgb(194, 65, 12);
                            break;
                        case "closed":
                        default:
                            bgColor = Color.FromArgb(243, 244, 246); 
                            textColor = Color.FromArgb(75, 85, 99);
                            break;
                    }
                }
                else // colPriority
                {
                    switch (val.ToLower())
                    {
                        case "high":
                            bgColor = Color.FromArgb(254, 226, 226); 
                            textColor = Color.FromArgb(185, 28, 28);
                            break;
                        case "medium":
                            bgColor = Color.FromArgb(254, 249, 195); 
                            textColor = Color.FromArgb(161, 98, 7);
                            break;
                        case "low":
                        default:
                            bgColor = Color.FromArgb(220, 252, 231); 
                            textColor = Color.FromArgb(21, 128, 61);
                            break;
                    }
                }

              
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

            
            path.AddArc(arc, 180, 90);

           
            arc.X = rect.Right - diameter;
            path.AddArc(arc, 270, 90);

          
            arc.Y = rect.Bottom - diameter;
            path.AddArc(arc, 0, 90);

        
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

        private async void btnDepartment_Click(object? sender, EventArgs e)
        {
            using var deptForm = new DepartmentForm(_apiService, _isDarkMode);
            deptForm.ShowDialog(this);
            await LoadLookupDataAsync();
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
                panelIssueList.BackColor = Color.FromArgb(30, 41, 59);

                lblTitle.ForeColor = Color.White;
                lblDescription.ForeColor = Color.FromArgb(148, 163, 184);
                label1.ForeColor = Color.White;
                label2.ForeColor = Color.White;
                label3.ForeColor = Color.White;
                label4.ForeColor = Color.White;
                label5.ForeColor = Color.White;
                label6.ForeColor = Color.White;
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
                // Light Theme
                this.BackColor = Color.FromArgb(248, 250, 252);
                panelContent.BackColor = Color.FromArgb(248, 250, 252);
                panelMenu.BackColor = Color.White;
                panelTitle.BackColor = Color.White;
                panelFilter.BackColor = Color.White;
                panelIssueList.BackColor = Color.White;

                lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
                lblDescription.ForeColor = Color.FromArgb(100, 116, 139);
                label1.ForeColor = Color.FromArgb(79, 70, 229);
                label2.ForeColor = Color.FromArgb(15, 23, 42);
                label3.ForeColor = Color.FromArgb(71, 85, 105);
                label4.ForeColor = Color.FromArgb(71, 85, 105);
                label5.ForeColor = Color.FromArgb(71, 85, 105);
                label6.ForeColor = Color.FromArgb(71, 85, 105);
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
