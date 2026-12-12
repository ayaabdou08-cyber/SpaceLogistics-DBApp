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
    public partial class LaunchpadForm : Form
    {
        Controller controllerObj;
        private int selectedPadID = -1;
        public LaunchpadForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
            LoadComboBoxes();
            LoadLaunchpads();
        }
        private void ClearControls()
        {
            txtPadName.Clear();
            txtLocation.Clear();
            cmbPayloadClass.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;

            selectedPadID = -1;

            dgvLaunchpads.ClearSelection();
        }
        private void LoadComboBoxes()
        {
            // Load Payload Classes
            cmbPayloadClass.Items.Clear();
            cmbPayloadClass.Items.AddRange(new string[]
            {
        "Light",
        "Medium",
        "Heavy",
        "Super Heavy"
            });
            cmbPayloadClass.SelectedIndex = -1;

            // Load Statuses
            string[] statuses = new string[]
            {
        "Available",
        "Under Maintenance",
        "Decommissioned"
            };

            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(statuses);
            cmbStatus.SelectedIndex = -1;

            cmbSearchStatus.Items.Clear();
            cmbSearchStatus.Items.AddRange(statuses);
            cmbSearchStatus.SelectedIndex = -1;
        }
        private void LoadLaunchpads()
        {
            dgvLaunchpads.DataSource = controllerObj.GetAllLaunchpads();

            if (dgvLaunchpads.Columns.Contains("Pad_ID"))
                dgvLaunchpads.Columns["Pad_ID"].Visible = false;
        }

        private void dgvLaunchpads_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            selectedPadID = Convert.ToInt32(
                dgvLaunchpads.Rows[e.RowIndex].Cells["Pad_ID"].Value);

            DataTable dt = controllerObj.GetLaunchpadByID(selectedPadID);

            if (dt == null || dt.Rows.Count == 0)
                return;

            DataRow row = dt.Rows[0];

            txtPadName.Text = row["Pad_Name"].ToString();
            txtLocation.Text = row["Spaceport_Loc"].ToString();
            cmbPayloadClass.SelectedItem = row["Max_Payload_Cls"].ToString();
            cmbStatus.SelectedItem = row["Avail_Status"].ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!controllerObj.IsLaunchpadDataValid(
                txtPadName.Text,
                txtLocation.Text,
                cmbPayloadClass.Text,
                cmbStatus.Text))
                return;

            if (!controllerObj.IsLaunchpadNameAvailable(txtPadName.Text.Trim()))
            {
                MessageBox.Show("A launchpad with this name already exists.");
                return;
            }

            int result = controllerObj.AddLaunchpad(
                txtPadName.Text.Trim(),
                txtLocation.Text.Trim(),
                cmbPayloadClass.Text,
                cmbStatus.Text
            );

            if (result > 0)
            {
                MessageBox.Show("Launchpad added successfully.");
                LoadLaunchpads();
                ClearControls();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedPadID == -1)
            {
                MessageBox.Show("Please select a launchpad first.");
                return;
            }

            if (!controllerObj.IsLaunchpadDataValid(
                txtPadName.Text,
                txtLocation.Text,
                cmbPayloadClass.Text,
                cmbStatus.Text))
                return;

            if (!controllerObj.IsLaunchpadNameAvailable(txtPadName.Text.Trim(), selectedPadID))
            {
                MessageBox.Show("A launchpad with this name already exists.");
                return;
            }

            int result = controllerObj.UpdateLaunchpad(
                selectedPadID,
                txtPadName.Text.Trim(),
                txtLocation.Text.Trim(),
                cmbPayloadClass.Text,
                cmbStatus.Text
            );

            if (result > 0)
            {
                MessageBox.Show("Launchpad updated successfully.");
                LoadLaunchpads();
                ClearControls();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedPadID == -1)
            {
                MessageBox.Show("Please select a launchpad first.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this launchpad?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.Yes)
            {
                int result = controllerObj.DeleteLaunchpad(selectedPadID);

                if (result > 0)
                {
                    MessageBox.Show("Launchpad deleted successfully.");
                    LoadLaunchpads();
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
            dgvLaunchpads.DataSource = controllerObj.SearchLaunchpads(
                txtSearchName.Text,
                cmbSearchStatus.Text
            );

            if (dgvLaunchpads.Columns.Contains("Pad_ID"))
                dgvLaunchpads.Columns["Pad_ID"].Visible = false;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearchName.Clear();
            cmbSearchStatus.SelectedIndex = -1;
            LoadLaunchpads();
        }
    }
}