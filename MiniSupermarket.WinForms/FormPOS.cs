/*
 * Họ tên sinh viên: Lê Thanh Dinh
 * Mã sinh viên: 2124110222
 * Đề tài: Thiết kế và Thi công Phần mềm Quản lý Cửa hàng Tiện lợi thông minh -- Tạp hóa Phố Thị
 * Mô tả: Màn hình Bán hàng Quầy POS (Dành cho Cashier & Admin) tích hợp Bảng quét mã vạch sản phẩm
 */

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormPOS : Form
    {
        private readonly List<CartItemDto> _cart = new();
        private List<ProductDto> _allProducts = new();

        public FormPOS()
        {
            InitializeComponent();
            SetupCartGrid();
            SetupBarcodeCatalogGrid();
        }

        private async void FormPOS_Load(object? sender, EventArgs e)
        {
            await LoadProductBarcodesAsync();
            txtBarcode.Focus();
        }

        private void SetupCartGrid()
        {
            dgvCart.AutoGenerateColumns = false;
            dgvCart.Columns.Clear();

            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductId",
                HeaderText = "Mã SP",
                Width = 70
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductName",
                HeaderText = "Tên Sản Phẩm",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "UnitPrice",
                HeaderText = "Đơn Giá",
                Width = 105,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantity",
                HeaderText = "SL",
                Width = 55,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalPrice",
                HeaderText = "Thành Tiền",
                Width = 115,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
        }

        private void SetupBarcodeCatalogGrid()
        {
            dgvProductBarcodes.AutoGenerateColumns = false;
            dgvProductBarcodes.Columns.Clear();

            dgvProductBarcodes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colBarcode",
                DataPropertyName = "Barcode",
                HeaderText = "Mã Vạch",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(29, 78, 216)
                }
            });
            dgvProductBarcodes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colProductName",
                DataPropertyName = "ProductName",
                HeaderText = "Tên Sản Phẩm",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvProductBarcodes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPrice",
                DataPropertyName = "Price",
                HeaderText = "Đơn Giá",
                Width = 105,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvProductBarcodes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colStock",
                DataPropertyName = "StockQuantity",
                HeaderText = "Tồn Kho",
                Width = 75,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
        }

        private async Task LoadProductBarcodesAsync()
        {
            try
            {
                var products = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>("products");
                _allProducts = products ?? new List<ProductDto>();

                foreach (var p in _allProducts)
                {
                    if (p.Price <= 0 && p.SellingPrice > 0)
                    {
                        p.Price = p.SellingPrice;
                    }
                }

                ApplyCatalogFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải bảng mã vạch sản phẩm: " + ex.Message, "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ApplyCatalogFilter()
        {
            string keyword = txtSearchCatalog.Text.Trim();
            List<ProductDto> filtered;

            if (string.IsNullOrWhiteSpace(keyword))
            {
                filtered = _allProducts.ToList();
            }
            else
            {
                filtered = _allProducts
                    .Where(p =>
                        p.Barcode.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                        p.ProductName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            dgvProductBarcodes.DataSource = null;
            dgvProductBarcodes.DataSource = filtered;
        }

        private void txtSearchCatalog_TextChanged(object? sender, EventArgs e)
        {
            ApplyCatalogFilter();
        }

        private void dgvProductBarcodes_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            string? barcode = dgvProductBarcodes.Rows[e.RowIndex].Cells["colBarcode"].Value?.ToString();
            if (!string.IsNullOrWhiteSpace(barcode))
            {
                txtBarcode.Text = barcode;
            }
        }

        private async void dgvProductBarcodes_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            string? barcode = dgvProductBarcodes.Rows[e.RowIndex].Cells["colBarcode"].Value?.ToString();
            if (!string.IsNullOrWhiteSpace(barcode))
            {
                txtBarcode.Clear();
                await AddProductToCartByBarcodeAsync(barcode);
            }
        }

        private async void btnQuickScan_Click(object? sender, EventArgs e)
        {
            if (dgvProductBarcodes.CurrentRow == null || dgvProductBarcodes.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm trong bảng mã vạch!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string? barcode = dgvProductBarcodes.CurrentRow.Cells["colBarcode"].Value?.ToString();
            if (!string.IsNullOrWhiteSpace(barcode))
            {
                txtBarcode.Clear();
                await AddProductToCartByBarcodeAsync(barcode);
            }
        }

        private async void btnReloadCatalog_Click(object? sender, EventArgs e)
        {
            txtSearchCatalog.Clear();
            await LoadProductBarcodesAsync();
        }

        // Phím tắt F9 để thanh toán nhanh
        private void FormPOS_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F9)
            {
                e.SuppressKeyPress = true;
                btnCheckout.PerformClick();
            }
        }

        // Bắt sự kiện quét mã Barcode (nhấn Enter)
        private async void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                e.SuppressKeyPress = true;
                string barcode = txtBarcode.Text.Trim();
                txtBarcode.Clear();
                await AddProductToCartByBarcodeAsync(barcode);
            }
        }

        private async void btnAddBarcode_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                MessageBox.Show("Vui lòng nhập hoặc chọn mã vạch sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBarcode.Focus();
                return;
            }

            string barcode = txtBarcode.Text.Trim();
            txtBarcode.Clear();
            await AddProductToCartByBarcodeAsync(barcode);
        }

        private void btnRemoveSelected_Click(object? sender, EventArgs e)
        {
            if (dgvCart.CurrentRow == null || dgvCart.CurrentRow.Index < 0)
            {
                return;
            }

            int idx = dgvCart.CurrentRow.Index;
            if (idx >= 0 && idx < _cart.Count)
            {
                _cart.RemoveAt(idx);
                UpdateCartDisplay();
            }
        }

        private async Task AddProductToCartByBarcodeAsync(string barcode)
        {
            try
            {
                var response = await ApiClientService.Client.GetAsync($"products/barcode/{Uri.EscapeDataString(barcode)}");
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show($"Không tìm thấy sản phẩm có mã vạch '{barcode}'!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var product = await response.Content.ReadFromJsonAsync<ProductDto>();
                if (product == null)
                {
                    MessageBox.Show("Không đọc được dữ liệu sản phẩm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal unitPrice = product.Price > 0 ? product.Price : product.SellingPrice;
                var existingItem = _cart.FirstOrDefault(c => c.ProductId == product.ProductId);

                if (existingItem != null)
                {
                    if (existingItem.Quantity + 1 > product.StockQuantity)
                    {
                        MessageBox.Show($"Sản phẩm '{product.ProductName}' chỉ còn {product.StockQuantity} trong kho!", "Cảnh báo tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    existingItem.Quantity++;
                }
                else
                {
                    if (product.StockQuantity <= 0)
                    {
                        MessageBox.Show($"Sản phẩm '{product.ProductName}' đã hết hàng!", "Cảnh báo tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    _cart.Add(new CartItemDto
                    {
                        ProductId = product.ProductId,
                        ProductName = product.ProductName,
                        UnitPrice = unitPrice,
                        Quantity = 1
                    });
                }

                UpdateCartDisplay();
                txtBarcode.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void txtCustomerPhone_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await LookupCustomerAsync();
            }
        }

        private async void btnFindCustomer_Click(object? sender, EventArgs e)
        {
            await LookupCustomerAsync();
        }

        private async Task LookupCustomerAsync()
        {
            string phone = txtCustomerPhone.Text.Trim();
            if (string.IsNullOrWhiteSpace(phone))
            {
                lblCustomerName.Text = "Khách hàng: Khách vãng lai";
                return;
            }

            try
            {
                var list = await ApiClientService.Client.GetFromJsonAsync<List<CustomerDto>>(
                    $"customers/search?keyword={Uri.EscapeDataString(phone)}");
                var matched = list?.FirstOrDefault(c => c.PhoneNumber == phone) ?? list?.FirstOrDefault();

                if (matched != null)
                {
                    lblCustomerName.Text = $"Khách hàng: {matched.CustomerName} | Hạng: {matched.MembershipRank} ({matched.RewardPoints} điểm)";
                    lblCustomerName.ForeColor = Color.FromArgb(21, 128, 61);
                }
                else
                {
                    lblCustomerName.Text = "Không tìm thấy hội viên (Tính là Khách vãng lai)";
                    lblCustomerName.ForeColor = Color.DarkOrange;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tra cứu khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateCartDisplay()
        {
            dgvCart.DataSource = null;
            dgvCart.DataSource = _cart.ToList();

            decimal total = _cart.Sum(x => x.TotalPrice);
            lblTotalAmount.Text = $"{total:N0} đ";
            CalculateChange();
        }

        private void txtCashReceived_TextChanged(object? sender, EventArgs e)
        {
            CalculateChange();
        }

        private static bool TryParseVnd(string input, out decimal amount)
        {
            string cleaned = input.Trim().Replace(",", "").Replace(".", "").Replace(" ", "");
            return decimal.TryParse(cleaned, out amount);
        }

        private void CalculateChange()
        {
            decimal total = _cart.Sum(x => x.TotalPrice);
            if (TryParseVnd(txtCashReceived.Text, out decimal cashReceived))
            {
                decimal change = cashReceived - total;
                lblChange.Text = change >= 0 ? $"{change:N0} đ" : "Chưa đủ tiền!";
                lblChange.ForeColor = change >= 0 ? Color.Black : Color.Red;
            }
            else
            {
                lblChange.Text = "0 đ";
                lblChange.ForeColor = Color.Black;
            }
        }

        private async void btnCheckout_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal total = _cart.Sum(x => x.TotalPrice);
            if (!string.IsNullOrWhiteSpace(txtCashReceived.Text) && TryParseVnd(txtCashReceived.Text, out decimal cashReceived) && cashReceived < total)
            {
                MessageBox.Show("Tiền khách đưa chưa đủ để thanh toán!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCashReceived.Focus();
                return;
            }

            try
            {
                btnCheckout.Enabled = false;

                var orderRequest = new
                {
                    CashierUsername = SessionManager.CurrentUsername,
                    CustomerPhone = txtCustomerPhone.Text.Trim(),
                    Items = _cart.Select(i => new { i.ProductId, i.Quantity, i.UnitPrice }).ToList()
                };

                var response = await ApiClientService.Client.PostAsJsonAsync("orders/checkout", orderRequest);
                string body = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    string orderCode = string.Empty;
                    try
                    {
                        using var doc = JsonDocument.Parse(body);
                        if (doc.RootElement.TryGetProperty("orderCode", out var codeEl))
                        {
                            orderCode = codeEl.GetString() ?? string.Empty;
                        }
                    }
                    catch { }

                    MessageBox.Show(
                        $"Thanh toán thành công và đã lưu hóa đơn!\n" +
                        (string.IsNullOrWhiteSpace(orderCode) ? "" : $"Mã hóa đơn: {orderCode}\n") +
                        $"Tổng tiền: {total:N0} đ",
                        "Thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ResetPOS();
                    await LoadProductBarcodesAsync();
                }
                else
                {
                    MessageBox.Show("Thanh toán thất bại từ máy chủ!\n" + body, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCheckout.Enabled = true;
            }
        }

        private void btnClearCart_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc chắn muốn hủy toàn bộ giỏ hàng hiện tại?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                ResetPOS();
            }
        }

        private void ResetPOS()
        {
            _cart.Clear();
            UpdateCartDisplay();
            txtCashReceived.Clear();
            txtCustomerPhone.Clear();
            lblCustomerName.Text = "Khách hàng: Khách vãng lai";
            lblCustomerName.ForeColor = Color.FromArgb(37, 99, 235);
            txtBarcode.Focus();
        }
    }

    public class CartItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
    }

    public class ProductDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string Unit { get; set; } = string.Empty;
    }
}
