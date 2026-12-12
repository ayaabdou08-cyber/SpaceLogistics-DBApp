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
    public partial class SpacecraftForm : Form
    {
        Controller controllerObj;
        private int selectedSpacecraftID = -1;
        public SpacecraftForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
            LoadComboBoxes();
            LoadSpacecraft();
        }
        private void ClearControls()
        {
            txtName.Clear();
            cmbModelType.SelectedIndex = -1;
            cmbModelType.Text = "";
            cmbStatus.SelectedIndex = -1;
            nudCrewCapacity.Value = 4;
            nudCargoCapacity.Value = 10000;

            selectedSpacecraftID = -1;

            dgvSpacecraft.ClearSelection();
        }
        private void LoadComboBoxes()
        {
            // Load Model Types (the box is editable, so a new model type can be typed)
            cmbModelType.Items.Clear();
            cmbModelType.Items.AddRange(new string[]
            {
        "Deep Space Cruiser",
        "Cargo Freighter",
        "Orbiter",
        "Lander"
            });
            cmbModelType.SelectedIndex = -1;

            // Load Statuses
            string[] statuses = new string[]
            {
        "Active",
        "Maintenance",
        "Retired"
            };

            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(statuses);
            cmbStatus.SelectedIndex = -1;

            cmbSearchStatus.Items.Clear();
            cmbSearchStatus.Items.AddRange(statuses);
            cmbSearchStatus.SelectedIndex = -1;

            // Limits
            nudCrewCapacity.Minimum = 0;
            nudCrewCapacity.Maximum = 100;
            nudCrewCapacity.Value = 4;

            nudCargoCapacity.Minimum = 1;
            nudCargoCapacity.Maximum = 1000000;
            nudCargoCapacity.ThousandsSeparator = true;
            nudCargoCapacity.Value = 10000;
        }
        private void LoadSpacecraft()
        {
            dgvSpacecraft.DataSource = controllerObj.GetAllSpacecraft();

            if (dgvSpacecraft.Columns.Contains("Spacecraft_ID"))
                dgvSpacecraft.Columns["Spacecraft_ID"].Visible = false;
        }

        private void dgvSpacecraft_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            selectedSpacecraftID = Convert.ToInt32(
                dgvSpacecraft.Rows[e.RowIndex].Cells["Spacecraft_ID"].Value);

            DataTable dt = controllerObj.GetSpacecraftByID(selectedSpacecraftID);

            if (dt == null || dt.Rows.Count == 0)
                return;

            DataRow row = dt.Rows[0];

            txtName.Text = row["Spacecraft_Name"].ToString();
            cmbModelType.Text = row["Model_Type"].ToString();
            cmbStatus.SelectedItem = row["Op_Status"].ToString();

            nudCrewCapacity.Value = Convert.ToInt32(row["Crew_Capacity"]);

            decimal cargo = Convert.ToDecimal(row["Cargo_Cap_Kg"]);
            nudCargoCapacity.Value = Math.Min(nudCargoCapacity.Maximum, Math.Max(nudCargoCapacity.Minimum, cargo));
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!controllerObj.IsSpacecraftDataValid(
                txtName.Text,
                cmbModelType.Text,
                cmbStatus.Text,
                nudCargoCapacity.Value))
                return;

            if (!controllerObj.IsSpacecraftNameAvailable(txtName.Text.Trim()))
            {
                MessageBox.Show("A spacecraft with this name already exists.");
                return;
            }

            int result = controllerObj.AddSpacecraft(
                txtName.Text.Trim(),
                cmbModelType.Text.Trim(),
                Convert.ToInt32(nudCrewCapacity.Value),
                nudCargoCapacity.Value,
                cmbStatus.Text
            );

            if (result > 0)
            {
                MessageBox.Show("Spacecraft added successfully.");
                LoadSpacecraft();
                ClearControls();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedSpacecraftID == -1)
            {
                MessageBox.Show("Please select a spacecraft first.");
                return;
            }

            if (!controllerObj.IsSpacecraftDataValid(
                txtName.Text,
                cmbModelType.Text,
                cmbStatus.Text,
                nudCargoCapacity.Value))
                return;

            if (!controllerObj.IsSpacecraftNameAvailable(txtName.Text.Trim(), selectedSpacecraftID))
            {
                MessageBox.Show("A spacecraft with this name already exists.");
                return;
            }

            int result = controllerObj.UpdateSpacecraft(
                selectedSpacecraftID,
                txtName.Text.Trim(),
                cmbModelType.Text.Trim(),
                Convert.ToInt32(nudCrewCapacity.Value),
                nudCargoCapacity.Value,
                cmbStatus.Text
            );

            if (result > 0)
            {
                MessageBox.Show("Spacecraft updated successfully.");
                LoadSpacecraft();
                ClearControls();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedSpacecraftID == -1)
            {
                MessageBox.Show("Please select a spacecraft first.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this spacecraft?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.Yes)
            {
                int result = controllerObj.DeleteSpacecraft(selectedSpacecraftID);

                if (result > 0)
                {
                    MessageBox.Show("Spacecraft deleted successfully.");
                    LoadSpacecraft();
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
            dgvSpacecraft.DataSource = controllerObj.SearchSpacecraft(
                txtSearchName.Text,
                cmbSearchStatus.Text
            );

            if (dgvSpacecraft.Columns.Contains("Spacecraft_ID"))
                dgvSpacecraft.Columns["Spacecraft_ID"].Visible = false;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearchName.Clear();
            cmbSearchStatus.SelectedIndex = -1;
            LoadSpacecraft();
        }
    }
}