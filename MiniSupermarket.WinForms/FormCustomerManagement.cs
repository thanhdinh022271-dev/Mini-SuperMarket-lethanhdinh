
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Net.Http;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public class FormCustomerManagement : Form
    {
        // ==========================================
        // 1. KẾT NỐI WEB API
        // ==========================================

        // Tạo HttpClient kèm JWT Token của người dùng đang đăng nhập.
        private HttpClient GetAuthenticatedClient()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7256/api/")
            };

            if (!string.IsNullOrWhiteSpace(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }

            return client;
        }

        // ==========================================
        // 2. KHAI BÁO CÁC ĐIỀU KHIỂN
        // ==========================================

        private DataGridView dgvCustomers;

        private TextBox txtCustomerId;
        private TextBox txtCustomerName;
        private TextBox txtPhoneNumber;
        private TextBox txtAddress;
        private TextBox txtRewardPoints;
        private TextBox txtKeyword;

        private ComboBox cboMembershipRank;

        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnOpenCategories;
        private Button btnLogout;

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        internal bool IsLogoutRequested { get; private set; }

        // ==========================================
        // 3. KHỞI TẠO FORM
        // ==========================================

        public FormCustomerManagement()
        {
            InitializeComponent();

            this.Load += FormCustomerManagement_Load;
        }

        // ==========================================
        // 4. THIẾT KẾ GIAO DIỆN BẰNG CODE
        // ==========================================

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "QUẢN LÝ KHÁCH HÀNG";
            this.Size = new Size(1040, 620);
            this.AutoScroll = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(244, 245, 247);
            this.Font = new Font("Segoe UI", 10);

            // Tiêu đề
            Label lblTitle = new Label
            {
                Text = "QUẢN LÝ KHÁCH HÀNG THÂN THIẾT",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(260, 20),
                AutoSize = true
            };

            // Mã khách hàng
            AddLabel("Mã khách hàng:", 35, 90);

            txtCustomerId = new TextBox
            {
                Name = "txtCustomerId",
                Location = new Point(175, 87),
                Size = new Size(280, 30),
                ReadOnly = true
            };

            // Tên khách hàng
            AddLabel("Tên khách hàng:", 35, 140);

            txtCustomerName = new TextBox
            {
                Name = "txtCustomerName",
                Location = new Point(175, 137),
                Size = new Size(280, 30)
            };

            // Số điện thoại
            AddLabel("Số điện thoại:", 35, 190);

            txtPhoneNumber = new TextBox
            {
                Name = "txtPhoneNumber",
                Location = new Point(175, 187),
                Size = new Size(280, 30)
            };

            // Địa chỉ
            AddLabel("Địa chỉ:", 530, 90);

            txtAddress = new TextBox
            {
                Name = "txtAddress",
                Location = new Point(690, 87),
                Size = new Size(310, 60),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };

            // Điểm tích lũy
            AddLabel("Điểm tích lũy:", 530, 165);

            txtRewardPoints = new TextBox
            {
                Name = "txtRewardPoints",
                Location = new Point(690, 162),
                Size = new Size(180, 30),
                Text = "0"
            };

            // Hạng thành viên
            AddLabel("Hạng thành viên:", 530, 215);

            cboMembershipRank = new ComboBox
            {
                Name = "cboMembershipRank",
                Location = new Point(690, 212),
                Size = new Size(220, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cboMembershipRank.Items.AddRange(new object[]
            {
                "Chuẩn",
                "Bạc",
                "Vàng",
                "Bạch Kim"
            });

            cboMembershipRank.SelectedIndex = 0;

            // ======================================
            // CÁC NÚT CHỨC NĂNG
            // ======================================

            btnAdd = CreateButton(
                "Thêm mới", "btnAdd",
                35, 275, Color.SeaGreen);

            btnAdd.Click += btnAdd_Click;

            btnUpdate = CreateButton(
                "Cập nhật", "btnUpdate",
                165, 275, Color.DodgerBlue);

            btnUpdate.Click += btnUpdate_Click;

            btnDelete = CreateButton(
                "Xóa", "btnDelete",
                295, 275, Color.IndianRed);
            btnDelete.Size = new Size(140, 38);

            btnDelete.Click += btnDelete_Click;

            btnLoad = CreateButton(
                "Tải dữ liệu", "btnLoad",
                450, 275, Color.SlateGray);

            btnLoad.Click += btnLoad_Click;

            btnOpenCategories = CreateButton(
                "Quản lý Danh mục", "btnOpenCategories",
                580, 275, Color.Teal);
            btnOpenCategories.Size = new Size(180, 38);
            btnOpenCategories.Click += btnOpenCategories_Click;

            btnLogout = CreateButton(
                "Đăng xuất", "btnLogout",
                915, 275, Color.DimGray);
            btnLogout.Size = new Size(120, 38);
            btnLogout.Click += btnLogout_Click;

            // ======================================
            // KHU VỰC TÌM KIẾM
            // ======================================

            AddLabel("Tìm khách hàng:", 35, 340);

            txtKeyword = new TextBox
            {
                Name = "txtKeyword",
                Location = new Point(175, 337),
                Size = new Size(500, 30)
            };

            btnSearch = CreateButton(
                "Tìm kiếm", "btnSearch",
                700, 333, Color.DarkOrange);

            btnSearch.Click += btnSearch_Click;

            // ======================================
            // BẢNG HIỂN THỊ KHÁCH HÀNG
            // ======================================

            Label lblList = new Label
            {
                Text = "DANH SÁCH KHÁCH HÀNG",
                Location = new Point(35, 395),
                AutoSize = true,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };

            dgvCustomers = new DataGridView
            {
                Name = "dgvCustomers",
                Location = new Point(35, 435),
                Size = new Size(965, 175),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,

                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,

                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,

                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,

                MultiSelect = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            dgvCustomers.CellClick += dgvCustomers_CellClick;

            // ======================================
            // ĐƯA ĐIỀU KHIỂN VÀO FORM
            // ======================================

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblList);

            this.Controls.Add(txtCustomerId);
            this.Controls.Add(txtCustomerName);
            this.Controls.Add(txtPhoneNumber);
            this.Controls.Add(txtAddress);
            this.Controls.Add(txtRewardPoints);
            this.Controls.Add(txtKeyword);

            this.Controls.Add(cboMembershipRank);

            this.Controls.Add(btnAdd);
            this.Controls.Add(btnUpdate);
            this.Controls.Add(btnDelete);
            this.Controls.Add(btnLoad);
            this.Controls.Add(btnSearch);
            this.Controls.Add(btnOpenCategories);
            this.Controls.Add(btnLogout);

            this.Controls.Add(dgvCustomers);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        // ==========================================
        // 5. HÀM TẠO LABEL
        // ==========================================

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

        // ==========================================
        // 6. HÀM TẠO BUTTON
        // ==========================================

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
                Size = new Size(115, 38),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btn.FlatAppearance.BorderSize = 0;

            return btn;
        }

        // ==========================================
        // 7. TỰ ĐỘNG TẢI KHÁCH HÀNG KHI MỞ FORM
        // ==========================================

        private async void FormCustomerManagement_Load(
            object sender, EventArgs e)
        {
            // Khi được nhúng vào FormMainShell, ẩn các nút chuyển form/đăng xuất cũ
            if (!this.TopLevel)
            {
                btnOpenCategories.Visible = false;
                btnLogout.Visible = false;
            }

            // Chỉ Admin mới được phép thao tác nút Xóa khách hàng.
            if (!string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa (Chỉ Admin)";
            }

            // Hiển thị vai trò đang đăng nhập trên tiêu đề Form.
            this.Text = $"Quản lý Khách hàng - Quyền hiện tại: {SessionManager.CurrentRole}";

            await LoadCustomersAsync();
        }

        // ==========================================
        // 8. GET - LẤY DANH SÁCH KHÁCH HÀNG
        // ==========================================

        private async Task LoadCustomersAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();

                var customers =
                    await client.GetFromJsonAsync<List<CustomerDto>>(
                        "customers");

                dgvCustomers.DataSource =
                    customers ?? new List<CustomerDto>();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối Server:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // 9. CHỌN DÒNG TRÊN DATAGRIDVIEW
        // ==========================================

        private void dgvCustomers_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dgvCustomers.Rows[e.RowIndex];

            txtCustomerId.Text =
                row.Cells["CustomerId"].Value?.ToString() ?? "";

            txtCustomerName.Text =
                row.Cells["CustomerName"].Value?.ToString() ?? "";

            txtPhoneNumber.Text =
                row.Cells["PhoneNumber"].Value?.ToString() ?? "";

            txtAddress.Text =
                row.Cells["Address"].Value?.ToString() ?? "";

            txtRewardPoints.Text =
                row.Cells["RewardPoints"].Value?.ToString() ?? "0";

            string rank =
                row.Cells["MembershipRank"].Value?.ToString() ?? "Chuẩn";

            cboMembershipRank.SelectedItem = rank;

            if (cboMembershipRank.SelectedIndex < 0)
                cboMembershipRank.SelectedIndex = 0;
        }

        // ==========================================
        // 10. POST - THÊM KHÁCH HÀNG
        // ==========================================

        private async void btnAdd_Click(
            object sender, EventArgs e)
        {
            if (!ValidateInputs(out int points))
                return;

            try
            {
                var newCustomer = new
                {
                    CustomerName = txtCustomerName.Text.Trim(),
                    PhoneNumber = txtPhoneNumber.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    RewardPoints = points,
                    MembershipRank = cboMembershipRank.Text
                };

                using var client = GetAuthenticatedClient();

                HttpResponseMessage response =
                    await client.PostAsJsonAsync(
                        "customers", newCustomer);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Thêm khách hàng thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string error =
                        await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "Thêm khách hàng thất bại!\n" + error,
                        "Lỗi API",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // ==========================================
        // 11. PUT - CẬP NHẬT KHÁCH HÀNG
        // ==========================================

        private async void btnUpdate_Click(
            object sender, EventArgs e)
        {
            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show(
                    "Vui lòng chọn khách hàng cần cập nhật!");

                return;
            }

            if (!ValidateInputs(out int points))
                return;

            try
            {
                var updateCustomer = new
                {
                    CustomerId = id,
                    CustomerName = txtCustomerName.Text.Trim(),
                    PhoneNumber = txtPhoneNumber.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    RewardPoints = points,
                    MembershipRank = cboMembershipRank.Text
                };

                using var client = GetAuthenticatedClient();

                HttpResponseMessage response =
                    await client.PutAsJsonAsync(
                        $"customers/{id}", updateCustomer);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Cập nhật khách hàng thành công!");

                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string error =
                        await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "Cập nhật thất bại!\n" + error,
                        "Lỗi API",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // ==========================================
        // 12. DELETE - XÓA KHÁCH HÀNG
        // ==========================================

        private async void btnDelete_Click(
            object sender, EventArgs e)
        {
            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show(
                    "Vui lòng chọn khách hàng cần xóa!");

                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa khách hàng ID = {id}?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using var client = GetAuthenticatedClient();

                HttpResponseMessage response =
                    await client.DeleteAsync(
                        $"customers/{id}");

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Xóa khách hàng thành công!");

                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string error =
                        await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "Xóa thất bại!\n" + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // ==========================================
        // 13. SEARCH - TÌM KIẾM KHÁCH HÀNG
        // ==========================================

        private async void btnSearch_Click(
            object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                await LoadCustomersAsync();
                return;
            }

            try
            {
                string encodedKeyword =
                    Uri.EscapeDataString(keyword);

                using var client = GetAuthenticatedClient();

                var result =
                    await client.GetFromJsonAsync<List<CustomerDto>>(
                        $"customers/search?keyword={encodedKeyword}");

                dgvCustomers.DataSource =
                    result ?? new List<CustomerDto>();

                if (result == null || result.Count == 0)
                {
                    MessageBox.Show(
                        "Không tìm thấy khách hàng phù hợp!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Tìm kiếm thất bại!\n" + ex.Message);
            }
        }

        // ==========================================
        // 14. LOAD - TẢI LẠI DANH SÁCH
        // ==========================================

        private async void btnLoad_Click(
            object sender, EventArgs e)
        {
            await LoadCustomersAsync();
            ClearInputs();
        }

        private void btnOpenCategories_Click(
            object? sender, EventArgs e)
        {
            using var categoryForm = new FormCategoryManagement(openedFromCustomers: true);
            this.Hide();
            categoryForm.ShowDialog();

            if (categoryForm.IsLogoutRequested)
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

        // ==========================================
        // 15. KIỂM TRA DỮ LIỆU NHẬP
        // ==========================================

        private bool ValidateInputs(out int points)
        {
            points = 0;

            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng!");
                txtCustomerName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!");
                txtPhoneNumber.Focus();
                return false;
            }

            if (!int.TryParse(txtRewardPoints.Text, out points)
                || points < 0)
            {
                MessageBox.Show(
                    "Điểm tích lũy phải là số nguyên không âm!");

                txtRewardPoints.Focus();
                return false;
            }

            if (cboMembershipRank.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn hạng thành viên!");
                return false;
            }

            return true;
        }

        // ==========================================
        // 16. XÓA TRẮNG CÁC Ô NHẬP
        // ==========================================

        private void ClearInputs()
        {
            txtCustomerId.Clear();
            txtCustomerName.Clear();
            txtPhoneNumber.Clear();
            txtAddress.Clear();
            txtRewardPoints.Text = "0";
            txtKeyword.Clear();

            cboMembershipRank.SelectedIndex = 0;
        }
    }

    // ==============================================
    // 17. DTO NHẬN DỮ LIỆU TỪ WEB API
    // ==============================================

    public class CustomerDto
    {
        [DisplayName("Mã khách hàng")]
        public int CustomerId { get; set; }

        [DisplayName("Tên khách hàng")]
        public string CustomerName { get; set; }
            = string.Empty;

        [DisplayName("Số điện thoại")]
        public string PhoneNumber { get; set; }
            = string.Empty;

        [DisplayName("Địa chỉ")]
        public string? Address { get; set; }

        [DisplayName("Điểm tích lũy")]
        public int RewardPoints { get; set; }

        [DisplayName("Hạng thành viên")]
        public string MembershipRank { get; set; }
            = "Chuẩn";
    }
}
