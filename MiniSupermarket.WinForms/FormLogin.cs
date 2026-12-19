using System;
using System.Drawing;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        private readonly HttpClient _client = new HttpClient();

        private TextBox txtUsername = null!;
        private TextBox txtPassword = null!;
        private CheckBox chkShowPassword = null!;
        private Button btnLogin = null!;
        private Label lblStatus = null!;

        private const string ApiUrl =
            "https://localhost:7256/api/Auth/login";

        public FormLogin()
        {
            InitializeComponent();
            BuildLoginInterface();
        }

        // ==========================================
        // 1. THIẾT KẾ GIAO DIỆN ĐĂNG NHẬP HIỆN ĐẠI
        // ==========================================

        private void BuildLoginInterface()
        {
            this.SuspendLayout();

            this.Text = "Tạp hóa Phố Thị - Đăng nhập hệ thống";
            this.ClientSize = new Size(960, 560);
            this.MinimumSize = new Size(976, 599);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10F);

            // ==================== PANEL TRÁI: THƯƠNG HIỆU ====================
            Panel panelBrand = new Panel
            {
                Dock = DockStyle.Left,
                Width = 380,
                BackColor = Color.FromArgb(24, 30, 48),
                Padding = new Padding(28, 36, 20, 24)
            };

            Label lblBadge = new Label
            {
                Text = "🛒",
                Font = new Font("Segoe UI Emoji", 32F),
                ForeColor = Color.White,
                Location = new Point(26, 26),
                Size = new Size(80, 62),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label lblBrandName = new Label
            {
                Text = "TẠP HÓA PHỐ THỊ",
                Font = new Font("Segoe UI", 16.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(28, 96),
                Size = new Size(330, 38),
                AutoEllipsis = false,
                UseMnemonic = false
            };

            Panel accentBar = new Panel
            {
                BackColor = Color.FromArgb(59, 130, 246),
                Location = new Point(30, 140),
                Size = new Size(64, 4)
            };

            Label lblBrandSub = new Label
            {
                Text = "Phần mềm Quản lý\nCửa hàng Tiện lợi Thông minh",
                Font = new Font("Segoe UI", 10.2F, FontStyle.Regular),
                ForeColor = Color.FromArgb(203, 213, 225),
                Location = new Point(28, 154),
                Size = new Size(330, 50),
                UseMnemonic = false
            };

            Panel card1 = CreateFeatureCard(28, 220, "⚡", "Bán hàng POS tốc độ cao", "Quét mã vạch & thanh toán tức thì", Color.FromArgb(59, 130, 246));
            Panel card2 = CreateFeatureCard(28, 282, "📦", "Quản lý Kho & Danh mục", "Kiểm soát tồn kho theo thời gian thực", Color.FromArgb(16, 185, 129));
            Panel card3 = CreateFeatureCard(28, 344, "⭐", "Khách hàng & Tích điểm", "Tự động tích điểm, nâng hạng hội viên", Color.FromArgb(245, 158, 11));
            Panel card4 = CreateFeatureCard(28, 406, "🛡", "Phân quyền bảo mật 3 vai trò", "Admin  •  Cashier  •  Warehouse (JWT)", Color.FromArgb(139, 92, 246));

            Panel footerDivider = new Panel
            {
                BackColor = Color.FromArgb(45, 59, 85),
                Location = new Point(28, 484),
                Size = new Size(324, 1)
            };

            Label lblFooterBrand = new Label
            {
                Text = "Tạp hóa Phố Thị  •  Phiên bản 4.0 (.NET 9)",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(28, 498),
                Size = new Size(324, 28),
                TextAlign = ContentAlignment.MiddleLeft,
                UseMnemonic = false
            };

            panelBrand.Controls.AddRange(new Control[]
            {
                lblBadge,
                lblBrandName,
                accentBar,
                lblBrandSub,
                card1,
                card2,
                card3,
                card4,
                footerDivider,
                lblFooterBrand
            });

            // ==================== PANEL PHẢI: FORM ĐĂNG NHẬP ====================
            Panel panelForm = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            Label lblTitle = new Label
            {
                Text = "ĐĂNG NHẬP HỆ THỐNG",
                Font = new Font("Segoe UI", 19F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Location = new Point(60, 48),
                Size = new Size(460, 44),
                UseMnemonic = false
            };

            Label lblSubtitle = new Label
            {
                Text = "Vui lòng nhập tài khoản nhân viên để bắt đầu ca làm việc",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(60, 96),
                Size = new Size(460, 32),
                UseMnemonic = false
            };

            Label lblUsername = new Label
            {
                Text = "Tên tài khoản",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85),
                Location = new Point(60, 148),
                AutoSize = true
            };

            Panel pnlUserBox = CreateInputContainer(60, 176, 460, 46);
            txtUsername = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 11.5F),
                Location = new Point(14, 11),
                Size = new Size(432, 26),
                PlaceholderText = "Nhập username (VD: admin01, cashier01, ware01)"
            };
            WireFocusBorder(txtUsername, pnlUserBox);
            pnlUserBox.Controls.Add(txtUsername);

            Label lblPassword = new Label
            {
                Text = "Mật khẩu",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85),
                Location = new Point(60, 240),
                AutoSize = true
            };

            Panel pnlPassBox = CreateInputContainer(60, 268, 460, 46);
            txtPassword = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 11.5F),
                Location = new Point(14, 11),
                Size = new Size(432, 26),
                UseSystemPasswordChar = true,
                PlaceholderText = "Nhập mật khẩu..."
            };
            WireFocusBorder(txtPassword, pnlPassBox);
            pnlPassBox.Controls.Add(txtPassword);

            chkShowPassword = new CheckBox
            {
                Text = "Hiển thị mật khẩu",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(60, 326),
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            chkShowPassword.CheckedChanged += (_, _) =>
            {
                txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            };

            btnLogin = new Button
            {
                Text = "ĐĂNG NHẬP",
                Location = new Point(60, 366),
                Size = new Size(460, 50),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnLogin.Click += btnLogin_Click;

            lblStatus = new Label
            {
                Text = "",
                Location = new Point(60, 428),
                Size = new Size(460, 38),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = Color.FromArgb(220, 38, 38),
                TextAlign = ContentAlignment.MiddleCenter,
                UseMnemonic = false
            };

            Label lblHint = new Label
            {
                Text = "Tài khoản kiểm thử: admin01 • cashier01 • ware01  (Mật khẩu: 123456)",
                Location = new Point(35, 496),
                Size = new Size(510, 36),
                Font = new Font("Segoe UI", 8.8F),
                ForeColor = Color.FromArgb(148, 163, 184),
                TextAlign = ContentAlignment.MiddleCenter,
                UseMnemonic = false
            };

            txtPassword.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    btnLogin.PerformClick();
                }
            };

            panelForm.Controls.AddRange(new Control[]
            {
                lblTitle,
                lblSubtitle,
                lblUsername,
                pnlUserBox,
                lblPassword,
                pnlPassBox,
                chkShowPassword,
                btnLogin,
                lblStatus,
                lblHint
            });

            this.Controls.Add(panelForm);
            this.Controls.Add(panelBrand);
            this.AcceptButton = btnLogin;

            this.ResumeLayout(false);
        }

        private static Panel CreateFeatureCard(int x, int y, string icon, string title, string subtitle, Color accentColor)
        {
            Panel card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(324, 52),
                BackColor = Color.FromArgb(32, 41, 66)
            };

            Panel leftBar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 4,
                BackColor = accentColor
            };

            Label lblIcon = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI Emoji", 13.5F),
                ForeColor = accentColor,
                Location = new Point(10, 7),
                Size = new Size(36, 36),
                TextAlign = ContentAlignment.MiddleCenter,
                UseMnemonic = false
            };

            Label lblCardTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 9.2F, FontStyle.Bold),
                ForeColor = Color.FromArgb(248, 250, 252),
                Location = new Point(50, 6),
                Size = new Size(268, 21),
                UseMnemonic = false
            };

            Label lblCardSub = new Label
            {
                Text = subtitle,
                Font = new Font("Segoe UI", 8F, FontStyle.Regular),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(50, 27),
                Size = new Size(268, 19),
                UseMnemonic = false
            };

            card.Controls.Add(lblCardTitle);
            card.Controls.Add(lblCardSub);
            card.Controls.Add(lblIcon);
            card.Controls.Add(leftBar);
            return card;
        }

        private static Panel CreateInputContainer(int x, int y, int width, int height)
        {
            Panel container = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = Color.FromArgb(248, 250, 252),
                Tag = Color.FromArgb(203, 213, 225)
            };

            container.Paint += (s, e) =>
            {
                if (s is Panel p && p.Tag is Color borderColor)
                {
                    using Pen pen = new Pen(borderColor, 1.5F);
                    e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
                }
            };

            return container;
        }

        private static void WireFocusBorder(TextBox textBox, Panel container)
        {
            textBox.BackColor = container.BackColor;

            textBox.Enter += (_, _) =>
            {
                container.BackColor = Color.White;
                textBox.BackColor = Color.White;
                container.Tag = Color.FromArgb(37, 99, 235);
                container.Invalidate();
            };

            textBox.Leave += (_, _) =>
            {
                container.BackColor = Color.FromArgb(248, 250, 252);
                textBox.BackColor = container.BackColor;
                container.Tag = Color.FromArgb(203, 213, 225);
                container.Invalidate();
            };
        }

        // ==========================================
        // 2. XỬ LÝ ĐĂNG NHẬP
        // ==========================================

        private async void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Vui lòng nhập tên tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            try
            {
                btnLogin.Enabled = false;
                btnLogin.Text = "ĐANG ĐĂNG NHẬP...";
                lblStatus.ForeColor = Color.FromArgb(37, 99, 235);
                lblStatus.Text = "Đang xác thực với máy chủ...";

                var loginData = new
                {
                    username = username,
                    password = password
                };

                HttpResponseMessage response =
                    await _client.PostAsJsonAsync(ApiUrl, loginData);

                string responseBody =
                    await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    lblStatus.ForeColor = Color.FromArgb(220, 38, 38);
                    lblStatus.Text = "Sai tài khoản, mật khẩu hoặc tài khoản bị khóa!";

                    MessageBox.Show(
                        "Không thể đăng nhập!\n" + responseBody,
                        "Lỗi đăng nhập",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                using JsonDocument document =
                    JsonDocument.Parse(responseBody);

                JsonElement root = document.RootElement;

                string token = FindJsonValue(
                    root,
                    "token",
                    "accessToken",
                    "access_token",
                    "jwt");

                if (string.IsNullOrWhiteSpace(token))
                {
                    MessageBox.Show(
                        "API đăng nhập thành công nhưng không tìm thấy JWT Token.\n\n" +
                        responseBody,
                        "Lỗi dữ liệu",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                string role = FindJsonValue(
                    root,
                    "role",
                    "currentRole");

                if (string.IsNullOrWhiteSpace(role))
                {
                    role = GetRoleFromJwt(token);
                }

                if (string.IsNullOrWhiteSpace(role))
                {
                    MessageBox.Show(
                        "Không xác định được vai trò tài khoản từ API hoặc JWT.",
                        "Lỗi phân quyền",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                string fullName = FindJsonValue(root, "fullName");
                string resolvedUsername = FindJsonValue(root, "username");

                // Lưu thông tin đăng nhập
                SessionManager.JwtToken = token;
                SessionManager.CurrentRole = role;
                SessionManager.CurrentUsername = string.IsNullOrWhiteSpace(resolvedUsername) ? username : resolvedUsername;
                SessionManager.CurrentFullName = fullName;
                ApiClientService.SetBearerToken(token);

                lblStatus.ForeColor = Color.FromArgb(21, 128, 61);
                lblStatus.Text = "Đăng nhập thành công!";

                MessageBox.Show(
                    "Đăng nhập thành công!\n" +
                    "Tài khoản: " + SessionManager.CurrentUsername + "\n" +
                    (string.IsNullOrWhiteSpace(fullName) ? "" : "Nhân viên: " + fullName + "\n") +
                    "Vai trò: " + role,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Mở khung điều khiển trung tâm FormMainShell (Single-Form Architecture)
                FormMainShell mainForm = new FormMainShell();

                this.Hide();

                mainForm.FormClosed += (s, args) =>
                {
                    if (mainForm.IsLogoutRequested)
                    {
                        txtPassword.Clear();
                        chkShowPassword.Checked = false;
                        lblStatus.ForeColor = Color.FromArgb(100, 116, 139);
                        lblStatus.Text = "Đã đăng xuất. Vui lòng đăng nhập lại.";
                        this.Show();
                        txtUsername.Focus();
                    }
                    else
                    {
                        this.Close();
                    }
                };

                mainForm.Show();
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(
                    "Không thể kết nối API!\n" +
                    "Hãy kiểm tra MiniSupermarket.API.\n\n" +
                    ex.Message,
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (JsonException ex)
            {
                MessageBox.Show(
                    "Dữ liệu trả về từ API không hợp lệ!\n" +
                    ex.Message,
                    "Lỗi dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Đã xảy ra lỗi:\n" + ex.Message,
                    "Lỗi hệ thống",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!this.IsDisposed)
                {
                    btnLogin.Enabled = true;
                    btnLogin.Text = "ĐĂNG NHẬP";
                }
            }
        }

        // ==========================================
        // 3. TÌM GIÁ TRỊ TRONG JSON
        // ==========================================

        private string FindJsonValue(
            JsonElement element,
            params string[] names)
        {
            if (element.ValueKind == JsonValueKind.Object)
            {
                foreach (JsonProperty property in element.EnumerateObject())
                {
                    foreach (string name in names)
                    {
                        if (string.Equals(
                            property.Name,
                            name,
                            StringComparison.OrdinalIgnoreCase))
                        {
                            if (property.Value.ValueKind == JsonValueKind.String)
                            {
                                return property.Value.GetString() ?? string.Empty;
                            }
                        }
                    }
                }

                foreach (JsonProperty property in element.EnumerateObject())
                {
                    string result = FindJsonValue(property.Value, names);
                    if (!string.IsNullOrWhiteSpace(result))
                        return result;
                }
            }

            return string.Empty;
        }

        // ==========================================
        // 4. ĐỌC ROLE TỪ JWT TOKEN
        // ==========================================

        private string GetRoleFromJwt(string token)
        {
            try
            {
                string[] parts = token.Split('.');
                if (parts.Length != 3)
                    return string.Empty;

                string payload = parts[1].Replace('-', '+').Replace('_', '/');
                switch (payload.Length % 4)
                {
                    case 2:
                        payload += "==";
                        break;
                    case 3:
                        payload += "=";
                        break;
                }

                byte[] bytes = Convert.FromBase64String(payload);
                string json = Encoding.UTF8.GetString(bytes);

                using JsonDocument document = JsonDocument.Parse(json);
                return FindJsonValue(
                    document.RootElement,
                    "role",
                    "roles",
                    "http://schemas.microsoft.com/ws/2008/06/identity/claims/role");
            }
            catch
            {
                return string.Empty;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _client.Dispose();
            base.OnFormClosed(e);
        }
    }
}
