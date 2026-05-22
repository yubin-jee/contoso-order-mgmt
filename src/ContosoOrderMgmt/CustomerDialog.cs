using System;
using System.Drawing;
using System.Windows.Forms;

namespace ContosoOrderMgmt
{
    /// <summary>
    /// Customer add/edit dialog
    /// NOTE: no validation because "customers know their own info" - Jim
    /// </summary>
    public class CustomerDialog : Form
    {
        private TextBox txtCompany, txtContact, txtPhone, txtEmail, txtAddress, txtCity, txtState, txtZip;
        private Button btnOK, btnCancel;

        public new string CompanyName { get => txtCompany.Text; set => txtCompany.Text = value; }
        public string ContactName { get => txtContact.Text; set => txtContact.Text = value; }
        public string Phone { get => txtPhone.Text; set => txtPhone.Text = value; }
        public string Email { get => txtEmail.Text; set => txtEmail.Text = value; }
        public string Address { get => txtAddress.Text; set => txtAddress.Text = value; }
        public string City { get => txtCity.Text; set => txtCity.Text = value; }
        public string State { get => txtState.Text; set => txtState.Text = value; }
        public string Zip { get => txtZip.Text; set => txtZip.Text = value; }

        public CustomerDialog()
        {
            this.Text = "Add Customer";
            this.Size = new Size(400, 360);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            int y = 15;
            int labelX = 15;
            int inputX = 110;
            int inputW = 250;

            AddField(ref y, labelX, inputX, inputW, "Company:", out txtCompany);
            AddField(ref y, labelX, inputX, inputW, "Contact:", out txtContact);
            AddField(ref y, labelX, inputX, inputW, "Phone:", out txtPhone);
            AddField(ref y, labelX, inputX, inputW, "Email:", out txtEmail);
            AddField(ref y, labelX, inputX, inputW, "Address:", out txtAddress);
            AddField(ref y, labelX, inputX, inputW, "City:", out txtCity);

            // state and zip on same row
            var lblState = new Label { Text = "State:", Location = new Point(labelX, y + 3), AutoSize = true };
            txtState = new TextBox { Location = new Point(inputX, y), Width = 50 };
            var lblZip = new Label { Text = "Zip:", Location = new Point(175, y + 3), AutoSize = true };
            txtZip = new TextBox { Location = new Point(205, y), Width = 80 };
            this.Controls.AddRange(new Control[] { lblState, txtState, lblZip, txtZip });
            y += 35;

            btnOK = new Button { Text = "Save", Location = new Point(190, y), Width = 80, DialogResult = DialogResult.OK };
            btnCancel = new Button { Text = "Cancel", Location = new Point(280, y), Width = 80, DialogResult = DialogResult.Cancel };

            btnOK.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtCompany.Text))
                {
                    MessageBox.Show("Company name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.DialogResult = DialogResult.None;
                    return;
                }
            };

            this.Controls.Add(btnOK);
            this.Controls.Add(btnCancel);
            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }

        private void AddField(ref int y, int labelX, int inputX, int inputW, string label, out TextBox textBox)
        {
            var lbl = new Label { Text = label, Location = new Point(labelX, y + 3), AutoSize = true };
            textBox = new TextBox { Location = new Point(inputX, y), Width = inputW };
            this.Controls.Add(lbl);
            this.Controls.Add(textBox);
            y += 30;
        }
    }
}
