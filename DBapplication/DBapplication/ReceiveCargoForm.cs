using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DBapplication
{
    public partial class ReceiveCargoForm : Form
    {
        Controller controllerObj;
        private int selectedManifestID = -1;
        private int selectedCargoID = -1;
        private int selectedRemaining = 0;
        public ReceiveCargoForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
            LoadComboBoxes();
        }
        private void ClearSelection()
        {
            selectedManifestID = -1;
            selectedCargoID = -1;
            selectedRemaining = 0;
            lblSelected.Text = "Selected: choose a cargo line in the table above";
            nudReceiveQty.Maximum = 1;
            nudReceiveQty.Value = 1;
        }
        private void LoadComboBoxes()
        {
            // Outposts (name shown, ID kept behind it)
            cmbOutpost.DataSource = controllerObj.GetOutposts();
            cmbOutpost.DisplayMember = "Outpost_Name";
            cmbOutpost.ValueMember = "Outpost_ID";
            cmbOutpost.SelectedIndex = -1;

            // Limits
            nudReceiveQty.Minimum = 1;
            nudReceiveQty.Maximum = 1;
            nudReceiveQty.Value = 1;
        }
        private void LoadCargo()
        {
            int outpostID = Convert.ToInt32(cmbOutpost.SelectedValue);

            if (outpostID <= 0)
            {
                MessageBox.Show("Please select an outpost.");
                return;
            }

            dgvCargo.DataSource = controllerObj.GetIncomingCargo(outpostID, chkOpenOnly.Checked);
            HideColumns();
            ClearSelection();
        }
        private void HideColumns()
        {
            string[] hidden = new string[] { "Outpost_ID", "Manifest_ID", "Cargo_ID" };

            foreach (string columnName in hidden)
            {
                if (dgvCargo.Columns.Contains(columnName))
                    dgvCargo.Columns[columnName].Visible = false;
            }
        }

        // Lines that are completely received are shown in green
        private void dgvCargo_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (!dgvCargo.Columns.Contains("Remaining_Qty"))
                return;

            foreach (DataGridViewRow row in dgvCargo.Rows)
            {
                if (row.Cells["Remaining_Qty"].Value != null &&
                    Convert.ToInt32(row.Cells["Remaining_Qty"].Value) == 0)
                    row.DefaultCellStyle.BackColor = Color.Honeydew;
            }
        }

        private void dgvCargo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvCargo.Rows[e.RowIndex];

            selectedManifestID = Convert.ToInt32(row.Cells["Manifest_ID"].Value);
            selectedCargoID = Convert.ToInt32(row.Cells["Cargo_ID"].Value);
            selectedRemaining = Convert.ToInt32(row.Cells["Remaining_Qty"].Value);

            lblSelected.Text = "Selected: " + row.Cells["Item_Name"].Value
                + " (manifest " + row.Cells["Manifest_Code"].Value
                + ", " + row.Cells["Shipment_Status"].Value
                + ") - still expected: " + selectedRemaining;

            nudReceiveQty.Maximum = Math.Max(1, selectedRemaining);
            nudReceiveQty.Value = Math.Max(1, Math.Min(nudReceiveQty.Maximum, selectedRemaining));
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            LoadCargo();
        }

        private void btnReceive_Click(object sender, EventArgs e)
        {
            ReceiveSelected(Convert.ToInt32(nudReceiveQty.Value));
        }

        private void btnReceiveAll_Click(object sender, EventArgs e)
        {
            ReceiveSelected(selectedRemaining);
        }

        private void ReceiveSelected(int quantity)
        {
            if (selectedManifestID == -1 || selectedCargoID == -1)
            {
                MessageBox.Show("Please select a cargo line first.");
                return;
            }

            if (selectedRemaining <= 0)
            {
                MessageBox.Show("Everything for this item has already been received.");
                return;
            }

            if (quantity <= 0 || quantity > selectedRemaining)
            {
                MessageBox.Show("The quantity must be between 1 and " + selectedRemaining + ".");
                return;
            }

            // one transaction: Received_Qty + shipment status
            int result = controllerObj.ReceiveCargo(selectedManifestID, selectedCargoID, quantity);

            if (result > 0)
            {
                MessageBox.Show("Cargo received successfully.");
                LoadCargo();
            }
        }
    }
}