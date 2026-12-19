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
        private Panel panelBarcodeTop = null!;
        private Label lblBarcodePrompt = null!;
        private TextBox txtBarcode = null!;
        private Button btnAddBarcode = null!;
        private Button btnRemoveSelected = null!;
        private DataGridView dgvCart = null!;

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
            panelBarcodeTop = new Panel();
            lblBarcodePrompt = new Label();
            txtBarcode = new TextBox();
            btnAddBarcode = new Button();
            btnRemoveSelected = new Button();
            dgvCart = new DataGridView();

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
            layoutRoot.SuspendLayout();
            panelLeft.SuspendLayout();
            panelBarcodeTop.SuspendLayout();
            panelRight.SuspendLayout();
            SuspendLayout();

            // ==================== Root 65% / 35% Split ====================
            layoutRoot.ColumnCount = 2;
            layoutRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            layoutRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            layoutRoot.RowCount = 1;
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutRoot.Dock = DockStyle.Fill;
            layoutRoot.Padding = new Padding(14);
            layoutRoot.BackColor = Color.FromArgb(244, 245, 247);

            // ==================== LEFT PANEL (65%): Barcode + Cart ====================
            panelLeft.Dock = DockStyle.Fill;
            panelLeft.BackColor = Color.White;
            panelLeft.Padding = new Padding(14);
            panelLeft.Margin = new Padding(0, 0, 10, 0);

            lblBarcodePrompt.Text = "Quét hoặc nhập mã vạch (VD: 8936011110011) rồi nhấn Enter:";
            lblBarcodePrompt.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblBarcodePrompt.ForeColor = Color.FromArgb(30, 41, 59);
            lblBarcodePrompt.Location = new Point(0, 4);
            lblBarcodePrompt.AutoSize = true;

            txtBarcode.Name = "txtBarcode";
            txtBarcode.Font = new Font("Segoe UI", 12F);
            txtBarcode.Location = new Point(0, 30);
            txtBarcode.Size = new Size(340, 32);
            txtBarcode.PlaceholderText = "Nhập mã vạch sản phẩm...";
            txtBarcode.KeyDown += txtBarcode_KeyDown;

            btnAddBarcode.Name = "btnAddBarcode";
            btnAddBarcode.Text = "+ Thêm SP";
            btnAddBarcode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddBarcode.BackColor = Color.FromArgb(37, 99, 235);
            btnAddBarcode.ForeColor = Color.White;
            btnAddBarcode.FlatStyle = FlatStyle.Flat;
            btnAddBarcode.FlatAppearance.BorderSize = 0;
            btnAddBarcode.Cursor = Cursors.Hand;
            btnAddBarcode.Location = new Point(350, 29);
            btnAddBarcode.Size = new Size(105, 34);
            btnAddBarcode.Click += btnAddBarcode_Click;

            btnRemoveSelected.Name = "btnRemoveSelected";
            btnRemoveSelected.Text = "Xóa dòng";
            btnRemoveSelected.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRemoveSelected.BackColor = Color.FromArgb(100, 116, 139);
            btnRemoveSelected.ForeColor = Color.White;
            btnRemoveSelected.FlatStyle = FlatStyle.Flat;
            btnRemoveSelected.FlatAppearance.BorderSize = 0;
            btnRemoveSelected.Cursor = Cursors.Hand;
            btnRemoveSelected.Location = new Point(465, 29);
            btnRemoveSelected.Size = new Size(100, 34);
            btnRemoveSelected.Click += btnRemoveSelected_Click;

            panelBarcodeTop.Dock = DockStyle.Top;
            panelBarcodeTop.Height = 76;
            panelBarcodeTop.Controls.Add(lblBarcodePrompt);
            panelBarcodeTop.Controls.Add(txtBarcode);
            panelBarcodeTop.Controls.Add(btnAddBarcode);
            panelBarcodeTop.Controls.Add(btnRemoveSelected);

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
            dgvCart.Font = new Font("Segoe UI", 10F);
            dgvCart.RowTemplate.Height = 32;

            panelLeft.Controls.Add(dgvCart);
            panelLeft.Controls.Add(panelBarcodeTop);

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
            ClientSize = new Size(1050, 620);
            Font = new Font("Segoe UI", 10F);
            KeyPreview = true;
            Name = "FormPOS";
            Text = "Bán hàng Quầy POS";
            Controls.Add(layoutRoot);
            KeyDown += FormPOS_KeyDown;

            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            layoutRoot.ResumeLayout(false);
            panelLeft.ResumeLayout(false);
            panelBarcodeTop.ResumeLayout(false);
            panelBarcodeTop.PerformLayout();
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            ResumeLayout(false);
        }
    }
}
