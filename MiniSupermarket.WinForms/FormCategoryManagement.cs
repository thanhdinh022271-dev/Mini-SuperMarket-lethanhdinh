
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {
        // ==================================================
        // 1. KHAI BÁO CÁC ĐIỀU KHIỂN GIAO DIỆN
        // ==================================================

        private DataGridView dgvCategories;

        private TextBox txtId;
        private TextBox txtCategoryName;
        private TextBox txtDescription;
        private TextBox txtKeyword;

        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnOpenCustomers;
        private Button btnLogout;

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        internal bool IsLogoutRequested { get; private set; }
        private readonly bool _openedFromCustomers;

        // ==================================================
        // 2. CONSTRUCTOR
        // ==================================================

        public FormCategoryManagement(bool openedFromCustomers = false)
        {
            _openedFromCustomers = openedFromCustomers;
            InitializeComponent();

            this.Load += FormCategoryManagement_Load;
        }

        // ==================================================
        // 3. TẠO HTTP CLIENT CÓ JWT TOKEN
        // ==================================================

        private HttpClient GetAuthenticatedClient()
        {
            if (!SessionManager.IsLoggedIn)
            {
                throw new Exception(
                    "Bạn chưa đăng nhập hoặc phiên làm việc không hợp lệ!"
                );
            }

            var client = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7256/api/")
            };

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    SessionManager.JwtToken
                );

            return client;
        }

        // ==================================================
        // 4. KHỞI TẠO TOÀN BỘ GIAO DIỆN BẰNG CODE
        // ==================================================

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "QUẢN LÝ DANH MỤC SẢN PHẨM";
            this.Size = new Size(1000, 620);
            this.AutoScroll = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(244, 245, 247);
            this.Font = new Font("Segoe UI", 10);

            // Tiêu đề
            Label lblTitle = new Label
            {
                Text = "QUẢN LÝ DANH MỤC SẢN PHẨM",
                Font = new Font("Segoe UI", 19, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(260, 20),
                AutoSize = true
            };

            // Mã danh mục
            AddLabel("Mã danh mục:", 40, 90);

            txtId = new TextBox
            {
                Name = "txtId",
                Location = new Point(165, 87),
                Size = new Size(270, 30),
                ReadOnly = true
            };

            // Tên danh mục
            AddLabel("Tên danh mục:", 40, 140);

            txtCategoryName = new TextBox
            {
                Name = "txtCategoryName",
                Location = new Point(165, 137),
                Size = new Size(270, 30)
            };

            // Mô tả
            AddLabel("Mô tả:", 500, 90);

            txtDescription = new TextBox
            {
                Name = "txtDescription",
                Location = new Point(580, 87),
                Size = new Size(340, 75),
                Multiline = true
            };

            // Nút thêm
            btnAdd = CreateButton(
                "Thêm mới", "btnAdd", 40, 200, Color.SeaGreen);

            btnAdd.Click += btnAdd_Click;

            // Nút cập nhật
            btnUpdate = CreateButton(
                "Cập nhật", "btnUpdate", 170, 200, Color.DodgerBlue);

            btnUpdate.Click += btnUpdate_Click;

            // Nút xóa
            btnDelete = CreateButton(
                "Xóa", "btnDelete", 300, 200, Color.IndianRed);

            btnDelete.Click += btnDelete_Click;

            // Nút tải dữ liệu
            btnLoad = CreateButton(
                "Tải dữ liệu", "btnLoad", 430, 200, Color.SlateGray);

            btnLoad.Click += btnLoad_Click;

            // Nút chuyển sang Quản lý Khách hàng
            btnOpenCustomers = CreateButton(
                "Quản lý Khách hàng", "btnOpenCustomers", 565, 200, Color.Teal);
            btnOpenCustomers.Size = new Size(185, 36);
            btnOpenCustomers.Click += btnOpenCustomers_Click;

            // Nút đăng xuất
            btnLogout = CreateButton(
                "Đăng xuất", "btnLogout", 820, 200, Color.DimGray);
            btnLogout.Size = new Size(120, 36);
            btnLogout.Click += btnLogout_Click;

            // Khu vực tìm kiếm
            AddLabel("Tìm kiếm:", 40, 270);

            txtKeyword = new TextBox
            {
                Name = "txtKeyword",
                Location = new Point(165, 267),
                Size = new Size(500, 30)
            };

            btnSearch = CreateButton(
                "Tìm kiếm", "btnSearch", 690, 263, Color.DarkOrange);

            btnSearch.Click += btnSearch_Click;

            // Tiêu đề danh sách
            Label lblList = new Label
            {
                Text = "DANH SÁCH DANH MỤC",
                Location = new Point(40, 325),
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };

            // Bảng dữ liệu
            dgvCategories = new DataGridView
            {
                Name = "dgvCategories",
                Location = new Point(40, 360),
                Size = new Size(920, 230),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
                BorderStyle = BorderStyle.FixedSingle
            };

            dgvCategories.CellClick += dgvCategories_CellClick;

            // Thêm điều khiển vào Form
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblList);

            this.Controls.Add(txtId);
            this.Controls.Add(txtCategoryName);
            this.Controls.Add(txtDescription);
            this.Controls.Add(txtKeyword);

            this.Controls.Add(btnAdd);
            this.Controls.Add(btnUpdate);
            this.Controls.Add(btnDelete);
            this.Controls.Add(btnLoad);
            this.Controls.Add(btnSearch);
            this.Controls.Add(btnOpenCustomers);
            this.Controls.Add(btnLogout);

            this.Controls.Add(dgvCategories);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        // ==================================================
        // 5. HÀM TẠO LABEL
        // ==================================================

        private void AddLabel(string text, int x, int y)
        {
            Label lbl = new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            this.Controls.Add(lbl);
        }

        // ==================================================
        // 6. HÀM TẠO BUTTON
        // ==================================================

        private Button CreateButton(
            string text,
            string name,
            int x,
            int y,
            Color color)
        {
            Button btn = new Button
            {
                Name = name,
                Text = text,
                Location = new Point(x, y),
                Size = new Size(115, 36),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btn.FlatAppearance.BorderSize = 0;

            return btn;
        }

        // ==================================================
        // 7. TẢI DỮ LIỆU TỪ WEB API
        // ==================================================

        private async void FormCategoryManagement_Load(
            object sender, EventArgs e)
        {
            // Khi được nhúng vào FormMainShell, ẩn các nút điều hướng/đăng xuất cũ
            if (!this.TopLevel)
            {
                btnOpenCustomers.Visible = false;
                btnLogout.Visible = false;
            }

            if (!string.IsNullOrWhiteSpace(SessionManager.CurrentRole))
            {
                this.Text = $"QUẢN LÝ DANH MỤC SẢN PHẨM - Quyền hiện tại: {SessionManager.CurrentRole}";
            }

            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();

                List<CategoryDto>? categories =
                    await client.GetFromJsonAsync<List<CategoryDto>>(
                        "categories"
                    );

                dgvCategories.DataSource =
                    categories ?? new List<CategoryDto>();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải dữ liệu từ Server!\n" + ex.Message,
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==================================================
        // 8. SỰ KIỆN CHỌN DÒNG TRÊN DATAGRIDVIEW
        // ==================================================

        private void dgvCategories_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvCategories.Rows[e.RowIndex];

            txtId.Text =
                row.Cells["CategoryId"].Value?.ToString() ?? "";

            txtCategoryName.Text =
                row.Cells["CategoryName"].Value?.ToString() ?? "";

            txtDescription.Text =
                row.Cells["Description"].Value?.ToString() ?? "";
        }

        // ==================================================
        // 9. THÊM DANH MỤC - CREATE
        // ==================================================

        private async void btnAdd_Click(
            object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên danh mục!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtCategoryName.Focus();
                return;
            }

            try
            {
                var newCategory = new
                {
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };

                using var client = GetAuthenticatedClient();

                HttpResponseMessage response =
                    await client.PostAsJsonAsync(
                        "categories",
                        newCategory
                    );

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Thêm danh mục thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    await LoadDataAsync();
                    ClearInputs();
                }
                else
                {
                    string error =
                        await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "Thêm danh mục thất bại!\n" + error,
                        "Lỗi API",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==================================================
        // 10. CẬP NHẬT DANH MỤC - UPDATE
        // ==================================================

        private async void btnUpdate_Click(
            object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show(
                    "Vui lòng chọn danh mục cần cập nhật!"
                );

                return;
            }

            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show(
                    "Tên danh mục không được để trống!"
                );

                return;
            }

            try
            {
                var updateCategory = new
                {
                    CategoryId = id,
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };

                using var client = GetAuthenticatedClient();

                HttpResponseMessage response =
                    await client.PutAsJsonAsync(
                        $"categories/{id}",
                        updateCategory
                    );

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Cập nhật danh mục thành công!"
                    );

                    await LoadDataAsync();
                    ClearInputs();
                }
                else
                {
                    string error =
                        await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "Cập nhật thất bại!\n" + error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==================================================
        // 11. XÓA DANH MỤC - DELETE
        // ==================================================

        private async void btnDelete_Click(
            object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show(
                    "Vui lòng chọn danh mục cần xóa!"
                );

                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa danh mục ID = {id}?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using var client = GetAuthenticatedClient();

                HttpResponseMessage response =
                    await client.DeleteAsync($"categories/{id}");

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Xóa danh mục thành công!"
                    );

                    await LoadDataAsync();
                    ClearInputs();
                }
                else
                {
                    string error =
                        await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "Xóa thất bại!\n" + error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==================================================
        // 12. TÌM KIẾM DANH MỤC - SEARCH
        // ==================================================

        private async void btnSearch_Click(
            object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                await LoadDataAsync();
                return;
            }

            try
            {
                string encodedKeyword =
                    Uri.EscapeDataString(keyword);

                using var client = GetAuthenticatedClient();

                List<CategoryDto>? result =
                    await client.GetFromJsonAsync<List<CategoryDto>>(
                        $"categories/search?keyword={encodedKeyword}"
                    );

                dgvCategories.DataSource =
                    result ?? new List<CategoryDto>();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Tìm kiếm thất bại!\n" + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        // ==================================================
        // 13. NÚT TẢI LẠI DỮ LIỆU
        // ==================================================

        private async void btnLoad_Click(
            object sender, EventArgs e)
        {
            await LoadDataAsync();
            ClearInputs();
        }

        private void btnOpenCustomers_Click(
            object? sender, EventArgs e)
        {
            if (_openedFromCustomers)
            {
                this.Close();
                return;
            }

            using var customerForm = new FormCustomerManagement();
            this.Hide();
            customerForm.ShowDialog();

            if (customerForm.IsLogoutRequested)
            {
                IsLogoutRequested = true;
                this.Close();
                return;
            }

            if (!this.IsDisposed)
            {
                this.Show();
            }
        }

        private void btnLogout_Click(
            object? sender, EventArgs e)
        {
            SessionManager.ClearSession();
            IsLogoutRequested = true;
            this.Close();
        }

        // ==================================================
        // 14. XÓA TRẮNG CÁC Ô NHẬP LIỆU
        // ==================================================

        private void ClearInputs()
        {
            txtId.Clear();
            txtCategoryName.Clear();
            txtDescription.Clear();
            txtKeyword.Clear();
        }
    }

    // ======================================================
    // 15. DTO NHẬN DỮ LIỆU JSON TỪ WEB API
    // ======================================================

    public class CategoryDto
    {
        [DisplayName("Mã danh mục")]
        public int CategoryId { get; set; }

        [DisplayName("Tên danh mục")]
        public string CategoryName { get; set; } = string.Empty;

        [DisplayName("Mô tả")]
        public string? Description { get; set; }
    }
}
