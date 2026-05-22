using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ContosoOrderMgmt
{
    /// <summary>
    /// New Order dialog
    /// Dave hacked this together in a weekend, it's not pretty but it works
    /// BUG: if you add the same part twice it creates duplicate lines
    ///      instead of updating the quantity. "Feature, not a bug" - Dave
    /// </summary>
    public class NewOrderDialog : Form
    {
        private ComboBox cboCustomer;
        private ComboBox cboPart;
        private TextBox txtQty, txtNotes;
        private Button btnAddLine, btnRemoveLine, btnSave, btnCancel;
        private DataGridView dgvLines;
        private Label lblTotal;
        private DataTable linesTable;

        private DataTable customerData;
        private DataTable partData;

        public NewOrderDialog()
        {
            this.Text = "Create New Order";
            this.Size = new Size(650, 520);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            // Customer selection
            var lblCust = new Label { Text = "Customer:", Location = new Point(15, 18), AutoSize = true };
            cboCustomer = new ComboBox { Location = new Point(90, 15), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(lblCust);
            this.Controls.Add(cboCustomer);

            // Part selection
            var lblPart = new Label { Text = "Part:", Location = new Point(15, 53), AutoSize = true };
            cboPart = new ComboBox { Location = new Point(90, 50), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            var lblQty = new Label { Text = "Qty:", Location = new Point(350, 53), AutoSize = true };
            txtQty = new TextBox { Location = new Point(380, 50), Width = 60, Text = "1" };
            btnAddLine = new Button { Text = "Add", Location = new Point(450, 49), Width = 60 };
            btnAddLine.Click += (s, e) => AddLineItem();
            this.Controls.AddRange(new Control[] { lblPart, cboPart, lblQty, txtQty, btnAddLine });

            // Order lines grid
            linesTable = new DataTable();
            linesTable.Columns.Add("PartId", typeof(int));
            linesTable.Columns.Add("PartNumber", typeof(string));
            linesTable.Columns.Add("Description", typeof(string));
            linesTable.Columns.Add("Qty", typeof(int));
            linesTable.Columns.Add("UnitPrice", typeof(decimal));
            linesTable.Columns.Add("LineTotal", typeof(decimal));

            dgvLines = new DataGridView
            {
                Location = new Point(15, 85),
                Size = new Size(600, 250),
                DataSource = linesTable,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                RowHeadersVisible = false
            };
            this.Controls.Add(dgvLines);

            btnRemoveLine = new Button { Text = "Remove Selected", Location = new Point(15, 340), Width = 120 };
            btnRemoveLine.Click += (s, e) => RemoveLineItem();
            this.Controls.Add(btnRemoveLine);

            lblTotal = new Label { Text = "Total: $0.00", Location = new Point(400, 343),
                Font = new Font("Segoe UI", 12, FontStyle.Bold), AutoSize = true };
            this.Controls.Add(lblTotal);

            // Notes
            var lblNotes = new Label { Text = "Notes:", Location = new Point(15, 375), AutoSize = true };
            txtNotes = new TextBox { Location = new Point(70, 372), Width = 545, Height = 40, Multiline = true };
            this.Controls.Add(lblNotes);
            this.Controls.Add(txtNotes);

            // Buttons
            btnSave = new Button { Text = "Create Order", Location = new Point(420, 420), Width = 100 };
            btnSave.Click += (s, e) => SaveOrder();
            btnCancel = new Button { Text = "Cancel", Location = new Point(530, 420), Width = 80, DialogResult = DialogResult.Cancel };
            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);
            this.CancelButton = btnCancel;

            LoadComboData();
        }

        private void LoadComboData()
        {
            customerData = Database.GetAllCustomers();
            foreach (DataRow row in customerData.Rows)
            {
                cboCustomer.Items.Add(row["customer_id"] + " - " + row["company_name"]);
            }
            if (cboCustomer.Items.Count > 0) cboCustomer.SelectedIndex = 0;

            partData = Database.GetAllParts();
            foreach (DataRow row in partData.Rows)
            {
                cboPart.Items.Add(row["part_id"] + " - " + row["part_number"] + " - " + row["description"]
                    + " ($" + Convert.ToDecimal(row["unit_price"]).ToString("F2") + ")");
            }
            if (cboPart.Items.Count > 0) cboPart.SelectedIndex = 0;
        }

        private void AddLineItem()
        {
            if (cboPart.SelectedIndex < 0) return;
            if (!int.TryParse(txtQty.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Please enter a valid quantity.", "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var partRow = partData.Rows[cboPart.SelectedIndex];
            int partId = Convert.ToInt32(partRow["part_id"]);
            string partNum = partRow["part_number"].ToString();
            string desc = partRow["description"].ToString();
            decimal price = Convert.ToDecimal(partRow["unit_price"]);
            decimal lineTotal = qty * price;

            linesTable.Rows.Add(partId, partNum, desc, qty, price, lineTotal);
            UpdateTotal();
        }

        private void RemoveLineItem()
        {
            if (dgvLines.SelectedRows.Count == 0) return;
            int idx = dgvLines.SelectedRows[0].Index;
            if (idx >= 0 && idx < linesTable.Rows.Count)
            {
                linesTable.Rows.RemoveAt(idx);
                UpdateTotal();
            }
        }

        private void UpdateTotal()
        {
            decimal total = 0;
            foreach (DataRow row in linesTable.Rows)
            {
                total += Convert.ToDecimal(row["LineTotal"]);
            }
            lblTotal.Text = "Total: " + total.ToString("C2");
        }

        private void SaveOrder()
        {
            if (cboCustomer.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a customer.", "No Customer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (linesTable.Rows.Count == 0)
            {
                MessageBox.Show("Please add at least one item.", "No Items", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int customerId = Convert.ToInt32(customerData.Rows[cboCustomer.SelectedIndex]["customer_id"]);
            string notes = txtNotes.Text;

            int orderId = Database.CreateOrder(customerId, notes);

            foreach (DataRow row in linesTable.Rows)
            {
                int partId = Convert.ToInt32(row["PartId"]);
                int qty = Convert.ToInt32(row["Qty"]);
                decimal price = Convert.ToDecimal(row["UnitPrice"]);
                Database.AddOrderDetail(orderId, partId, qty, price);
            }

            MessageBox.Show("Order #" + orderId + " created successfully!", "Order Created",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
