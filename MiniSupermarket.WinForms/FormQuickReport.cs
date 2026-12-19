using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormQuickReport : Form
    {
        public FormQuickReport()
        {
            InitializeComponent();
            dtpReportDate.Value = DateTime.Today;
            dtpReportDate.Enabled = !chkAllTime.Checked;
            SetupOrdersGrid();
        }

        private void SetupOrdersGrid()
        {
            dgvOrders.AutoGenerateColumns = false;
            dgvOrders.Columns.Clear();

            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "OrderCode", HeaderText = "Mã hóa đơn", Width = 160 });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CreatedDate",
                HeaderText = "Ngày lập",
                Width = 155,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CashierUsername", HeaderText = "Thu ngân", Width = 120 });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CustomerName", HeaderText = "Khách hàng", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalItems",
                HeaderText = "Số lượng",
                Width = 85,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FinalAmount",
                HeaderText = "Thành tiền",
                Width = 130,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
        }

        private async void FormQuickReport_Load(object? sender, EventArgs e)
        {
            // Bảo vệ phân quyền hai lớp (Defense-in-Depth) ngay bên trong Form con
            if (!string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của Tạp hóa Phố Thị!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Close();
                return;
            }

            await LoadReportAsync();
        }

        private async void btnRunReport_Click(object? sender, EventArgs e)
        {
            await LoadReportAsync();
        }

        private async Task LoadReportAsync()
        {
            try
            {
                btnRunReport.Enabled = false;
                string dateStr = dtpReportDate.Value.ToString("yyyy-MM-dd");
                string url = $"orders/quick-report?date={dateStr}&allTime={chkAllTime.Checked.ToString().ToLowerInvariant()}";

                var report = await ApiClientService.Client.GetFromJsonAsync<QuickReportDto>(url);
                if (report == null)
                {
                    return;
                }

                lblTotalOrders.Text = $"{report.TotalOrders:N0} đơn";
                lblTotalRevenue.Text = $"{report.TotalRevenue:N0} đ";
                lblBestSeller.Text = report.BestSellerQuantity > 0
                    ? $"{report.BestSellerName} ({report.BestSellerQuantity} SP)"
                    : report.BestSellerName;

                dgvOrders.DataSource = report.Orders ?? new List<ReportOrderItemDto>();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo doanh thu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRunReport.Enabled = true;
            }
        }
    }

    public class QuickReportDto
    {
        public DateTime ReportDate { get; set; }
        public bool AllTime { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public string BestSellerName { get; set; } = "Chưa có dữ liệu";
        public int BestSellerQuantity { get; set; }
        public List<ReportOrderItemDto> Orders { get; set; } = new();
    }

    public class ReportOrderItemDto
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string CashierUsername { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public int TotalItems { get; set; }
        public decimal FinalAmount { get; set; }
    }
}
