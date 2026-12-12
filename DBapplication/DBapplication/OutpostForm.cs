using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace DBapplication
{
    public partial class OutpostForm : Form
    {
        Controller controllerObj;
        private int selectedOutpostID = -1;
        public OutpostForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
            LoadComboBoxes();
            LoadOutposts();
        }
        private void ClearControls()
        {
            txtName.Clear();
            txtCoordinates.Clear();

            cmbFacilityType.SelectedIndex = -1;
            cmbBody.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;
            nudCapacity.Value = 10;

            selectedOutpostID = -1;

            dgvOutposts.ClearSelection();
        }
        private void LoadComboBoxes()
        {
            string[] facilityTypes = new string[]
            {
                "Habitat",
                "Research Station",
                "Mining Base",
                "Refinery",
                "Relay Station",
                "Depot"
            };

            string[] statuses = new string[]
            {
                "Under Construction",
                "Operational",
                "Limited",
                "Emergency",
                "Evacuated",
                "Decommissioned"
            };

            // Celestial bodies (the form shows the name, the ID is kept behind it)
            cmbBody.DataSource = controllerObj.GetCelestialBodies();
            cmbBody.DisplayMember = "Body_Name";
            cmbBody.ValueMember = "Body_ID";
            cmbBody.SelectedIndex = -1;

            cmbFacilityType.Items.Clear();
            cmbFacilityType.Items.AddRange(facilityTypes);
            cmbFacilityType.SelectedIndex = -1;

            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(statuses);
            cmbStatus.SelectedIndex = -1;

            cmbSearchType.Items.Clear();
            cmbSearchType.Items.AddRange(facilityTypes);
            cmbSearchType.SelectedIndex = -1;

            cmbSearchStatus.Items.Clear();
            cmbSearchStatus.Items.AddRange(statuses);
            cmbSearchStatus.SelectedIndex = -1;

            // Limits
            nudCapacity.Minimum = 1;
            nudCapacity.Maximum = 100000;
            nudCapacity.Value = 10;
        }
        private void LoadOutposts()
        {
            dgvOutposts.DataSource = controllerObj.GetAllOutposts();
            HideColumns();
        }
        private void HideColumns()
        {
            string[] hidden = new string[] { "Outpost_ID", "Body_ID" };

            foreach (string columnName in hidden)
            {
                if (dgvOutposts.Columns.Contains(columnName))
                    dgvOutposts.Columns[columnName].Visible = false;
            }
        }

        private void dgvOutposts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            selectedOutpostID = Convert.ToInt32(
                dgvOutposts.Rows[e.RowIndex].Cells["Outpost_ID"].Value);

            DataTable dt = controllerObj.GetOutpostByID(selectedOutpostID);

            if (dt == null || dt.Rows.Count == 0)
                return;

            DataRow row = dt.Rows[0];

            txtName.Text = row["Outpost_Name"].ToString();
            txtCoordinates.Text = row["Coordinates"].ToString();

            cmbFacilityType.SelectedItem = row["Facility_Type"].ToString();
            cmbStatus.SelectedItem = row["Op_Status"].ToString();
            cmbBody.SelectedValue = Convert.ToInt32(row["Body_ID"]);

            int capacity = Convert.ToInt32(row["Max_Capacity"]);
            nudCapacity.Value = Math.Min(nudCapacity.Maximum, Math.Max(nudCapacity.Minimum, capacity));
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!controllerObj.IsOutpostDataValid(
                txtName.Text,
                cmbFacilityType.Text,
                txtCoordinates.Text,
                Convert.ToInt32(nudCapacity.Value),
                cmbStatus.Text,
                Convert.ToInt32(cmbBody.SelectedValue)))
                return;

            if (!controllerObj.IsOutpostNameAvailable(txtName.Text.Trim()))
            {
                MessageBox.Show("An outpost with this name already exists.");
                return;
            }

            int result = controllerObj.AddOutpost(
                txtName.Text.Trim(),
                cmbFacilityType.Text,
                txtCoordinates.Text.Trim(),
                Convert.ToInt32(nudCapacity.Value),
                cmbStatus.Text,
                Convert.ToInt32(cmbBody.SelectedValue)
            );

            if (result > 0)
            {
                MessageBox.Show("Outpost added successfully.");
                LoadOutposts();
                ClearControls();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedOutpostID == -1)
            {
                MessageBox.Show("Please select an outpost first.");
                return;
            }

            if (!controllerObj.IsOutpostDataValid(
                txtName.Text,
                cmbFacilityType.Text,
                txtCoordinates.Text,
                Convert.ToInt32(nudCapacity.Value),
                cmbStatus.Text,
                Convert.ToInt32(cmbBody.SelectedValue)))
                return;

            if (!controllerObj.IsOutpostNameAvailable(txtName.Text.Trim(), selectedOutpostID))
            {
                MessageBox.Show("An outpost with this name already exists.");
                return;
            }

            int result = controllerObj.UpdateOutpost(
                selectedOutpostID,
                txtName.Text.Trim(),
                cmbFacilityType.Text,
                txtCoordinates.Text.Trim(),
                Convert.ToInt32(nudCapacity.Value),
                cmbStatus.Text,
                Convert.ToInt32(cmbBody.SelectedValue)
            );

            if (result > 0)
            {
                MessageBox.Show("Outpost updated successfully.");
                LoadOutposts();
                ClearControls();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedOutpostID == -1)
            {
                MessageBox.Show("Please select an outpost first.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this outpost?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.Yes)
            {
                int result = controllerObj.DeleteOutpost(selectedOutpostID);

                if (result > 0)
                {
                    MessageBox.Show("Outpost deleted successfully.");
                    LoadOutposts();
                    ClearControls();
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearControls();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            dgvOutposts.DataSource = controllerObj.SearchOutposts(
                txtSearchName.Text,
                cmbSearchStatus.Text,
                cmbSearchType.Text
            );
            HideColumns();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearchName.Clear();
            cmbSearchStatus.SelectedIndex = -1;
            cmbSearchType.SelectedIndex = -1;
            LoadOutposts();
        }
    }
}