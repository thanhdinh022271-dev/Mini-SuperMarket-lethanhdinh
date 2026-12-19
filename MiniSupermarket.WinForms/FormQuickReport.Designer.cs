#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    partial class FormQuickReport
    {
        private System.ComponentModel.IContainer? components = null;

        private FlowLayoutPanel panelFilter = null!;
        private Label lblDate = null!;
        private DateTimePicker dtpReportDate = null!;
        private CheckBox chkAllTime = null!;
        private Button btnRunReport = null!;

        private TableLayoutPanel layoutKpi = null!;
        private Panel cardOrders = null!;
        private Label lblOrdersCaption = null!;
        private Label lblTotalOrders = null!;

        private Panel cardRevenue = null!;
        private Label lblRevenueCaption = null!;
        private Label lblTotalRevenue = null!;

        private Panel cardBestSeller = null!;
        private Label lblBestSellerCaption = null!;
        private Label lblBestSeller = null!;

        private Panel panelOrdersList = null!;
        private Label lblOrdersGridHeader = null!;
        private DataGridView dgvOrders = null!;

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
            panelFilter = new FlowLayoutPanel();
            lblDate = new Label();
            dtpReportDate = new DateTimePicker();
            chkAllTime = new CheckBox();
            btnRunReport = new Button();

            layoutKpi = new TableLayoutPanel();
            cardOrders = new Panel();
            lblOrdersCaption = new Label();
            lblTotalOrders = new Label();

            cardRevenue = new Panel();
            lblRevenueCaption = new Label();
            lblTotalRevenue = new Label();

            cardBestSeller = new Panel();
            lblBestSellerCaption = new Label();
            lblBestSeller = new Label();

            panelOrdersList = new Panel();
            lblOrdersGridHeader = new Label();
            dgvOrders = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            panelFilter.SuspendLayout();
            layoutKpi.SuspendLayout();
            cardOrders.SuspendLayout();
            cardRevenue.SuspendLayout();
            cardBestSeller.SuspendLayout();
            panelOrdersList.SuspendLayout();
            SuspendLayout();

            // ==================== TOP FILTER BAR ====================
            panelFilter.Dock = DockStyle.Top;
            panelFilter.Height = 68;
            panelFilter.BackColor = Color.White;
            panelFilter.FlowDirection = FlowDirection.LeftToRight;
            panelFilter.WrapContents = false;
            panelFilter.Padding = new Padding(18, 15, 18, 12);

            lblDate.Text = "Chọn ngày báo cáo:";
            lblDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDate.AutoSize = true;
            lblDate.Margin = new Padding(0, 8, 10, 0);

            dtpReportDate.Name = "dtpReportDate";
            dtpReportDate.Format = DateTimePickerFormat.Short;
            dtpReportDate.Font = new Font("Segoe UI", 10.5F);
            dtpReportDate.Size = new Size(165, 32);
            dtpReportDate.Margin = new Padding(0, 3, 20, 0);

            chkAllTime.Name = "chkAllTime";
            chkAllTime.Text = "Xem tổng hợp toàn bộ thời gian";
            chkAllTime.Font = new Font("Segoe UI", 10F);
            chkAllTime.AutoSize = true;
            chkAllTime.Checked = true;
            chkAllTime.Margin = new Padding(0, 7, 24, 0);
            chkAllTime.CheckedChanged += (_, _) => dtpReportDate.Enabled = !chkAllTime.Checked;

            btnRunReport.Name = "btnRunReport";
            btnRunReport.Text = "Xem báo cáo";
            btnRunReport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRunReport.BackColor = Color.FromArgb(37, 99, 235);
            btnRunReport.ForeColor = Color.White;
            btnRunReport.FlatStyle = FlatStyle.Flat;
            btnRunReport.FlatAppearance.BorderSize = 0;
            btnRunReport.Cursor = Cursors.Hand;
            btnRunReport.Size = new Size(145, 36);
            btnRunReport.Margin = new Padding(0, 0, 0, 0);
            btnRunReport.Click += btnRunReport_Click;

            panelFilter.Controls.AddRange(new Control[] { lblDate, dtpReportDate, chkAllTime, btnRunReport });

            // ==================== 3 KPI CARDS ====================
            layoutKpi.ColumnCount = 3;
            layoutKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            layoutKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            layoutKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            layoutKpi.RowCount = 1;
            layoutKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutKpi.Dock = DockStyle.Top;
            layoutKpi.Height = 148;
            layoutKpi.Padding = new Padding(14, 14, 14, 8);
            layoutKpi.BackColor = Color.FromArgb(244, 245, 247);

            ConfigureKpiCard(
                cardOrders, lblOrdersCaption, lblTotalOrders,
                "TỔNG SỐ HÓA ĐƠN", "0",
                Color.FromArgb(30, 64, 175),
                new Padding(0, 0, 10, 0));

            ConfigureKpiCard(
                cardRevenue, lblRevenueCaption, lblTotalRevenue,
                "TỔNG DOANH THU", "0 đ",
                Color.FromArgb(21, 128, 61),
                new Padding(5, 0, 5, 0));

            ConfigureKpiCard(
                cardBestSeller, lblBestSellerCaption, lblBestSeller,
                "MẶT HÀNG BÁN CHẠY NHẤT", "Chưa có dữ liệu",
                Color.FromArgb(194, 65, 12),
                new Padding(10, 0, 0, 0));
            lblBestSeller.Font = new Font("Segoe UI", 13F, FontStyle.Bold);

            layoutKpi.Controls.Add(cardOrders, 0, 0);
            layoutKpi.Controls.Add(cardRevenue, 1, 0);
            layoutKpi.Controls.Add(cardBestSeller, 2, 0);

            // ==================== ORDERS DETAIL TABLE ====================
            panelOrdersList.Dock = DockStyle.Fill;
            panelOrdersList.Padding = new Padding(14, 6, 14, 14);
            panelOrdersList.BackColor = Color.FromArgb(244, 245, 247);

            lblOrdersGridHeader.Text = "CHI TIẾT DANH SÁCH HÓA ĐƠN TRONG KỲ BÁO CÁO";
            lblOrdersGridHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblOrdersGridHeader.ForeColor = Color.FromArgb(30, 41, 59);
            lblOrdersGridHeader.Dock = DockStyle.Top;
            lblOrdersGridHeader.Height = 32;

            dgvOrders.Name = "dgvOrders";
            dgvOrders.Dock = DockStyle.Fill;
            dgvOrders.BackgroundColor = Color.White;
            dgvOrders.BorderStyle = BorderStyle.FixedSingle;
            dgvOrders.ReadOnly = true;
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AllowUserToDeleteRows = false;
            dgvOrders.RowHeadersVisible = false;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            panelOrdersList.Controls.Add(dgvOrders);
            panelOrdersList.Controls.Add(lblOrdersGridHeader);

            // ==================== FormQuickReport ====================
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1050, 620);
            Font = new Font("Segoe UI", 10F);
            Name = "FormQuickReport";
            Text = "Báo cáo Doanh thu Nhanh";

            Controls.Add(panelOrdersList);
            Controls.Add(layoutKpi);
            Controls.Add(panelFilter);
            Load += FormQuickReport_Load;

            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            panelFilter.ResumeLayout(false);
            panelFilter.PerformLayout();
            layoutKpi.ResumeLayout(false);
            cardOrders.ResumeLayout(false);
            cardRevenue.ResumeLayout(false);
            cardBestSeller.ResumeLayout(false);
            panelOrdersList.ResumeLayout(false);
            ResumeLayout(false);
        }

        private static void ConfigureKpiCard(
            Panel card,
            Label lblCaption,
            Label lblValue,
            string caption,
            string initialValue,
            Color backColor,
            Padding margin)
        {
            card.Dock = DockStyle.Fill;
            card.BackColor = backColor;
            card.Margin = margin;
            card.Padding = new Padding(18, 16, 18, 16);

            lblCaption.Text = caption;
            lblCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCaption.ForeColor = Color.FromArgb(226, 232, 240);
            lblCaption.Dock = DockStyle.Top;
            lblCaption.Height = 26;

            lblValue.Text = initialValue;
            lblValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblValue.ForeColor = Color.White;
            lblValue.Dock = DockStyle.Fill;
            lblValue.TextAlign = ContentAlignment.MiddleLeft;

            card.Controls.Add(lblValue);
            card.Controls.Add(lblCaption);
        }
    }
}
