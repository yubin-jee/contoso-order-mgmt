using System;
using System.Drawing;
using System.Windows.Forms;

namespace ContosoOrderMgmt
{
    /// <summary>
    /// Part add dialog
    /// TODO: add edit mode "when we have time"
    /// </summary>
    public class PartDialog : Form
    {
        private TextBox txtPartNumber, txtDescription, txtUnitPrice, txtQtyOnHand, txtReorderLevel, txtSupplier;
        private ComboBox cboCategory;
        private Button btnOK, btnCancel;

        public string PartNumber { get => txtPartNumber.Text; }
        public string Description { get => txtDescription.Text; }
        public string Category { get => cboCategory.SelectedItem?.ToString() ?? ""; }
        public decimal UnitPrice { get => decimal.TryParse(txtUnitPrice.Text, out var v) ? v : 0; }
        public int QtyOnHand { get => int.TryParse(txtQtyOnHand.Text, out var v) ? v : 0; }
        public int ReorderLevel { get => int.TryParse(txtReorderLevel.Text, out var v) ? v : 10; }
        public string Supplier { get => txtSupplier.Text; }

        public PartDialog()
        {
            this.Text = "Add Part";
            this.Size = new Size(400, 340);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            int y = 15;
            int labelX = 15;
            int inputX = 110;

            var lblPN = new Label { Text = "Part Number:", Location = new Point(labelX, y + 3), AutoSize = true };
            txtPartNumber = new TextBox { Location = new Point(inputX, y), Width = 150 };
            this.Controls.Add(lblPN);
            this.Controls.Add(txtPartNumber);
            y += 30;

            var lblDesc = new Label { Text = "Description:", Location = new Point(labelX, y + 3), AutoSize = true };
            txtDescription = new TextBox { Location = new Point(inputX, y), Width = 250 };
            this.Controls.Add(lblDesc);
            this.Controls.Add(txtDescription);
            y += 30;

            var lblCat = new Label { Text = "Category:", Location = new Point(labelX, y + 3), AutoSize = true };
            cboCategory = new ComboBox { Location = new Point(inputX, y), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cboCategory.Items.AddRange(new[] { "FASTENERS", "BEARINGS", "SEALS", "MOTORS", "PUMPS", "VALVES", "FILTERS", "BELTS", "CHAINS" });
            cboCategory.SelectedIndex = 0;
            this.Controls.Add(lblCat);
            this.Controls.Add(cboCategory);
            y += 30;

            var lblPrice = new Label { Text = "Unit Price:", Location = new Point(labelX, y + 3), AutoSize = true };
            txtUnitPrice = new TextBox { Location = new Point(inputX, y), Width = 100 };
            this.Controls.Add(lblPrice);
            this.Controls.Add(txtUnitPrice);
            y += 30;

            var lblQty = new Label { Text = "Qty On Hand:", Location = new Point(labelX, y + 3), AutoSize = true };
            txtQtyOnHand = new TextBox { Location = new Point(inputX, y), Width = 100 };
            this.Controls.Add(lblQty);
            this.Controls.Add(txtQtyOnHand);
            y += 30;

            var lblReorder = new Label { Text = "Reorder At:", Location = new Point(labelX, y + 3), AutoSize = true };
            txtReorderLevel = new TextBox { Location = new Point(inputX, y), Width = 100, Text = "10" };
            this.Controls.Add(lblReorder);
            this.Controls.Add(txtReorderLevel);
            y += 30;

            var lblSupp = new Label { Text = "Supplier:", Location = new Point(labelX, y + 3), AutoSize = true };
            txtSupplier = new TextBox { Location = new Point(inputX, y), Width = 250 };
            this.Controls.Add(lblSupp);
            this.Controls.Add(txtSupplier);
            y += 35;

            btnOK = new Button { Text = "Save", Location = new Point(190, y), Width = 80, DialogResult = DialogResult.OK };
            btnCancel = new Button { Text = "Cancel", Location = new Point(280, y), Width = 80, DialogResult = DialogResult.Cancel };

            btnOK.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtPartNumber.Text))
                {
                    MessageBox.Show("Part number is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.DialogResult = DialogResult.None;
                }
            };

            this.Controls.Add(btnOK);
            this.Controls.Add(btnCancel);
            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }
    }
}
