#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    partial class FormPOS
    {
        private System.ComponentModel.IContainer? components = null;

        private TableLayoutPanel layoutRoot = null!;
        private Panel panelLeft = null!;
        private TableLayoutPanel layoutLeftSplit = null!;

        // Khu vực trên (Giỏ hàng & Ô quét mã vạch)
        private Panel panelCartSection = null!;
        private Panel panelBarcodeTop = null!;
        private Label lblBarcodePrompt = null!;
        private FlowLayoutPanel flowBarcodeBar = null!;
        private TextBox txtBarcode = null!;
        private Button btnAddBarcode = null!;
        private Button btnRemoveSelected = null!;
        private DataGridView dgvCart = null!;

        // Khu vực dưới (Bảng mã vạch sản phẩm cho Cashier quét nhanh)
        private Panel panelCatalogSection = null!;
        private Panel panelCatalogTop = null!;
        private Label lblCatalogHeader = null!;
        private FlowLayoutPanel flowCatalogBar = null!;
        private TextBox txtSearchCatalog = null!;
        private Button btnQuickScan = null!;
        private Button btnReloadCatalog = null!;
        private DataGridView dgvProductBarcodes = null!;

        // Khu vực phải (Thông tin khách hàng & Thanh toán)
        private Panel panelRight = null!;
        private Label lblPaymentHeader = null!;
        private Label lblPhoneCaption = null!;
        private TextBox txtCustomerPhone = null!;
        private Button btnFindCustomer = null!;
        private Label lblCustomerName = null!;
        private Label lblTotalCaption = null!;
        private Label lblTotalAmount = null!;
        private Label lblCashCaption = null!;
        private TextBox txtCashReceived = null!;
        private Label lblChangeCaption = null!;
        private Label lblChange = null!;
        private Button btnCheckout = null!;
        private Button btnClearCart = null!;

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
            panelLeft = new Panel();
            layoutLeftSplit = new TableLayoutPanel();

            panelCartSection = new Panel();
            panelBarcodeTop = new Panel();
            lblBarcodePrompt = new Label();
            flowBarcodeBar = new FlowLayoutPanel();
            txtBarcode = new TextBox();
            btnAddBarcode = new Button();
            btnRemoveSelected = new Button();
            dgvCart = new DataGridView();

            panelCatalogSection = new Panel();
            panelCatalogTop = new Panel();
            lblCatalogHeader = new Label();
            flowCatalogBar = new FlowLayoutPanel();
            txtSearchCatalog = new TextBox();
            btnQuickScan = new Button();
            btnReloadCatalog = new Button();
            dgvProductBarcodes = new DataGridView();

            panelRight = new Panel();
            lblPaymentHeader = new Label();
            lblPhoneCaption = new Label();
            txtCustomerPhone = new TextBox();
            btnFindCustomer = new Button();
            lblCustomerName = new Label();
            lblTotalCaption = new Label();
            lblTotalAmount = new Label();
            lblCashCaption = new Label();
            txtCashReceived = new TextBox();
            lblChangeCaption = new Label();
            lblChange = new Label();
            btnCheckout = new Button();
            btnClearCart = new Button();

            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductBarcodes).BeginInit();
            layoutRoot.SuspendLayout();
            panelLeft.SuspendLayout();
            layoutLeftSplit.SuspendLayout();
            panelCartSection.SuspendLayout();
            panelBarcodeTop.SuspendLayout();
            flowBarcodeBar.SuspendLayout();
            panelCatalogSection.SuspendLayout();
            panelCatalogTop.SuspendLayout();
            flowCatalogBar.SuspendLayout();
            panelRight.SuspendLayout();
            SuspendLayout();

            // ==================== Root 65% / 35% Split ====================
            layoutRoot.ColumnCount = 2;
            layoutRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            layoutRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            layoutRoot.RowCount = 1;
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutRoot.Dock = DockStyle.Fill;
            layoutRoot.Padding = new Padding(12);
            layoutRoot.BackColor = Color.FromArgb(244, 245, 247);

            // ==================== LEFT PANEL (65%): Cart (Top) + Barcode Table (Bottom) ====================
            panelLeft.Dock = DockStyle.Fill;
            panelLeft.BackColor = Color.Transparent;
            panelLeft.Margin = new Padding(0, 0, 10, 0);

            layoutLeftSplit.ColumnCount = 1;
            layoutLeftSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutLeftSplit.RowCount = 2;
            layoutLeftSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            layoutLeftSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            layoutLeftSplit.Dock = DockStyle.Fill;
            layoutLeftSplit.Margin = new Padding(0);

            // ---------- TOP HALF: Ô quét mã vạch + Giỏ hàng thanh toán ----------
            panelCartSection.Dock = DockStyle.Fill;
            panelCartSection.BackColor = Color.White;
            panelCartSection.Padding = new Padding(12);
            panelCartSection.Margin = new Padding(0, 0, 0, 8);

            lblBarcodePrompt.Text = "Quét hoặc nhập mã vạch sản phẩm rồi nhấn Enter (hoặc chọn từ bảng mã vạch bên dưới):";
            lblBarcodePrompt.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblBarcodePrompt.ForeColor = Color.FromArgb(30, 41, 59);
            lblBarcodePrompt.Dock = DockStyle.Top;
            lblBarcodePrompt.Height = 24;
            lblBarcodePrompt.UseMnemonic = false;

            txtBarcode.Name = "txtBarcode";
            txtBarcode.Font = new Font("Segoe UI", 11F);
            txtBarcode.Size = new Size(275, 32);
            txtBarcode.Margin = new Padding(0, 2, 8, 0);
            txtBarcode.PlaceholderText = "Nhập hoặc quét mã vạch...";
            txtBarcode.KeyDown += txtBarcode_KeyDown;

            btnAddBarcode.Name = "btnAddBarcode";
            btnAddBarcode.Text = "+ Thêm vào giỏ";
            btnAddBarcode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddBarcode.BackColor = Color.FromArgb(37, 99, 235);
            btnAddBarcode.ForeColor = Color.White;
            btnAddBarcode.FlatStyle = FlatStyle.Flat;
            btnAddBarcode.FlatAppearance.BorderSize = 0;
            btnAddBarcode.Cursor = Cursors.Hand;
            btnAddBarcode.Size = new Size(125, 32);
            btnAddBarcode.Margin = new Padding(0, 2, 8, 0);
            btnAddBarcode.Click += btnAddBarcode_Click;

            btnRemoveSelected.Name = "btnRemoveSelected";
            btnRemoveSelected.Text = "Xóa dòng";
            btnRemoveSelected.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRemoveSelected.BackColor = Color.FromArgb(100, 116, 139);
            btnRemoveSelected.ForeColor = Color.White;
            btnRemoveSelected.FlatStyle = FlatStyle.Flat;
            btnRemoveSelected.FlatAppearance.BorderSize = 0;
            btnRemoveSelected.Cursor = Cursors.Hand;
            btnRemoveSelected.Size = new Size(95, 32);
            btnRemoveSelected.Margin = new Padding(0, 2, 0, 0);
            btnRemoveSelected.Click += btnRemoveSelected_Click;

            flowBarcodeBar.Dock = DockStyle.Fill;
            flowBarcodeBar.FlowDirection = FlowDirection.LeftToRight;
            flowBarcodeBar.WrapContents = false;
            flowBarcodeBar.AutoScroll = true;
            flowBarcodeBar.Controls.Add(txtBarcode);
            flowBarcodeBar.Controls.Add(btnAddBarcode);
            flowBarcodeBar.Controls.Add(btnRemoveSelected);

            panelBarcodeTop.Dock = DockStyle.Top;
            panelBarcodeTop.Height = 68;
            panelBarcodeTop.Controls.Add(flowBarcodeBar);
            panelBarcodeTop.Controls.Add(lblBarcodePrompt);

            dgvCart.Name = "dgvCart";
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.BorderStyle = BorderStyle.FixedSingle;
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersVisible = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.MultiSelect = false;
            dgvCart.Font = new Font("Segoe UI", 9.5F);
            dgvCart.RowTemplate.Height = 30;

            panelCartSection.Controls.Add(dgvCart);
            panelCartSection.Controls.Add(panelBarcodeTop);

            // ---------- BOTTOM HALF: Bảng mã vạch sản phẩm cho Cashier ----------
            panelCatalogSection.Dock = DockStyle.Fill;
            panelCatalogSection.BackColor = Color.White;
            panelCatalogSection.Padding = new Padding(12);
            panelCatalogSection.Margin = new Padding(0);

            lblCatalogHeader.Text = "BẢNG MÃ VẠCH SẢN PHẨM — TẠP HÓA PHỐ THỊ (Click chọn mã | Nhấn đúp để quét nhanh vào giỏ)";
            lblCatalogHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCatalogHeader.ForeColor = Color.FromArgb(24, 30, 48);
            lblCatalogHeader.Dock = DockStyle.Top;
            lblCatalogHeader.Height = 24;
            lblCatalogHeader.UseMnemonic = false;

            txtSearchCatalog.Name = "txtSearchCatalog";
            txtSearchCatalog.Font = new Font("Segoe UI", 10F);
            txtSearchCatalog.Size = new Size(275, 30);
            txtSearchCatalog.Margin = new Padding(0, 2, 8, 0);
            txtSearchCatalog.PlaceholderText = "Lọc nhanh theo mã vạch hoặc tên sản phẩm...";
            txtSearchCatalog.TextChanged += txtSearchCatalog_TextChanged;

            btnQuickScan.Name = "btnQuickScan";
            btnQuickScan.Text = "Quét mã chọn";
            btnQuickScan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnQuickScan.BackColor = Color.FromArgb(14, 116, 144);
            btnQuickScan.ForeColor = Color.White;
            btnQuickScan.FlatStyle = FlatStyle.Flat;
            btnQuickScan.FlatAppearance.BorderSize = 0;
            btnQuickScan.Cursor = Cursors.Hand;
            btnQuickScan.Size = new Size(125, 30);
            btnQuickScan.Margin = new Padding(0, 2, 8, 0);
            btnQuickScan.Click += btnQuickScan_Click;

            btnReloadCatalog.Name = "btnReloadCatalog";
            btnReloadCatalog.Text = "Tải lại";
            btnReloadCatalog.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnReloadCatalog.BackColor = Color.FromArgb(100, 116, 139);
            btnReloadCatalog.ForeColor = Color.White;
            btnReloadCatalog.FlatStyle = FlatStyle.Flat;
            btnReloadCatalog.FlatAppearance.BorderSize = 0;
            btnReloadCatalog.Cursor = Cursors.Hand;
            btnReloadCatalog.Size = new Size(80, 30);
            btnReloadCatalog.Margin = new Padding(0, 2, 0, 0);
            btnReloadCatalog.Click += btnReloadCatalog_Click;

            flowCatalogBar.Dock = DockStyle.Fill;
            flowCatalogBar.FlowDirection = FlowDirection.LeftToRight;
            flowCatalogBar.WrapContents = false;
            flowCatalogBar.AutoScroll = true;
            flowCatalogBar.Controls.Add(txtSearchCatalog);
            flowCatalogBar.Controls.Add(btnQuickScan);
            flowCatalogBar.Controls.Add(btnReloadCatalog);

            panelCatalogTop.Dock = DockStyle.Top;
            panelCatalogTop.Height = 64;
            panelCatalogTop.Controls.Add(flowCatalogBar);
            panelCatalogTop.Controls.Add(lblCatalogHeader);

            dgvProductBarcodes.Name = "dgvProductBarcodes";
            dgvProductBarcodes.Dock = DockStyle.Fill;
            dgvProductBarcodes.BackgroundColor = Color.White;
            dgvProductBarcodes.BorderStyle = BorderStyle.FixedSingle;
            dgvProductBarcodes.AllowUserToAddRows = false;
            dgvProductBarcodes.AllowUserToDeleteRows = false;
            dgvProductBarcodes.ReadOnly = true;
            dgvProductBarcodes.RowHeadersVisible = false;
            dgvProductBarcodes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductBarcodes.MultiSelect = false;
            dgvProductBarcodes.Font = new Font("Segoe UI", 9.5F);
            dgvProductBarcodes.RowTemplate.Height = 28;
            dgvProductBarcodes.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvProductBarcodes.CellClick += dgvProductBarcodes_CellClick;
            dgvProductBarcodes.CellDoubleClick += dgvProductBarcodes_CellDoubleClick;

            panelCatalogSection.Controls.Add(dgvProductBarcodes);
            panelCatalogSection.Controls.Add(panelCatalogTop);

            layoutLeftSplit.Controls.Add(panelCartSection, 0, 0);
            layoutLeftSplit.Controls.Add(panelCatalogSection, 0, 1);
            panelLeft.Controls.Add(layoutLeftSplit);

            // ==================== RIGHT PANEL (35%): Customer & Checkout ====================
            panelRight.Dock = DockStyle.Fill;
            panelRight.BackColor = Color.White;
            panelRight.Padding = new Padding(18);
            panelRight.AutoScroll = true;

            lblPaymentHeader.Text = "THÔNG TIN THANH TOÁN";
            lblPaymentHeader.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblPaymentHeader.ForeColor = Color.FromArgb(24, 30, 48);
            lblPaymentHeader.Location = new Point(18, 16);
            lblPaymentHeader.AutoSize = true;

            lblPhoneCaption.Text = "SĐT Khách hàng thành viên (tích điểm):";
            lblPhoneCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPhoneCaption.ForeColor = Color.FromArgb(51, 65, 85);
            lblPhoneCaption.Location = new Point(18, 60);
            lblPhoneCaption.AutoSize = true;

            txtCustomerPhone.Name = "txtCustomerPhone";
            txtCustomerPhone.Font = new Font("Segoe UI", 11F);
            txtCustomerPhone.Location = new Point(18, 86);
            txtCustomerPhone.Size = new Size(215, 30);
            txtCustomerPhone.PlaceholderText = "VD: 0901122334";
            txtCustomerPhone.KeyDown += txtCustomerPhone_KeyDown;

            btnFindCustomer.Name = "btnFindCustomer";
            btnFindCustomer.Text = "Tra cứu";
            btnFindCustomer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnFindCustomer.BackColor = Color.FromArgb(14, 116, 144);
            btnFindCustomer.ForeColor = Color.White;
            btnFindCustomer.FlatStyle = FlatStyle.Flat;
            btnFindCustomer.FlatAppearance.BorderSize = 0;
            btnFindCustomer.Cursor = Cursors.Hand;
            btnFindCustomer.Location = new Point(242, 85);
            btnFindCustomer.Size = new Size(82, 32);
            btnFindCustomer.Click += btnFindCustomer_Click;

            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Text = "Khách hàng: Khách vãng lai";
            lblCustomerName.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            lblCustomerName.ForeColor = Color.FromArgb(37, 99, 235);
            lblCustomerName.Location = new Point(18, 126);
            lblCustomerName.Size = new Size(310, 42);

            lblTotalCaption.Text = "TỔNG TIỀN CẦN THANH TOÁN:";
            lblTotalCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalCaption.ForeColor = Color.FromArgb(51, 65, 85);
            lblTotalCaption.Location = new Point(18, 182);
            lblTotalCaption.AutoSize = true;

            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Text = "0 đ";
            lblTotalAmount.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(22, 163, 74);
            lblTotalAmount.Location = new Point(18, 208);
            lblTotalAmount.Size = new Size(310, 50);

            lblCashCaption.Text = "Tiền khách đưa (VNĐ):";
            lblCashCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCashCaption.ForeColor = Color.FromArgb(51, 65, 85);
            lblCashCaption.Location = new Point(18, 274);
            lblCashCaption.AutoSize = true;

            txtCashReceived.Name = "txtCashReceived";
            txtCashReceived.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            txtCashReceived.Location = new Point(18, 300);
            txtCashReceived.Size = new Size(306, 34);
            txtCashReceived.PlaceholderText = "Nhập số tiền khách đưa...";
            txtCashReceived.TextChanged += txtCashReceived_TextChanged;

            lblChangeCaption.Text = "Tiền thừa trả khách:";
            lblChangeCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblChangeCaption.ForeColor = Color.FromArgb(51, 65, 85);
            lblChangeCaption.Location = new Point(18, 348);
            lblChangeCaption.AutoSize = true;

            lblChange.Name = "lblChange";
            lblChange.Text = "0 đ";
            lblChange.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblChange.ForeColor = Color.Black;
            lblChange.Location = new Point(18, 372);
            lblChange.Size = new Size(310, 38);

            btnCheckout.Name = "btnCheckout";
            btnCheckout.Text = "THANH TOÁN (F9)";
            btnCheckout.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCheckout.BackColor = Color.FromArgb(21, 128, 61);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.Cursor = Cursors.Hand;
            btnCheckout.Location = new Point(18, 432);
            btnCheckout.Size = new Size(306, 52);
            btnCheckout.Click += btnCheckout_Click;

            btnClearCart.Name = "btnClearCart";
            btnClearCart.Text = "HỦY GIỎ HÀNG";
            btnClearCart.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnClearCart.BackColor = Color.FromArgb(220, 38, 38);
            btnClearCart.ForeColor = Color.White;
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.FlatAppearance.BorderSize = 0;
            btnClearCart.Cursor = Cursors.Hand;
            btnClearCart.Location = new Point(18, 496);
            btnClearCart.Size = new Size(306, 44);
            btnClearCart.Click += btnClearCart_Click;

            panelRight.Controls.AddRange(new Control[]
            {
                lblPaymentHeader,
                lblPhoneCaption,
                txtCustomerPhone,
                btnFindCustomer,
                lblCustomerName,
                lblTotalCaption,
                lblTotalAmount,
                lblCashCaption,
                txtCashReceived,
                lblChangeCaption,
                lblChange,
                btnCheckout,
                btnClearCart
            });

            layoutRoot.Controls.Add(panelLeft, 0, 0);
            layoutRoot.Controls.Add(panelRight, 1, 0);

            // ==================== FormPOS ====================
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1050, 640);
            Font = new Font("Segoe UI", 10F);
            KeyPreview = true;
            Name = "FormPOS";
            Text = "Bán hàng Quầy POS - Tạp hóa Phố Thị";
            Controls.Add(layoutRoot);
            Load += FormPOS_Load;
            KeyDown += FormPOS_KeyDown;

            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductBarcodes).EndInit();
            layoutRoot.ResumeLayout(false);
            panelLeft.ResumeLayout(false);
            layoutLeftSplit.ResumeLayout(false);
            panelCartSection.ResumeLayout(false);
            panelBarcodeTop.ResumeLayout(false);
            flowBarcodeBar.ResumeLayout(false);
            flowBarcodeBar.PerformLayout();
            panelCatalogSection.ResumeLayout(false);
            panelCatalogTop.ResumeLayout(false);
            flowCatalogBar.ResumeLayout(false);
            flowCatalogBar.PerformLayout();
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            ResumeLayout(false);
        }
    }
}
