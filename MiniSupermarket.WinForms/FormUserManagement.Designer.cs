#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
    {
        private System.ComponentModel.IContainer? components = null;

        private TableLayoutPanel layoutRoot = null!;
        private DataGridView dgvUsers = null!;
        private Panel panelForm = null!;

        private Label lblHeader = null!;
        private TextBox txtUsername = null!;
        private TextBox txtFullName = null!;
        private TextBox txtPassword = null!;
        private ComboBox cboRole = null!;

        private Button btnAddUser = null!;
        private Button btnResetPassword = null!;
        private Button btnToggleLock = null!;
        private Button btnRefresh = null!;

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
            layoutRoot = new TableLayoutPanel();
            dgvUsers = new DataGridView();
            panelForm = new Panel();

            lblHeader = new Label();
            txtUsername = new TextBox();
            txtFullName = new TextBox();
            txtPassword = new TextBox();
            cboRole = new ComboBox();

            btnAddUser = new Button();
            btnResetPassword = new Button();
            btnToggleLock = new Button();
            btnRefresh = new Button();

            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            layoutRoot.SuspendLayout();
            panelForm.SuspendLayout();
            SuspendLayout();

            layoutRoot.ColumnCount = 2;
            layoutRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            layoutRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            layoutRoot.RowCount = 1;
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutRoot.Dock = DockStyle.Fill;
            layoutRoot.Padding = new Padding(14);
            layoutRoot.BackColor = Color.FromArgb(244, 245, 247);

            // LEFT: DataGridView
            dgvUsers.Name = "dgvUsers";
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.FixedSingle;
            dgvUsers.ReadOnly = true;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.MultiSelect = false;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.Margin = new Padding(0, 0, 10, 0);
            dgvUsers.CellClick += dgvUsers_CellClick;

            // RIGHT: Form panel
            panelForm.Dock = DockStyle.Fill;
            panelForm.BackColor = Color.White;
            panelForm.Padding = new Padding(18);
            panelForm.AutoScroll = true;

            lblHeader.Text = "THÔNG TIN TÀI KHOẢN";
            lblHeader.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(24, 30, 48);
            lblHeader.Location = new Point(18, 16);
            lblHeader.AutoSize = true;

            AddFieldLabel("Tên đăng nhập (Username):", 18, 60);
            txtUsername.Name = "txtUsername";
            txtUsername.Location = new Point(18, 84);
            txtUsername.Size = new Size(300, 30);

            AddFieldLabel("Họ và tên nhân viên:", 18, 126);
            txtFullName.Name = "txtFullName";
            txtFullName.Location = new Point(18, 150);
            txtFullName.Size = new Size(300, 30);

            AddFieldLabel("Mật khẩu khởi tạo:", 18, 192);
            txtPassword.Name = "txtPassword";
            txtPassword.Location = new Point(18, 216);
            txtPassword.Size = new Size(300, 30);
            txtPassword.UseSystemPasswordChar = true;

            AddFieldLabel("Vai trò phân quyền (Role):", 18, 258);
            cboRole.Name = "cboRole";
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Location = new Point(18, 282);
            cboRole.Size = new Size(300, 30);

            ConfigureButton(btnAddUser, "btnAddUser", "+ Tạo tài khoản mới", 18, 338, 300, 40, Color.SeaGreen);
            btnAddUser.Click += btnAddUser_Click;

            ConfigureButton(btnResetPassword, "btnResetPassword", "Đặt lại mật khẩu (123456)", 18, 390, 300, 38, Color.DodgerBlue);
            btnResetPassword.Click += btnResetPassword_Click;

            ConfigureButton(btnToggleLock, "btnToggleLock", "Khóa / Mở khóa tài khoản", 18, 440, 300, 38, Color.DarkOrange);
            btnToggleLock.Click += btnToggleLock_Click;

            ConfigureButton(btnRefresh, "btnRefresh", "Tải lại danh sách", 18, 490, 300, 36, Color.SlateGray);
            btnRefresh.Click += btnRefresh_Click;

            panelForm.Controls.AddRange(new Control[]
            {
                lblHeader, txtUsername, txtFullName, txtPassword, cboRole,
                btnAddUser, btnResetPassword, btnToggleLock, btnRefresh
            });

            layoutRoot.Controls.Add(dgvUsers, 0, 0);
            layoutRoot.Controls.Add(panelForm, 1, 0);

            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1050, 620);
            Font = new Font("Segoe UI", 10F);
            Name = "FormUserManagement";
            Text = "Quản trị Tài khoản & Phân quyền";
            Controls.Add(layoutRoot);
            Load += FormUserManagement_Load;

            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            layoutRoot.ResumeLayout(false);
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            ResumeLayout(false);
        }

        private void AddFieldLabel(string text, int x, int y)
        {
            panelForm.Controls.Add(new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85)
            });
        }

        private static void ConfigureButton(Button btn, string name, string text, int x, int y, int width, int height, Color color)
        {
            btn.Name = name;
            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(width, height);
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }
    }
}
