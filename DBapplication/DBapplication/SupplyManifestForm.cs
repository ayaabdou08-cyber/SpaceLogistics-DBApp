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
  
    public partial class SupplyManifestForm : Form
    {
        Controller controllerObj;
        private int selectedManifestID = -1; // To track the selected manifest ID for cargo loading
        private int selectedCargoID = -1; // To track the selected cargo ID for editing or deleting
        public SupplyManifestForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
            LoadComboBoxes();
            LoadManifests();
            LoadManifestCargo(-1); // Load empty data for manifest cargo initially
        }
        private void ClearCargoControls()
        {
            cmbCargoItem.SelectedIndex = -1;
            nudRequiredQty.Value = 1;
            nudRecievedQty.Value = 0;

            selectedCargoID = -1;
            dgvManifestCargo.ClearSelection();
        }
        private void ClearManifestControls()
        {
            txtManifestID.Clear();
            txtManifestCode.Clear();
            cmbMission.SelectedIndex = -1;
            cmbShipmentStatus.SelectedIndex = -1;
            txtTotalMass.Clear();

            dtpIssueDate.Value = DateTime.Today;

            selectedManifestID = -1;

            dgvManifests.ClearSelection();
            dgvManifestCargo.DataSource = null;
        }
        private void LoadComboBoxes()
        {
            // Missions
            cmbMission.DataSource = controllerObj.GetMissionsForManifest();
            cmbMission.DisplayMember = "Mission_Name";
            cmbMission.ValueMember = "Mission_ID";
            cmbMission.SelectedIndex = -1;

            // Cargo Items
            cmbCargoItem.DataSource = controllerObj.GetCargoItemsForManifest();
            cmbCargoItem.DisplayMember = "Item_Name";
            cmbCargoItem.ValueMember = "Cargo_ID";
            cmbCargoItem.SelectedIndex = -1;

            // Shipment Status
            cmbShipmentStatus.Items.Clear();
            cmbShipmentStatus.Items.AddRange(new string[]
            {
              "Pending",
             "Loaded",
             "In Transit",
             "Partially Received",
             "Delivered"
            });

            cmbShipmentStatus.SelectedIndex = -1;
        }
        private void LoadManifests()
        {
            dgvManifests.DataSource = controllerObj.GetAllManifests();
        }
        private void LoadManifestCargo(int manifestID)
        {
            dgvManifestCargo.DataSource = controllerObj.GetManifestCargo(manifestID);
        }

        private void dgvManifests_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            selectedManifestID = Convert.ToInt32(
                dgvManifests.Rows[e.RowIndex].Cells["Manifest_ID"].Value
            );

            DataTable dt = controllerObj.GetManifestByID(selectedManifestID);

            if (dt == null || dt.Rows.Count == 0)
                return;

            DataRow row = dt.Rows[0];

            // Manifest Information
            txtManifestID.Text = row["Manifest_ID"].ToString();
            txtManifestCode.Text = row["Manifest_Code"].ToString();

            int missionID = Convert.ToInt32(row["Mission_ID"]);
            cmbMission.SelectedValue = missionID;

            dtpIssueDate.Value = Convert.ToDateTime(row["Issue_Date"]);

            cmbShipmentStatus.SelectedItem = row["Shipment_Status"].ToString();

            txtTotalMass.Text = row["Total_Mass_Kg"].ToString();

            // Load cargo items belonging to this manifest
            LoadManifestCargo(selectedManifestID);
        }

        private void dgvManifestCargo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            selectedCargoID = Convert.ToInt32(
                dgvManifestCargo.Rows[e.RowIndex].Cells["Cargo_ID"].Value
            );

            DataTable dt = controllerObj.GetManifestCargoByID(selectedManifestID, selectedCargoID);

            if (dt == null || dt.Rows.Count == 0)
                return;

            DataRow row = dt.Rows[0];

            cmbCargoItem.SelectedValue = Convert.ToInt32(row["Cargo_ID"]);

            nudRequiredQty.Value = Convert.ToDecimal(row["Required_Qty"]);

            nudRecievedQty.Value = Convert.ToDecimal(row["Received_Qty"]);
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            // Check that a manifest is selected
            if (selectedManifestID == -1)
            {
                MessageBox.Show("Please select a manifest first.");
                return;
            }

            // Check that a cargo item is selected
            if (cmbCargoItem.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a cargo item.");
                return;
            }

            int cargoID = Convert.ToInt32(cmbCargoItem.SelectedValue);
            int requiredQty = Convert.ToInt32(nudRequiredQty.Value);
            int receivedQty = Convert.ToInt32(nudRecievedQty.Value);

            // Validate data
            if (!controllerObj.IsManifestCargoDataValid(cargoID, requiredQty, receivedQty))
            {
                MessageBox.Show("Invalid cargo quantities.");
                return;
            }

            // Prevent duplicate cargo items in the same manifest
            if (controllerObj.IsCargoInManifest(selectedManifestID, cargoID))
            {
                MessageBox.Show("This cargo item already exists in this manifest.");
                return;
            }

            int result = controllerObj.AddCargoToManifest(
                selectedManifestID,
                cargoID,
                requiredQty,
                receivedQty
            );

            if (result > 0)
            {
                MessageBox.Show("Cargo item added successfully.");
                LoadManifests(); // Refresh manifests to reflect the change
                LoadManifestCargo(selectedManifestID);

                ClearCargoControls();
            }
        }

        private void btnUpdateItem_Click(object sender, EventArgs e)
        {
            // Check that a manifest is selected
            if (selectedManifestID == -1)
            {
                MessageBox.Show("Please select a manifest first.");
                return;
            }

            // Check that a cargo item is selected from the grid
            if (selectedCargoID == -1)
            {
                MessageBox.Show("Please select a cargo item from the grid first.");
                return;
            }

            int cargoID = Convert.ToInt32(cmbCargoItem.SelectedValue);
            int requiredQty = Convert.ToInt32(nudRequiredQty.Value);
            int receivedQty = Convert.ToInt32(nudRecievedQty.Value);

            // Make sure the selected cargo hasn't been changed accidentally
            if (cargoID != selectedCargoID)
            {
                MessageBox.Show("You cannot change the cargo item while updating its quantities.");
                return;
            }

            // Validate quantities
            if (!controllerObj.IsManifestCargoDataValid(cargoID, requiredQty, receivedQty))
            {
                MessageBox.Show("Invalid cargo quantities.");
                return;
            }

            int result = controllerObj.UpdateManifestCargo(
                selectedManifestID,
                selectedCargoID,
                requiredQty,
                receivedQty
            );

            if (result > 0)
            {
                MessageBox.Show("Cargo item updated successfully.");
                LoadManifests(); // Refresh manifests to reflect the change

                LoadManifestCargo(selectedManifestID);

                ClearCargoControls();
            }
        }

        private void btnRemoveItm_Click(object sender, EventArgs e)
        {
            if (selectedManifestID == -1)
            {
                MessageBox.Show("Please select a manifest first.");
                return;
            }

            if (selectedCargoID == -1)
            {
                MessageBox.Show("Please select a cargo item from the grid first.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to remove this cargo item from the manifest?",
                "Confirm Removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                int result = controllerObj.DeleteManifestCargo(
                    selectedManifestID,
                    selectedCargoID
                );

                if (result > 0)
                {
                    MessageBox.Show("Cargo item removed successfully.");
                    LoadManifests(); // Refresh manifests to reflect the change

                    LoadManifestCargo(selectedManifestID);

                    ClearCargoControls();
                }
            }
        }

        private void btnClearItem_Click(object sender, EventArgs e)
        {
            ClearCargoControls();
        }

        private void btnAddManifest_Click(object sender, EventArgs e)
        {
            // Validate required selections
            if (cmbMission.SelectedIndex == -1 ||
                cmbShipmentStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a mission and shipment status.");
                return;
            }

            string code = txtManifestCode.Text.Trim();
            string status = cmbShipmentStatus.SelectedItem.ToString();
            DateTime issueDate = dtpIssueDate.Value;
            int missionID = Convert.ToInt32(cmbMission.SelectedValue);

            // Validate manifest data
            if (!controllerObj.IsManifestDataValid(code, status, missionID))
            {
                MessageBox.Show("Please enter valid manifest information.");
                return;
            }

            // Check manifest code uniqueness
            if (!controllerObj.IsManifestCodeAvailable(code))
            {
                MessageBox.Show("This manifest code already exists.");
                return;
            }

            int result = controllerObj.AddManifest(code, issueDate, status, missionID);

            if (result > 0)
            {
                MessageBox.Show("Manifest added successfully.");

                LoadManifests();

                ClearManifestControls();
                ClearCargoControls();

                dgvManifestCargo.DataSource = null;
            }
        }

        private void btnUpdateManifest_Click(object sender, EventArgs e)
        {
            // Check that a manifest is selected
            if (selectedManifestID == -1)
            {
                MessageBox.Show("Please select a manifest from the grid first.");
                return;
            }

            // Check required selections
            if (cmbMission.SelectedIndex == -1 ||
                cmbShipmentStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a mission and shipment status.");
                return;
            }

            string code = txtManifestCode.Text.Trim();
            string status = cmbShipmentStatus.SelectedItem.ToString();
            DateTime issueDate = dtpIssueDate.Value;
            int missionID = Convert.ToInt32(cmbMission.SelectedValue);

            // Validate manifest data
            if (!controllerObj.IsManifestDataValid(code, status, missionID))
            {
                MessageBox.Show("Please enter valid manifest information.");
                return;
            }

            // Check code availability, excluding the current manifest
            if (!controllerObj.IsManifestCodeAvailable(code, selectedManifestID))
            {
                MessageBox.Show("This manifest code is already used by another manifest.");
                return;
            }

            int result = controllerObj.UpdateManifest(
                selectedManifestID,
                code,
                issueDate,
                status,
                missionID
            );

            if (result > 0)
            {
                MessageBox.Show("Manifest updated successfully.");

                LoadManifests();

                LoadManifestCargo(selectedManifestID);

                ClearManifestControls();
                ClearCargoControls();

                dgvManifestCargo.DataSource = null;
            }
        }

        private void btnDeleteManifest_Click(object sender, EventArgs e)
        {
            if (selectedManifestID == -1)
            {
                MessageBox.Show("Please select a manifest from the grid first.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this manifest and all its cargo records?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.Yes)
            {
                int result = controllerObj.DeleteManifest(selectedManifestID);

                if (result > 0)
                {
                    MessageBox.Show("Manifest deleted successfully.");

                    LoadManifests();

                    ClearManifestControls();
                    ClearCargoControls();

                    dgvManifestCargo.DataSource = null;
                }
            }
        }

        private void btnClearManifest_Click(object sender, EventArgs e)
        {
            ClearManifestControls();
            ClearCargoControls();
        }
    }
}
