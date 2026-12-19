#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    partial class FormMainShell
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel panelSidebar = null!;
        private Panel panelLogo = null!;
        private Label lblLogo = null!;
        private Label lblSubLogo = null!;
        private Button btnPOS = null!;
        private Button btnCategory = null!;
        private Button btnProduct = null!;
        private Button btnCustomer = null!;
        private Button btnReports = null!;
        private Button btnUserManage = null!;
        private Panel panelUserFooter = null!;
        private Button btnLogout = null!;

        private Panel panelTopHeader = null!;
        private Panel panelHeaderBorder = null!;
        private Label lblTitle = null!;
        private Label lblUserInfo = null!;

        private Panel panelMainContent = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelSidebar = new Panel();
            panelLogo = new Panel();
            lblLogo = new Label();
            lblSubLogo = new Label();
            btnPOS = new Button();
            btnCategory = new Button();
            btnProduct = new Button();
            btnCustomer = new Button();
            btnReports = new Button();
            btnUserManage = new Button();
            panelUserFooter = new Panel();
            btnLogout = new Button();

            panelTopHeader = new Panel();
            panelHeaderBorder = new Panel();
            lblTitle = new Label();
            lblUserInfo = new Label();

            panelMainContent = new Panel();

            panelSidebar.SuspendLayout();
            panelLogo.SuspendLayout();
            panelUserFooter.SuspendLayout();
            panelTopHeader.SuspendLayout();
            SuspendLayout();

            // ==================== panelLogo ====================
            lblLogo.AutoSize = false;
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Height = 46;
            lblLogo.Padding = new Padding(12, 12, 6, 0);
            lblLogo.Text = "🛒 TẠP HÓA PHỐ THỊ";
            lblLogo.TextAlign = ContentAlignment.MiddleLeft;
            lblLogo.UseMnemonic = false;

            lblSubLogo.AutoSize = false;
            lblSubLogo.Dock = DockStyle.Fill;
            lblSubLogo.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblSubLogo.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubLogo.Padding = new Padding(18, 0, 8, 10);
            lblSubLogo.Text = "Cửa hàng Tiện lợi Thông minh";
            lblSubLogo.TextAlign = ContentAlignment.TopLeft;

            panelLogo.BackColor = Color.FromArgb(18, 23, 38);
            panelLogo.Controls.Add(lblSubLogo);
            panelLogo.Controls.Add(lblLogo);
            panelLogo.Dock = DockStyle.Top;
            panelLogo.Height = 82;
            panelLogo.Name = "panelLogo";

            // ==================== Sidebar Buttons ====================
            ConfigureSidebarButton(btnPOS, "btnPOS", "🛒  Bán hàng (POS)");
            btnPOS.Click += btnPOS_Click;

            ConfigureSidebarButton(btnCategory, "btnCategory", "📁  Quản lý Danh mục");
            btnCategory.Click += btnCategory_Click;

            ConfigureSidebarButton(btnProduct, "btnProduct", "📦  Quản lý Sản phẩm");
            btnProduct.Click += btnProduct_Click;

            ConfigureSidebarButton(btnCustomer, "btnCustomer", "👥  Quản lý Khách hàng");
            btnCustomer.Click += btnCustomer_Click;

            ConfigureSidebarButton(btnReports, "btnReports", "📊  Báo cáo Doanh thu");
            btnReports.Click += btnReports_Click;

            ConfigureSidebarButton(btnUserManage, "btnUserManage", "🛡  Quản trị Tài khoản");
            btnUserManage.Click += btnUserManage_Click;

            // ==================== panelUserFooter & btnLogout ====================
            btnLogout.BackColor = Color.FromArgb(18, 23, 38);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Dock = DockStyle.Fill;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(153, 27, 27);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnLogout.ForeColor = Color.FromArgb(252, 165, 165);
            btnLogout.Name = "btnLogout";
            btnLogout.Padding = new Padding(18, 0, 0, 0);
            btnLogout.Text = "🚪  Đăng xuất";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.Click += btnLogout_Click;

            panelUserFooter.BackColor = Color.FromArgb(18, 23, 38);
            panelUserFooter.Controls.Add(btnLogout);
            panelUserFooter.Dock = DockStyle.Bottom;
            panelUserFooter.Height = 60;
            panelUserFooter.Name = "panelUserFooter";

            // ==================== panelSidebar ====================
            // Thứ tự thêm vào Controls để Dock=Top xếp đúng từ trên xuống:
            // panelLogo -> btnPOS -> btnCategory -> btnProduct -> btnCustomer -> btnReports -> btnUserManage
            panelSidebar.BackColor = Color.FromArgb(24, 30, 48);
            panelSidebar.Controls.Add(btnUserManage);
            panelSidebar.Controls.Add(btnReports);
            panelSidebar.Controls.Add(btnCustomer);
            panelSidebar.Controls.Add(btnProduct);
            panelSidebar.Controls.Add(btnCategory);
            panelSidebar.Controls.Add(btnPOS);
            panelSidebar.Controls.Add(panelLogo);
            panelSidebar.Controls.Add(panelUserFooter);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Width = 250;

            // ==================== panelTopHeader ====================
            panelHeaderBorder.BackColor = Color.FromArgb(226, 232, 240);
            panelHeaderBorder.Dock = DockStyle.Bottom;
            panelHeaderBorder.Height = 1;

            lblTitle.AutoSize = true;
            lblTitle.Dock = DockStyle.Left;
            lblTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(24, 30, 48);
            lblTitle.MinimumSize = new Size(0, 59);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(20, 0, 0, 0);
            lblTitle.Text = "BÀN LÀM VIỆC HỆ THỐNG";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.UseMnemonic = false;

            lblUserInfo.AutoSize = true;
            lblUserInfo.Dock = DockStyle.Right;
            lblUserInfo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblUserInfo.ForeColor = Color.FromArgb(71, 85, 105);
            lblUserInfo.MinimumSize = new Size(0, 59);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Padding = new Padding(0, 0, 20, 0);
            lblUserInfo.Text = "Xin chào: ...";
            lblUserInfo.TextAlign = ContentAlignment.MiddleRight;
            lblUserInfo.UseMnemonic = false;

            panelTopHeader.BackColor = Color.White;
            panelTopHeader.Controls.Add(lblUserInfo);
            panelTopHeader.Controls.Add(lblTitle);
            panelTopHeader.Controls.Add(panelHeaderBorder);
            panelTopHeader.Dock = DockStyle.Top;
            panelTopHeader.Height = 60;
            panelTopHeader.Name = "panelTopHeader";

            // ==================== panelMainContent ====================
            panelMainContent.BackColor = Color.FromArgb(244, 245, 247);
            panelMainContent.Dock = DockStyle.Fill;
            panelMainContent.Name = "panelMainContent";

            // ==================== FormMainShell ====================
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 720);
            MinimumSize = new Size(1100, 650);
            Name = "FormMainShell";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tạp hóa Phố Thị - Phần mềm Quản lý Cửa hàng Tiện lợi thông minh";

            // Z-order để panelSidebar (Left) chiếm trọn chiều cao, panelTopHeader (Top) ở phần còn lại, panelMainContent (Fill) ở giữa
            Controls.Add(panelMainContent);
            Controls.Add(panelTopHeader);
            Controls.Add(panelSidebar);

            Load += FormMainShell_Load;

            panelSidebar.ResumeLayout(false);
            panelLogo.ResumeLayout(false);
            panelUserFooter.ResumeLayout(false);
            panelTopHeader.ResumeLayout(false);
            panelTopHeader.PerformLayout();
            ResumeLayout(false);
        }

        private static void ConfigureSidebarButton(Button btn, string name, string text)
        {
            btn.BackColor = Color.FromArgb(24, 30, 48);
            btn.Cursor = Cursors.Hand;
            btn.Dock = DockStyle.Top;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 50, 82);
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            btn.ForeColor = Color.White;
            btn.Height = 48;
            btn.Name = name;
            btn.Padding = new Padding(18, 0, 8, 0);
            btn.Text = text;
            btn.TextAlign = ContentAlignment.MiddleLeft;
        }
    }
}
