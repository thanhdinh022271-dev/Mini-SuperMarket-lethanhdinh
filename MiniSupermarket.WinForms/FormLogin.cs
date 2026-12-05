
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

        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblStatus;

        private const string ApiUrl =
            "https://localhost:7256/api/Auth/login";

        public FormLogin()
        {
            InitializeComponent();
            BuildLoginInterface();
        }

        // ==========================================
        // 1. THIẾT KẾ GIAO DIỆN ĐĂNG NHẬP
        // ==========================================

        private void BuildLoginInterface()
        {
            this.Text = "ĐĂNG NHẬP HỆ THỐNG";
            this.Size = new Size(520, 430);
            this.MinimumSize = new Size(520, 430);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 10);

            Label lblTitle = new Label
            {
                Text = "MINI SUPERMARKET",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(30, 35),
                Size = new Size(440, 50)
            };

            Label lblSubtitle = new Label
            {
                Text = "ĐĂNG NHẬP HỆ THỐNG QUẢN LÝ",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(30, 85),
                Size = new Size(440, 30)
            };

            Label lblUsername = new Label
            {
                Text = "Tên tài khoản:",
                Location = new Point(65, 145),
                AutoSize = true
            };

            txtUsername = new TextBox
            {
                Location = new Point(65, 175),
                Size = new Size(380, 35),
                Font = new Font("Segoe UI", 11)
            };

            Label lblPassword = new Label
            {
                Text = "Mật khẩu:",
                Location = new Point(65, 225),
                AutoSize = true
            };

            txtPassword = new TextBox
            {
                Location = new Point(65, 255),
                Size = new Size(380, 35),
                Font = new Font("Segoe UI", 11),
                UseSystemPasswordChar = true
            };

            btnLogin = new Button
            {
                Text = "ĐĂNG NHẬP",
                Location = new Point(65, 310),
                Size = new Size(380, 42),
                BackColor = Color.RoyalBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += btnLogin_Click;

            lblStatus = new Label
            {
                Text = "",
                Location = new Point(65, 360),
                Size = new Size(380, 30),
                ForeColor = Color.Red,
                TextAlign = ContentAlignment.MiddleCenter
            };

            txtPassword.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    btnLogin.PerformClick();
                }
            };

            this.Controls.AddRange(new Control[]
            {
                lblTitle,
                lblSubtitle,
                lblUsername,
                txtUsername,
                lblPassword,
                txtPassword,
                btnLogin,
                lblStatus
            });

            this.AcceptButton = btnLogin;
        }

        // ==========================================
        // 2. XỬ LÝ ĐĂNG NHẬP
        // ==========================================

        private async void btnLogin_Click(
            object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Vui lòng nhập tên tài khoản!");
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!");
                txtPassword.Focus();
                return;
            }

            try
            {
                btnLogin.Enabled = false;
                btnLogin.Text = "ĐANG ĐĂNG NHẬP...";
                lblStatus.ForeColor = Color.DarkBlue;
                lblStatus.Text = "Đang kết nối máy chủ...";

                var loginData = new
                {
                    username = username,
                    password = password
                };

                HttpResponseMessage response =
                    await _client.PostAsJsonAsync(
                        ApiUrl, loginData);

                string responseBody =
                    await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    lblStatus.ForeColor = Color.Red;
                    lblStatus.Text = "Đăng nhập thất bại!";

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

                // Nếu API không trả Role riêng,
                // đọc Role từ JWT Token.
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

                // Lưu thông tin đăng nhập
                SessionManager.JwtToken = token;
                SessionManager.CurrentRole = role;
                SessionManager.CurrentUsername = username;

                lblStatus.ForeColor = Color.Green;
                lblStatus.Text = "Đăng nhập thành công!";

                MessageBox.Show(
                    "Đăng nhập thành công!\n" +
                    "Tài khoản: " + username + "\n" +
                    "Vai trò: " + role,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Mở Form quản lý khách hàng
                FormCustomerManagement mainForm =
                    new FormCustomerManagement();

                this.Hide();

                mainForm.FormClosed += (s, args) =>
                {
                    if (mainForm.IsLogoutRequested)
                    {
                        txtPassword.Clear();
                        lblStatus.ForeColor = Color.Gray;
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
                            if (property.Value.ValueKind ==
                                JsonValueKind.String)
                            {
                                return property.Value.GetString()
                                    ?? string.Empty;
                            }
                        }
                    }
                }

                foreach (JsonProperty property in element.EnumerateObject())
                {
                    string result = FindJsonValue(
                        property.Value, names);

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

                string payload = parts[1];

                payload = payload
                    .Replace('-', '+')
                    .Replace('_', '/');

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

                using JsonDocument document =
                    JsonDocument.Parse(json);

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
