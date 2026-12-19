using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormMainShell : Form
    {
        // Biến lưu trữ Form con đang được kích hoạt hiển thị
        private Form? _activeForm = null;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal bool IsLogoutRequested { get; private set; }

        public FormMainShell()
        {
            InitializeComponent();
        }

        private void FormMainShell_Load(object? sender, EventArgs e)
        {
            // 1. Hiển thị thông tin phiên người dùng đăng nhập
            string displayName = string.IsNullOrWhiteSpace(SessionManager.CurrentFullName)
                ? SessionManager.CurrentUsername
                : $"{SessionManager.CurrentFullName} ({SessionManager.CurrentUsername})";

            lblUserInfo.Text = $"Nhân viên: {displayName} | Vai trò: [{SessionManager.CurrentRole}]";

            // 2. Kích hoạt phân quyền giao diện theo vai trò (Role-Based Access)
            if (!ApplyRolePermissions(SessionManager.CurrentRole))
            {
                return;
            }

            // 3. Mở màn hình mặc định tương ứng với vai trò
            OpenDefaultScreenByRole(SessionManager.CurrentRole);
        }

        /// <summary>
        /// Hàm nhúng động một Form con vào vùng panelMainContent
        /// </summary>
        private void OpenChildForm(Form childForm, string screenTitle, Button senderButton)
        {
            // Đóng form con cũ nếu đang mở để giải phóng bộ nhớ
            if (_activeForm != null)
            {
                _activeForm.Close();
                _activeForm.Dispose();
            }

            HighlightActiveButton(senderButton);
            _activeForm = childForm;

            childForm.TopLevel = false;                       // Bỏ thuộc tính cửa sổ độc lập cấp cao nhất
            childForm.FormBorderStyle = FormBorderStyle.None; // Bỏ viền và thanh điều khiển Windows
            childForm.Dock = DockStyle.Fill;                  // Tràn toàn bộ vùng panelMainContent

            panelMainContent.Controls.Clear();                // Dọn dẹp màn hình cũ
            panelMainContent.Controls.Add(childForm);         // Thêm form mới vào vùng chứa
            panelMainContent.Tag = childForm;

            lblTitle.Text = screenTitle;                      // Đồng bộ tên màn hình trên Header
            childForm.BringToFront();
            childForm.Show();
        }

        /// <summary>
        /// Làm nổi bật nút menu bên Sidebar đang được chọn
        /// </summary>
        private void HighlightActiveButton(Button activeButton)
        {
            foreach (Control ctrl in panelSidebar.Controls)
            {
                if (ctrl is Button btn && btn != btnLogout)
                {
                    btn.BackColor = Color.FromArgb(24, 30, 48); // Màu gốc
                    btn.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
                }
            }

            activeButton.BackColor = Color.FromArgb(41, 100, 180); // Màu xanh active
            activeButton.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        }

        /// <summary>
        /// Phân định quyền truy cập hiển thị theo vai trò người dùng
        /// </summary>
        private bool ApplyRolePermissions(string role)
        {
            switch (role.Trim().ToUpperInvariant())
            {
                case "ADMIN":
                    // Quản trị viên: Có toàn quyền sử dụng tất cả 6 nút chức năng
                    btnPOS.Visible = true;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    btnCustomer.Visible = true;
                    btnReports.Visible = true;
                    btnUserManage.Visible = true;
                    return true;

                case "CASHIER":
                    // Thu ngân: Chỉ truy cập màn hình Bán hàng (POS) và Khách hàng
                    btnPOS.Visible = true;
                    btnCustomer.Visible = true;
                    btnCategory.Visible = false;
                    btnProduct.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    return true;

                case "WAREHOUSE":
                    // Thủ kho: Chỉ quản lý Danh mục nhóm hàng và Sản phẩm tồn kho
                    btnPOS.Visible = false;
                    btnCustomer.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    return true;

                default:
                    MessageBox.Show(
                        "Tài khoản chưa được cấp quyền hạn hợp lệ!",
                        "Cảnh báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    SessionManager.ClearSession();
                    IsLogoutRequested = true;
                    Close();
                    return false;
            }
        }

        /// <summary>
        /// Điều hướng ngay vào màn hình đúng chuyên môn của từng vai trò
        /// </summary>
        private void OpenDefaultScreenByRole(string role)
        {
            switch (role.Trim().ToUpperInvariant())
            {
                case "ADMIN":
                    OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
                    break;

                case "WAREHOUSE":
                    OpenChildForm(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
                    break;

                case "CASHIER":
                    OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
                    break;
            }
        }

        private bool HasRole(params string[] allowedRoles)
        {
            foreach (var role in allowedRoles)
            {
                if (string.Equals(SessionManager.CurrentRole, role, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        // 1. Bán hàng POS (Admin & Cashier)
        private void btnPOS_Click(object? sender, EventArgs e)
        {
            if (!HasRole("Admin", "Cashier"))
            {
                MessageBox.Show("Bạn không có quyền truy cập màn hình Bán hàng (POS)!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
        }

        // 2. Quản lý Danh mục (Admin & Warehouse)
        private void btnCategory_Click(object? sender, EventArgs e)
        {
            if (!HasRole("Admin", "Warehouse"))
            {
                MessageBox.Show("Bạn không có quyền quản lý danh mục nhóm hàng!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
        }

        // 3. Quản lý Sản phẩm (Admin & Warehouse)
        private void btnProduct_Click(object? sender, EventArgs e)
        {
            if (!HasRole("Admin", "Warehouse"))
            {
                MessageBox.Show("Bạn không có quyền quản lý sản phẩm & tồn kho!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            OpenChildForm(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
        }

        // 4. Quản lý Khách hàng (Admin & Cashier)
        private void btnCustomer_Click(object? sender, EventArgs e)
        {
            if (!HasRole("Admin", "Cashier"))
            {
                MessageBox.Show("Bạn không có quyền quản lý khách hàng thành viên!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            OpenChildForm(new FormCustomerManagement(), "QUẢN LÝ KHÁCH HÀNG & TÍCH ĐIỂM", btnCustomer);
        }

        // 5. Báo cáo Doanh thu (Chỉ Admin - Phân quyền hai lớp cấp Action)
        private void btnReports_Click(object? sender, EventArgs e)
        {
            if (!HasRole("Admin"))
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của Tạp hóa Phố Thị!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            OpenChildForm(new FormQuickReport(), "BÁO CÁO DOANH THU & HIỆU SUẤT – TẠP HÓA PHỐ THỊ", btnReports);
        }

        // 6. Quản trị Tài khoản Người dùng (Chỉ Admin - Phân quyền hai lớp cấp Action)
        private void btnUserManage_Click(object? sender, EventArgs e)
        {
            if (!HasRole("Admin"))
            {
                MessageBox.Show("Bạn không có quyền quản trị tài khoản hệ thống!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            OpenChildForm(new FormUserManagement(), "QUẢN TRỊ TÀI KHOẢN VÀ PHÂN QUYỀN HỆ THỐNG", btnUserManage);
        }

        // Sự kiện Đăng xuất phiên làm việc
        private void btnLogout_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất phiên làm việc?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                if (_activeForm != null)
                {
                    _activeForm.Close();
                    _activeForm.Dispose();
                    _activeForm = null;
                }

                SessionManager.ClearSession();
                IsLogoutRequested = true;
                Close();
            }
        }
    }
}
