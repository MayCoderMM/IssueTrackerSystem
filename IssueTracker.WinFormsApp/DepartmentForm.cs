using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using IssueTracker.Database.AppDbContextModels;
using IssueTracker.WinFormsApp.Services;

namespace IssueTracker.WinFormsApp
{
    public partial class DepartmentForm : Form
    {
        private readonly IssueApiService _apiService;
        private List<Department> _departments = new List<Department>();
        private int? _selectedDepartmentId = null;
        private bool _isDarkMode = false;

        public DepartmentForm(IssueApiService apiService, bool isDarkMode = false)
        {
            InitializeComponent();
            _apiService = apiService;
            _isDarkMode = isDarkMode;

            SetupEvents();
            ConfigureGrid();
        }

        private void SetupEvents()
        {
            this.Load += DepartmentForm_Load;
            btnSave.Click += btnSave_Click;
            btnClear.Click += btnClear_Click;
            btnDelete.Click += btnDelete_Click;
            dgvDepartments.SelectionChanged += dgvDepartments_SelectionChanged;
        }

        private void ConfigureGrid()
        {
            dgvDepartments.AutoGenerateColumns = false;
            dgvDepartments.RowTemplate.Height = 36;
            dgvDepartments.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvDepartments.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvDepartments.ColumnHeadersHeight = 38;
            dgvDepartments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDepartments.MultiSelect = false;

            colDepartmentId.DataPropertyName = "DepartmentId";
            colDepartmentName.DataPropertyName = "DepartmentName";
        }

        private async void DepartmentForm_Load(object? sender, EventArgs e)
        {
            ApplyTheme();
            await LoadDepartmentsAsync();
        }

        private async Task LoadDepartmentsAsync()
        {
            try
            {
                _departments = await _apiService.GetDepartmentListAsync();
                dgvDepartments.DataSource = null;
                dgvDepartments.DataSource = _departments;
                lblGridTitle.Text = $"Department List (Total: {_departments.Count})";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading departments: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDepartments_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvDepartments.SelectedRows.Count > 0)
            {
                var row = dgvDepartments.SelectedRows[0];
                if (row.DataBoundItem is Department dept)
                {
                    _selectedDepartmentId = dept.DepartmentId;
                    txtDepartmentId.Text = dept.DepartmentId.ToString();
                    txtDepartmentName.Text = dept.DepartmentName;
                    btnSave.Text = "Update Department";
                }
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            _selectedDepartmentId = null;
            txtDepartmentId.Text = "";
            txtDepartmentName.Text = "";
            btnSave.Text = "Save Department";
            dgvDepartments.ClearSelection();
        }

        private async void btnSave_Click(object? sender, EventArgs e)
        {
            string name = txtDepartmentName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter a Department Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDepartmentName.Focus();
                return;
            }

            if (_selectedDepartmentId.HasValue && _selectedDepartmentId.Value > 0)
            {
                // Update
                var result = await _apiService.UpdateDepartmentAsync(_selectedDepartmentId.Value, name);
                if (result.IsSuccess)
                {
                    MessageBox.Show(result.Message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    await LoadDepartmentsAsync();
                }
                else
                {
                    MessageBox.Show(result.Message, "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // Create
                var result = await _apiService.CreateDepartmentAsync(name);
                if (result.IsSuccess)
                {
                    MessageBox.Show(result.Message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    await LoadDepartmentsAsync();
                }
                else
                {
                    MessageBox.Show(result.Message, "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!_selectedDepartmentId.HasValue)
            {
                MessageBox.Show("Please select a department from the list to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Are you sure you want to delete Department #{_selectedDepartmentId.Value} ({txtDepartmentName.Text})?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            var result = await _apiService.DeleteDepartmentAsync(_selectedDepartmentId.Value);
            if (result.IsSuccess)
            {
                MessageBox.Show(result.Message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                await LoadDepartmentsAsync();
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
                panelForm.BackColor = Color.FromArgb(30, 41, 59);
                panelGrid.BackColor = Color.FromArgb(30, 41, 59);

                lblDeptId.ForeColor = Color.White;
                lblDeptName.ForeColor = Color.White;
                lblGridTitle.ForeColor = Color.White;

                txtDepartmentId.BackColor = Color.FromArgb(51, 65, 85);
                txtDepartmentId.ForeColor = Color.White;
                txtDepartmentName.BackColor = Color.FromArgb(51, 65, 85);
                txtDepartmentName.ForeColor = Color.White;

                dgvDepartments.BackgroundColor = Color.FromArgb(30, 41, 59);
                dgvDepartments.DefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
                dgvDepartments.DefaultCellStyle.ForeColor = Color.White;
                dgvDepartments.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 65, 85);
                dgvDepartments.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgvDepartments.GridColor = Color.FromArgb(51, 65, 85);
            }
            else
            {
                this.BackColor = Color.FromArgb(248, 250, 252);
                panelForm.BackColor = Color.White;
                panelGrid.BackColor = Color.White;

                lblDeptId.ForeColor = Color.FromArgb(51, 65, 85);
                lblDeptName.ForeColor = Color.FromArgb(51, 65, 85);
                lblGridTitle.ForeColor = Color.FromArgb(30, 41, 59);

                txtDepartmentId.BackColor = Color.FromArgb(248, 250, 252);
                txtDepartmentId.ForeColor = Color.Black;
                txtDepartmentName.BackColor = Color.White;
                txtDepartmentName.ForeColor = Color.Black;

                dgvDepartments.BackgroundColor = Color.White;
                dgvDepartments.DefaultCellStyle.BackColor = Color.White;
                dgvDepartments.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
                dgvDepartments.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
                dgvDepartments.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(55, 65, 81);
                dgvDepartments.GridColor = Color.FromArgb(243, 244, 246);
            }
        }
    }
}
