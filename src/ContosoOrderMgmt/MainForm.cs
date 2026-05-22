using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ContosoOrderMgmt
{
    /// <summary>
    /// Main application form - everything in one place
    /// Jim built this in 2018. It works, don't touch it.
    /// NOTE: Yes this is a god class. We'll refactor "someday."
    /// </summary>
    public class MainForm : Form
    {
        // controls - all public because Jim didn't believe in encapsulation
        public TabControl tabControl;
        public StatusStrip statusBar;
        public ToolStripStatusLabel statusLabel;
        public ToolStripStatusLabel clockLabel;
        public Timer clockTimer;

        // Dashboard tab
        public Label lblCustomerCount, lblOrderCount, lblRevenue, lblLowStock;
        public Label lblCustomerVal, lblOrderVal, lblRevenueVal, lblLowStockVal;
        public DataGridView dgvLowStockDash;
        public DataGridView dgvRecentOrders;

        // Customers tab
        public DataGridView dgvCustomers;
        public TextBox txtCustSearch;
        public Button btnCustSearch, btnCustAdd, btnCustEdit, btnCustRefresh;

        // Inventory tab
        public DataGridView dgvParts;
        public TextBox txtPartSearch;
        public Button btnPartSearch, btnPartAdd, btnPartRefresh;
        public Label lblPartFilter;
        public ComboBox cboPartCategory;

        // Orders tab
        public DataGridView dgvOrders;
        public DataGridView dgvOrderDetails;
        public Button btnNewOrder, btnOrderRefresh;
        public ComboBox cboOrderStatus;
        public Label lblOrderFilter;

        // Reports tab
        public DataGridView dgvReport;
        public ComboBox cboReportType;
        public Button btnRunReport, btnExportReport;
        public Label lblReportType;

        public MainForm()
        {
            InitializeComponents();
            LoadDashboard();
        }

        private void InitializeComponents()
        {
            this.Text = "Contoso Parts Unlimited - Order Management System v2.1";
            this.Size = new Size(1100, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(900, 600);

            // Menu strip
            var menuStrip = new MenuStrip();
            var fileMenu = new ToolStripMenuItem("&File");
            fileMenu.DropDownItems.Add("&Refresh All", null, (s, e) => RefreshAll());
            fileMenu.DropDownItems.Add(new ToolStripSeparator());
            fileMenu.DropDownItems.Add("E&xit", null, (s, e) => this.Close());
            var helpMenu = new ToolStripMenuItem("&Help");
            helpMenu.DropDownItems.Add("&About", null, (s, e) =>
                MessageBox.Show("Contoso Parts Unlimited\nOrder Management System v2.1\n\n" +
                    "Built by Jim (IT Dept) - 2018\nMaintained by Dave - 2023\n\n" +
                    "WARNING: Do not click buttons too fast.\nThe database doesn't like it.",
                    "About", MessageBoxButtons.OK, MessageBoxIcon.Information));
            menuStrip.Items.Add(fileMenu);
            menuStrip.Items.Add(helpMenu);
            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);

            // Tab control
            tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;

            // === DASHBOARD TAB ===
            var dashTab = new TabPage("Dashboard");
            BuildDashboardTab(dashTab);
            tabControl.TabPages.Add(dashTab);

            // === CUSTOMERS TAB ===
            var custTab = new TabPage("Customers");
            BuildCustomersTab(custTab);
            tabControl.TabPages.Add(custTab);

            // === INVENTORY TAB ===
            var invTab = new TabPage("Inventory");
            BuildInventoryTab(invTab);
            tabControl.TabPages.Add(invTab);

            // === ORDERS TAB ===
            var orderTab = new TabPage("Orders");
            BuildOrdersTab(orderTab);
            tabControl.TabPages.Add(orderTab);

            // === REPORTS TAB ===
            var reportTab = new TabPage("Reports");
            BuildReportsTab(reportTab);
            tabControl.TabPages.Add(reportTab);

            tabControl.SelectedIndexChanged += (s, e) => OnTabChanged();

            this.Controls.Add(tabControl);

            // Status bar
            statusBar = new StatusStrip();
            statusLabel = new ToolStripStatusLabel("Ready");
            statusLabel.Spring = true;
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            clockLabel = new ToolStripStatusLabel(DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss tt"));
            statusBar.Items.Add(statusLabel);
            statusBar.Items.Add(clockLabel);
            this.Controls.Add(statusBar);

            // Clock timer
            clockTimer = new Timer();
            clockTimer.Interval = 1000;
            clockTimer.Tick += (s, e) => clockLabel.Text = DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss tt");
            clockTimer.Start();
        }

        #region Dashboard Tab

        private void BuildDashboardTab(TabPage tab)
        {
            var headerPanel = new Panel { Dock = DockStyle.Top, Height = 120, Padding = new Padding(10) };

            // stat cards
            var pnlStats = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 2,
                CellBorderStyle = TableLayoutPanelCellBorderStyle.Single
            };
            pnlStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            pnlStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            pnlStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            pnlStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

            lblCustomerCount = new Label { Text = "CUSTOMERS", Font = new Font("Segoe UI", 10, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomCenter, ForeColor = Color.Gray };
            lblCustomerVal = new Label { Text = "0", Font = new Font("Segoe UI", 24, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.TopCenter, ForeColor = Color.SteelBlue };
            lblOrderCount = new Label { Text = "ACTIVE ORDERS", Font = new Font("Segoe UI", 10, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomCenter, ForeColor = Color.Gray };
            lblOrderVal = new Label { Text = "0", Font = new Font("Segoe UI", 24, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.TopCenter, ForeColor = Color.DarkOrange };
            lblRevenue = new Label { Text = "TOTAL REVENUE", Font = new Font("Segoe UI", 10, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomCenter, ForeColor = Color.Gray };
            lblRevenueVal = new Label { Text = "$0", Font = new Font("Segoe UI", 24, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.TopCenter, ForeColor = Color.Green };
            lblLowStock = new Label { Text = "LOW STOCK ALERTS", Font = new Font("Segoe UI", 10, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomCenter, ForeColor = Color.Gray };
            lblLowStockVal = new Label { Text = "0", Font = new Font("Segoe UI", 24, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.TopCenter, ForeColor = Color.Red };

            pnlStats.Controls.Add(lblCustomerCount, 0, 0);
            pnlStats.Controls.Add(lblCustomerVal, 0, 1);
            pnlStats.Controls.Add(lblOrderCount, 1, 0);
            pnlStats.Controls.Add(lblOrderVal, 1, 1);
            pnlStats.Controls.Add(lblRevenue, 2, 0);
            pnlStats.Controls.Add(lblRevenueVal, 2, 1);
            pnlStats.Controls.Add(lblLowStock, 3, 0);
            pnlStats.Controls.Add(lblLowStockVal, 3, 1);

            headerPanel.Controls.Add(pnlStats);
            tab.Controls.Add(headerPanel);

            // split panel for low stock and recent orders
            var splitContainer = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Vertical, SplitterDistance = 400 };

            // Low stock grid
            var lowStockPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(5) };
            var lblLowStockHeader = new Label { Text = "Low Stock Items", Font = new Font("Segoe UI", 11, FontStyle.Bold), Dock = DockStyle.Top, Height = 25 };
            dgvLowStockDash = CreateGrid();
            dgvLowStockDash.Dock = DockStyle.Fill;
            lowStockPanel.Controls.Add(dgvLowStockDash);
            lowStockPanel.Controls.Add(lblLowStockHeader);
            splitContainer.Panel1.Controls.Add(lowStockPanel);

            // Recent orders grid
            var recentPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(5) };
            var lblRecentHeader = new Label { Text = "Recent Orders", Font = new Font("Segoe UI", 11, FontStyle.Bold), Dock = DockStyle.Top, Height = 25 };
            dgvRecentOrders = CreateGrid();
            dgvRecentOrders.Dock = DockStyle.Fill;
            recentPanel.Controls.Add(dgvRecentOrders);
            recentPanel.Controls.Add(lblRecentHeader);
            splitContainer.Panel2.Controls.Add(recentPanel);

            tab.Controls.Add(splitContainer);
        }

        private void LoadDashboard()
        {
            try
            {
                lblCustomerVal.Text = Database.GetCustomerCount().ToString();
                lblOrderVal.Text = Database.GetActiveOrderCount().ToString();
                lblRevenueVal.Text = Database.GetTotalRevenue().ToString("C0");
                lblLowStockVal.Text = Database.GetLowStockCount().ToString();

                dgvLowStockDash.DataSource = Database.GetLowStockParts();
                dgvRecentOrders.DataSource = Database.GetAllOrders();

                Globals.LastRefresh = DateTime.Now;
                statusLabel.Text = "Dashboard loaded at " + DateTime.Now.ToString("hh:mm:ss tt");
            }
            catch (Exception ex)
            {
                statusLabel.Text = "Error loading dashboard: " + ex.Message;
            }
        }

        #endregion

        #region Customers Tab

        private void BuildCustomersTab(TabPage tab)
        {
            var toolPanel = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(5) };

            txtCustSearch = new TextBox { Width = 200, Location = new Point(5, 8) };
            txtCustSearch.PlaceholderText = "Search customers...";
            txtCustSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) SearchCustomers(); };

            btnCustSearch = new Button { Text = "Search", Location = new Point(210, 7), Width = 70 };
            btnCustSearch.Click += (s, e) => SearchCustomers();

            btnCustAdd = new Button { Text = "Add New", Location = new Point(290, 7), Width = 80 };
            btnCustAdd.Click += (s, e) => AddCustomer();

            btnCustEdit = new Button { Text = "Edit", Location = new Point(375, 7), Width = 60 };
            btnCustEdit.Click += (s, e) => EditCustomer();

            btnCustRefresh = new Button { Text = "Refresh", Location = new Point(440, 7), Width = 70 };
            btnCustRefresh.Click += (s, e) => LoadCustomers();

            toolPanel.Controls.AddRange(new Control[] { txtCustSearch, btnCustSearch, btnCustAdd, btnCustEdit, btnCustRefresh });

            dgvCustomers = CreateGrid();
            dgvCustomers.Dock = DockStyle.Fill;
            dgvCustomers.CellDoubleClick += (s, e) => EditCustomer();

            tab.Controls.Add(dgvCustomers);
            tab.Controls.Add(toolPanel);
        }

        private void LoadCustomers()
        {
            dgvCustomers.DataSource = Database.GetAllCustomers();
            statusLabel.Text = "Loaded " + dgvCustomers.Rows.Count + " customers";
        }

        private void SearchCustomers()
        {
            string search = txtCustSearch.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                LoadCustomers();
                return;
            }
            dgvCustomers.DataSource = Database.SearchCustomers(search);
            statusLabel.Text = "Found " + dgvCustomers.Rows.Count + " customers matching '" + search + "'";
        }

        private void AddCustomer()
        {
            var dlg = new CustomerDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                Database.AddCustomer(dlg.CompanyName, dlg.ContactName, dlg.Phone,
                    dlg.Email, dlg.Address, dlg.City, dlg.State, dlg.Zip);
                LoadCustomers();
                statusLabel.Text = "Customer added: " + dlg.CompanyName;
            }
        }

        private void EditCustomer()
        {
            if (dgvCustomers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a customer to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvCustomers.SelectedRows[0];
            int id = Convert.ToInt32(row.Cells["customer_id"].Value);
            var custRow = Database.GetCustomer(id);
            if (custRow == null) return;

            var dlg = new CustomerDialog();
            dlg.CompanyName = custRow["company_name"].ToString();
            dlg.ContactName = custRow["contact_name"].ToString();
            dlg.Phone = custRow["phone"].ToString();
            dlg.Email = custRow["email"].ToString();
            dlg.Address = custRow["address"].ToString();
            dlg.City = custRow["city"].ToString();
            dlg.State = custRow["state"].ToString();
            dlg.Zip = custRow["zip_code"].ToString();
            dlg.Text = "Edit Customer";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                Database.UpdateCustomer(id, dlg.CompanyName, dlg.ContactName, dlg.Phone,
                    dlg.Email, dlg.Address, dlg.City, dlg.State, dlg.Zip);
                LoadCustomers();
                statusLabel.Text = "Customer updated: " + dlg.CompanyName;
            }
        }

        #endregion

        #region Inventory Tab

        private void BuildInventoryTab(TabPage tab)
        {
            var toolPanel = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(5) };

            txtPartSearch = new TextBox { Width = 200, Location = new Point(5, 8) };
            txtPartSearch.PlaceholderText = "Search parts...";
            txtPartSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) SearchParts(); };

            btnPartSearch = new Button { Text = "Search", Location = new Point(210, 7), Width = 70 };
            btnPartSearch.Click += (s, e) => SearchParts();

            lblPartFilter = new Label { Text = "Category:", Location = new Point(295, 11), AutoSize = true };
            cboPartCategory = new ComboBox { Location = new Point(355, 7), Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
            cboPartCategory.Items.AddRange(new[] { "(All)", "FASTENERS", "BEARINGS", "SEALS", "MOTORS", "PUMPS", "VALVES", "FILTERS", "BELTS", "CHAINS" });
            cboPartCategory.SelectedIndex = 0;
            cboPartCategory.SelectedIndexChanged += (s, e) => FilterParts();

            btnPartAdd = new Button { Text = "Add Part", Location = new Point(500, 7), Width = 80 };
            btnPartAdd.Click += (s, e) => AddPart();

            btnPartRefresh = new Button { Text = "Refresh", Location = new Point(585, 7), Width = 70 };
            btnPartRefresh.Click += (s, e) => LoadParts();

            toolPanel.Controls.AddRange(new Control[] { txtPartSearch, btnPartSearch, lblPartFilter, cboPartCategory, btnPartAdd, btnPartRefresh });

            dgvParts = CreateGrid();
            dgvParts.Dock = DockStyle.Fill;

            tab.Controls.Add(dgvParts);
            tab.Controls.Add(toolPanel);
        }

        private void LoadParts()
        {
            dgvParts.DataSource = Database.GetAllParts();
            statusLabel.Text = "Loaded " + dgvParts.Rows.Count + " parts";
        }

        private void SearchParts()
        {
            string search = txtPartSearch.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                LoadParts();
                return;
            }
            dgvParts.DataSource = Database.SearchParts(search);
            statusLabel.Text = "Found " + dgvParts.Rows.Count + " parts matching '" + search + "'";
        }

        private void FilterParts()
        {
            string cat = cboPartCategory.SelectedItem?.ToString();
            if (cat == "(All)" || string.IsNullOrEmpty(cat))
            {
                LoadParts();
                return;
            }
            dgvParts.DataSource = Database.Query("SELECT * FROM Parts WHERE is_active = 1 AND category = '" + cat + "' ORDER BY part_number");
            statusLabel.Text = "Showing " + dgvParts.Rows.Count + " parts in " + cat;
        }

        private void AddPart()
        {
            var dlg = new PartDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                Database.AddPart(dlg.PartNumber, dlg.Description, dlg.Category,
                    dlg.UnitPrice, dlg.QtyOnHand, dlg.ReorderLevel, dlg.Supplier);
                LoadParts();
                statusLabel.Text = "Part added: " + dlg.PartNumber;
            }
        }

        #endregion

        #region Orders Tab

        private void BuildOrdersTab(TabPage tab)
        {
            var toolPanel = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(5) };

            lblOrderFilter = new Label { Text = "Status:", Location = new Point(5, 11), AutoSize = true };
            cboOrderStatus = new ComboBox { Location = new Point(55, 7), Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
            cboOrderStatus.Items.AddRange(new[] { "(All)", "PENDING", "PROCESSING", "SHIPPED", "DELIVERED", "CANCELLED" });
            cboOrderStatus.SelectedIndex = 0;
            cboOrderStatus.SelectedIndexChanged += (s, e) => FilterOrders();

            btnNewOrder = new Button { Text = "New Order", Location = new Point(200, 7), Width = 90 };
            btnNewOrder.Click += (s, e) => CreateNewOrder();

            btnOrderRefresh = new Button { Text = "Refresh", Location = new Point(295, 7), Width = 70 };
            btnOrderRefresh.Click += (s, e) => LoadOrders();

            toolPanel.Controls.AddRange(new Control[] { lblOrderFilter, cboOrderStatus, btnNewOrder, btnOrderRefresh });

            // split for order list and details
            var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 300 };

            dgvOrders = CreateGrid();
            dgvOrders.Dock = DockStyle.Fill;
            dgvOrders.SelectionChanged += (s, e) => LoadOrderDetails();
            split.Panel1.Controls.Add(dgvOrders);

            var detailPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(5) };
            var lblDetails = new Label { Text = "Order Details", Font = new Font("Segoe UI", 10, FontStyle.Bold), Dock = DockStyle.Top, Height = 22 };
            dgvOrderDetails = CreateGrid();
            dgvOrderDetails.Dock = DockStyle.Fill;
            detailPanel.Controls.Add(dgvOrderDetails);
            detailPanel.Controls.Add(lblDetails);
            split.Panel2.Controls.Add(detailPanel);

            tab.Controls.Add(split);
            tab.Controls.Add(toolPanel);
        }

        private void LoadOrders()
        {
            dgvOrders.DataSource = Database.GetAllOrders();
            statusLabel.Text = "Loaded " + dgvOrders.Rows.Count + " orders";
        }

        private void FilterOrders()
        {
            string status = cboOrderStatus.SelectedItem?.ToString();
            if (status == "(All)" || string.IsNullOrEmpty(status))
            {
                LoadOrders();
                return;
            }
            dgvOrders.DataSource = Database.Query(
                "SELECT o.*, c.company_name FROM Orders o LEFT JOIN Customers c ON o.customer_id = c.customer_id WHERE o.status = '" + status + "' ORDER BY o.order_date DESC");
            statusLabel.Text = "Showing " + dgvOrders.Rows.Count + " " + status + " orders";
        }

        private void LoadOrderDetails()
        {
            if (dgvOrders.SelectedRows.Count == 0) return;
            try
            {
                int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["order_id"].Value);
                dgvOrderDetails.DataSource = Database.GetOrderDetails(orderId);
            }
            catch { }
        }

        private void CreateNewOrder()
        {
            var dlg = new NewOrderDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                LoadOrders();
                statusLabel.Text = "Order #" + Globals.LastOrderId + " created";
            }
        }

        #endregion

        #region Reports Tab

        private void BuildReportsTab(TabPage tab)
        {
            var toolPanel = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(5) };

            lblReportType = new Label { Text = "Report:", Location = new Point(5, 11), AutoSize = true };
            cboReportType = new ComboBox { Location = new Point(60, 7), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cboReportType.Items.AddRange(new[] { "Sales Summary", "Inventory Report", "Order Status", "Monthly Revenue" });
            cboReportType.SelectedIndex = 0;

            btnRunReport = new Button { Text = "Run Report", Location = new Point(270, 7), Width = 90 };
            btnRunReport.Click += (s, e) => RunReport();

            btnExportReport = new Button { Text = "Export CSV", Location = new Point(365, 7), Width = 90 };
            btnExportReport.Click += (s, e) => ExportReport();

            toolPanel.Controls.AddRange(new Control[] { lblReportType, cboReportType, btnRunReport, btnExportReport });

            dgvReport = CreateGrid();
            dgvReport.Dock = DockStyle.Fill;

            tab.Controls.Add(dgvReport);
            tab.Controls.Add(toolPanel);
        }

        private void RunReport()
        {
            string reportType = cboReportType.SelectedItem?.ToString();
            DataTable data = null;

            switch (reportType)
            {
                case "Sales Summary":
                    data = Database.GetSalesSummary();
                    break;
                case "Inventory Report":
                    data = Database.GetInventoryReport();
                    break;
                case "Order Status":
                    data = Database.GetOrderStatusReport();
                    break;
                case "Monthly Revenue":
                    data = Database.GetMonthlyRevenue();
                    break;
            }

            dgvReport.DataSource = data;
            statusLabel.Text = reportType + " - " + (data?.Rows.Count ?? 0) + " rows";
        }

        private void ExportReport()
        {
            if (dgvReport.DataSource == null)
            {
                MessageBox.Show("Please run a report first.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var sfd = new SaveFileDialog { Filter = "CSV files|*.csv", DefaultExt = "csv" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var dt = (DataTable)dgvReport.DataSource;
                    using (var writer = new System.IO.StreamWriter(sfd.FileName))
                    {
                        // headers
                        for (int i = 0; i < dt.Columns.Count; i++)
                        {
                            writer.Write(dt.Columns[i].ColumnName);
                            if (i < dt.Columns.Count - 1) writer.Write(",");
                        }
                        writer.WriteLine();

                        // rows
                        foreach (DataRow row in dt.Rows)
                        {
                            for (int i = 0; i < dt.Columns.Count; i++)
                            {
                                writer.Write(row[i].ToString().Replace(",", ";"));
                                if (i < dt.Columns.Count - 1) writer.Write(",");
                            }
                            writer.WriteLine();
                        }
                    }
                    statusLabel.Text = "Report exported to " + sfd.FileName;
                    MessageBox.Show("Report exported successfully!", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Export failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region Helpers

        private void OnTabChanged()
        {
            switch (tabControl.SelectedIndex)
            {
                case 0: LoadDashboard(); break;
                case 1: LoadCustomers(); break;
                case 2: LoadParts(); break;
                case 3: LoadOrders(); break;
            }
        }

        private void RefreshAll()
        {
            LoadDashboard();
            statusLabel.Text = "All data refreshed";
        }

        private DataGridView CreateGrid()
        {
            var dgv = new DataGridView
            {
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.AliceBlue },
                Font = new Font("Segoe UI", 9)
            };
            return dgv;
        }

        #endregion
    }
}
