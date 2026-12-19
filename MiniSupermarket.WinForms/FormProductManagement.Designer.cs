#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    partial class FormProductManagement
    {
        private System.ComponentModel.IContainer? components = null;

        private FlowLayoutPanel panelTopFilter = null!;
        private Label lblSearch = null!;
        private TextBox txtSearchBarcode = null!;
        private Label lblFilterCat = null!;
        private ComboBox cboFilterCategory = null!;
        private Button btnSearch = null!;
        private Button btnLoad = null!;

        private TableLayoutPanel layoutBody = null!;
        private DataGridView dgvProducts = null!;
        private Panel panelDetail = null!;

        private Label lblDetailHeader = null!;
        private TextBox txtId = null!;
        private TextBox txtBarcode = null!;
        private TextBox txtProductName = null!;
        private NumericUpDown nudPrice = null!;
        private NumericUpDown nudStock = null!;
        private TextBox txtUnit = null!;
        private ComboBox cboCategory = null!;

        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;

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
            panelTopFilter = new FlowLayoutPanel();
            lblSearch = new Label();
            txtSearchBarcode = new TextBox();
            lblFilterCat = new Label();
            cboFilterCategory = new ComboBox();
            btnSearch = new Button();
            btnLoad = new Button();

            layoutBody = new TableLayoutPanel();
            dgvProducts = new DataGridView();
            panelDetail = new Panel();

            lblDetailHeader = new Label();
            txtId = new TextBox();
            txtBarcode = new TextBox();
            txtProductName = new TextBox();
            nudPrice = new NumericUpDown();
            nudStock = new NumericUpDown();
            txtUnit = new TextBox();
            cboCategory = new ComboBox();

            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();

            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            panelTopFilter.SuspendLayout();
            layoutBody.SuspendLayout();
            panelDetail.SuspendLayout();
            SuspendLayout();

            // ==================== TOP FILTER BAR ====================
            panelTopFilter.Dock = DockStyle.Top;
            panelTopFilter.Height = 64;
            panelTopFilter.BackColor = Color.White;
            panelTopFilter.FlowDirection = FlowDirection.LeftToRight;
            panelTopFilter.WrapContents = false;
            panelTopFilter.Padding = new Padding(14, 14, 14, 10);

            lblSearch.Text = "Mã vạch / Tên SP:";
            lblSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSearch.AutoSize = true;
            lblSearch.Margin = new Padding(0, 8, 8, 0);

            txtSearchBarcode.Name = "txtSearchBarcode";
            txtSearchBarcode.Size = new Size(210, 30);
            txtSearchBarcode.Margin = new Padding(0, 3, 18, 0);
            txtSearchBarcode.PlaceholderText = "Nhập mã vạch hoặc tên...";

            lblFilterCat.Text = "Nhóm hàng:";
            lblFilterCat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFilterCat.AutoSize = true;
            lblFilterCat.Margin = new Padding(0, 8, 8, 0);

            cboFilterCategory.Name = "cboFilterCategory";
            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterCategory.Size = new Size(220, 30);
            cboFilterCategory.Margin = new Padding(0, 3, 16, 0);

            btnSearch.Name = "btnSearch";
            btnSearch.Text = "Tìm kiếm";
            btnSearch.BackColor = Color.DarkOrange;
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.Size = new Size(98, 34);
            btnSearch.Margin = new Padding(0, 1, 10, 0);
            btnSearch.Click += btnSearch_Click;

            btnLoad.Name = "btnLoad";
            btnLoad.Text = "Tải lại";
            btnLoad.BackColor = Color.SlateGray;
            btnLoad.ForeColor = Color.White;
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.FlatAppearance.BorderSize = 0;
            btnLoad.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLoad.Cursor = Cursors.Hand;
            btnLoad.Size = new Size(88, 34);
            btnLoad.Margin = new Padding(0, 1, 0, 0);
            btnLoad.Click += btnLoad_Click;

            panelTopFilter.Controls.AddRange(new Control[]
            {
                lblSearch, txtSearchBarcode, lblFilterCat, cboFilterCategory, btnSearch, btnLoad
            });

            // ==================== BODY 68% / 32% ====================
            layoutBody.ColumnCount = 2;
            layoutBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 67F));
            layoutBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            layoutBody.RowCount = 1;
            layoutBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutBody.Dock = DockStyle.Fill;
            layoutBody.Padding = new Padding(14);
            layoutBody.BackColor = Color.FromArgb(244, 245, 247);

            // LEFT: DataGridView
            dgvProducts.Name = "dgvProducts";
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.BorderStyle = BorderStyle.FixedSingle;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.Margin = new Padding(0, 0, 10, 0);
            dgvProducts.CellClick += dgvProducts_CellClick;

            // RIGHT: Detail panel
            panelDetail.Dock = DockStyle.Fill;
            panelDetail.BackColor = Color.White;
            panelDetail.Padding = new Padding(16);
            panelDetail.AutoScroll = true;

            lblDetailHeader.Text = "CHI TIẾT SẢN PHẨM";
            lblDetailHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDetailHeader.ForeColor = Color.FromArgb(24, 30, 48);
            lblDetailHeader.Location = new Point(16, 14);
            lblDetailHeader.AutoSize = true;

            AddDetailLabel("Mã sản phẩm:", 16, 52);
            txtId.Name = "txtId";
            txtId.Location = new Point(16, 74);
            txtId.Size = new Size(280, 28);
            txtId.ReadOnly = true;

            AddDetailLabel("Mã vạch (Barcode):", 16, 110);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.Location = new Point(16, 132);
            txtBarcode.Size = new Size(280, 28);

            AddDetailLabel("Tên sản phẩm:", 16, 168);
            txtProductName.Name = "txtProductName";
            txtProductName.Location = new Point(16, 190);
            txtProductName.Size = new Size(280, 28);

            AddDetailLabel("Giá bán (VNĐ):", 16, 226);
            nudPrice.Name = "nudPrice";
            nudPrice.Location = new Point(16, 248);
            nudPrice.Size = new Size(135, 28);
            nudPrice.Maximum = 100000000;
            nudPrice.Increment = 1000;
            nudPrice.ThousandsSeparator = true;

            AddDetailLabel("Tồn kho:", 162, 226);
            nudStock.Name = "nudStock";
            nudStock.Location = new Point(162, 248);
            nudStock.Size = new Size(134, 28);
            nudStock.Maximum = 1000000;

            AddDetailLabel("Đơn vị tính:", 16, 284);
            txtUnit.Name = "txtUnit";
            txtUnit.Location = new Point(16, 306);
            txtUnit.Size = new Size(280, 28);
            txtUnit.Text = "Gói";

            AddDetailLabel("Nhóm hàng (Danh mục):", 16, 342);
            cboCategory.Name = "cboCategory";
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Location = new Point(16, 364);
            cboCategory.Size = new Size(280, 28);

            ConfigureActionButton(btnAdd, "btnAdd", "Thêm mới", 16, 412, Color.SeaGreen);
            btnAdd.Click += btnAdd_Click;

            ConfigureActionButton(btnUpdate, "btnUpdate", "Cập nhật", 162, 412, Color.DodgerBlue);
            btnUpdate.Click += btnUpdate_Click;

            ConfigureActionButton(btnDelete, "btnDelete", "Xóa SP", 16, 458, Color.IndianRed);
            btnDelete.Click += btnDelete_Click;

            ConfigureActionButton(btnClear, "btnClear", "Làm mới ô", 162, 458, Color.SlateGray);
            btnClear.Click += (_, _) => ClearInputs();

            panelDetail.Controls.AddRange(new Control[]
            {
                lblDetailHeader, txtId, txtBarcode, txtProductName,
                nudPrice, nudStock, txtUnit, cboCategory,
                btnAdd, btnUpdate, btnDelete, btnClear
            });

            layoutBody.Controls.Add(dgvProducts, 0, 0);
            layoutBody.Controls.Add(panelDetail, 1, 0);

            // ==================== FormProductManagement ====================
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1050, 620);
            Font = new Font("Segoe UI", 10F);
            Name = "FormProductManagement";
            Text = "Quản lý Sản phẩm & Kho hàng";
            Controls.Add(layoutBody);
            Controls.Add(panelTopFilter);
            Load += FormProductManagement_Load;

            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            panelTopFilter.ResumeLayout(false);
            panelTopFilter.PerformLayout();
            layoutBody.ResumeLayout(false);
            panelDetail.ResumeLayout(false);
            panelDetail.PerformLayout();
            ResumeLayout(false);
        }

        private void AddDetailLabel(string text, int x, int y)
        {
            var lbl = new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85)
            };
            panelDetail.Controls.Add(lbl);
        }

        private static void ConfigureActionButton(Button btn, string name, string text, int x, int y, Color color)
        {
            btn.Name = name;
            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(134, 36);
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }
    }
}
