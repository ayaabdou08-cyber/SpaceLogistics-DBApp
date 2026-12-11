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
    public partial class MissionForm : Form
    {
        Controller controllerObj;
        private int selectedMissionID = -1;
        public MissionForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
            LoadComboBoxes();
            LoadMissions();
        }
        private bool IsMissionDataValid()
        {
            if (string.IsNullOrWhiteSpace(txtMissionCode.Text))
            {
                MessageBox.Show("Please enter the Mission Code.");
                txtMissionCode.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtMissionName.Text))
            {
                MessageBox.Show("Please enter the Mission Name.");
                txtMissionName.Focus();
                return false;
            }

            if (cmbClassification.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Classification.");
                cmbClassification.Focus();
                return false;
            }

            if (cmbMissionStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Mission Status.");
                cmbMissionStatus.Focus();
                return false;
            }

            if (cmbSpacecraft.SelectedValue == null ||
                cmbLaunchpad.SelectedValue == null ||
                cmbCelestialBody.SelectedValue == null ||
                cmbPlanner.SelectedValue == null)
            {
                MessageBox.Show("Please complete all required mission allocations.");
                return false;
            }

            return true;
        }
        private bool IsMissionDateValid()
        {
            DateTime plannedLaunch = dtpPlannedLaunch.Value.Date;

            if (dtpPlannedReturn.Checked)
            {
                DateTime plannedReturn = dtpPlannedReturn.Value.Date;

                if (plannedReturn < plannedLaunch)
                {
                    MessageBox.Show(
                        "Planned Return cannot be earlier than Planned Launch.");

                    return false;
                }
            }

            return true;
        }
        private void LoadComboBoxes()
        {
            // Spacecraft
            DataTable spacecraft = controllerObj.GetSpacecraft();
            cmbSpacecraft.DataSource = spacecraft;
            cmbSpacecraft.DisplayMember = "Spacecraft_Name";
            cmbSpacecraft.ValueMember = "Spacecraft_ID";

            // Launchpads
            DataTable launchpads = controllerObj.GetLaunchpads();
            cmbLaunchpad.DataSource = launchpads;
            cmbLaunchpad.DisplayMember = "Pad_Name";
            cmbLaunchpad.ValueMember = "Pad_ID";

            // Celestial Bodies
            DataTable bodies = controllerObj.GetCelestialBodies();
            cmbCelestialBody.DataSource = bodies;
            cmbCelestialBody.DisplayMember = "Body_Name";
            cmbCelestialBody.ValueMember = "Body_ID";

            // Planners
            DataTable planners = controllerObj.GetPlanners();
            cmbPlanner.DataSource = planners;
            cmbPlanner.DisplayMember = "Planning_Division";
            cmbPlanner.ValueMember = "User_ID";

            // Outposts
            DataTable outposts = controllerObj.GetOutposts();
            cmbOutpost.DataSource = outposts;
            cmbOutpost.DisplayMember = "Outpost_Name";
            cmbOutpost.ValueMember = "Outpost_ID";
            cmbClassification.Items.Clear();

            cmbClassification.Items.Add("Exploration");
            cmbClassification.Items.Add("Resupply");
            cmbClassification.Items.Add("Crewed Transport");
            cmbClassification.Items.Add("Research");
            cmbClassification.Items.Add("Orbital");
            cmbClassification.Items.Add("Flyby");
            cmbMissionStatus.Items.Clear();

            cmbMissionStatus.Items.Add("Planned");
            cmbMissionStatus.Items.Add("Scheduled");
            cmbMissionStatus.Items.Add("In Progress");
            cmbMissionStatus.Items.Add("Completed");
            cmbMissionStatus.Items.Add("Cancelled");
        }
        private void LoadMissions()
        {
            dgvMissions.DataSource = controllerObj.GetMissions();
        }

        private void dgvMissions_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            selectedMissionID = Convert.ToInt32(
                dgvMissions.Rows[e.RowIndex].Cells["Mission_ID"].Value
            );

            DataTable dt = controllerObj.GetMissionByID(selectedMissionID);

            if (dt.Rows.Count == 0)
                return;

            DataRow row = dt.Rows[0];
            dtpPlannedLaunch.Value = Convert.ToDateTime(row["Planned_Launch"]);

            if (row["Planned_Return"] == DBNull.Value)
            {
                dtpPlannedReturn.Checked = false;
            }
            else
            {
                dtpPlannedReturn.Value = Convert.ToDateTime(row["Planned_Return"]);
                dtpPlannedReturn.Checked = true;
            }

            if (row["Actual_Launch"] == DBNull.Value)
            {
                dtpActualLaunch.Checked = false;
            }
            else
            {
                dtpActualLaunch.Value = Convert.ToDateTime(row["Actual_Launch"]);
                dtpActualLaunch.Checked = true;
            }
            cmbClassification.Text = row["Classification"].ToString();
            cmbMissionStatus.Text = row["Mission_Status"].ToString();

            cmbSpacecraft.SelectedValue = row["Spacecraft_ID"];
            cmbLaunchpad.SelectedValue = row["Pad_ID"];
            cmbCelestialBody.SelectedValue = row["Body_ID"];
            cmbPlanner.SelectedValue = row["Planner_ID"];

            // Outpost is optional
            if (row["Outpost_ID"] == DBNull.Value)
            {
                cmbOutpost.SelectedIndex = -1;
            }
            else
            {
                cmbOutpost.SelectedValue = row["Outpost_ID"];
            }
            txtLaunchWindow.Text = row["Launch_Window"] == DBNull.Value
            ? ""
             : row["Launch_Window"].ToString();
            txtMissionID.Text = row["Mission_ID"].ToString();
            txtMissionCode.Text = row["Mission_Code"].ToString();
            txtMissionName.Text = row["Mission_Name"].ToString();
            txtObjective.Text = row["Objective"].ToString();

            cmbClassification.SelectedItem = row["Classification"].ToString();

            cmbMissionStatus.SelectedItem = row["Mission_Status"].ToString();
        }
        private void ClearControls()
        {
            // Clear textboxes
            txtMissionID.Clear();
            txtMissionCode.Clear();
            txtMissionName.Clear();
            txtObjective.Clear();
            txtLaunchWindow.Clear();

            // Reset ComboBoxes
            cmbClassification.SelectedIndex = -1;
            cmbMissionStatus.SelectedIndex = -1;
            cmbSpacecraft.SelectedIndex = -1;
            cmbLaunchpad.SelectedIndex = -1;
            cmbCelestialBody.SelectedIndex = -1;
            cmbPlanner.SelectedIndex = -1;
            cmbOutpost.SelectedIndex = -1;

            // Reset DateTimePickers
            dtpPlannedLaunch.Value = DateTime.Today;
            dtpPlannedReturn.Value = DateTime.Today;
            dtpPlannedReturn.Checked = false;

            dtpActualLaunch.Value = DateTime.Today;
            dtpActualLaunch.Checked = false;

            // Reset selected mission
            selectedMissionID = -1;

            // Clear DataGridView selection
            dgvMissions.ClearSelection();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // 1. Validate mission data
            if (!IsMissionDataValid())
                return;

            if (!IsMissionDateValid())
                return;

            // 2. Check Mission Code uniqueness
            string code = txtMissionCode.Text.Trim();

            if (!controllerObj.IsMissionCodeAvailable(code))
            {
                MessageBox.Show("Mission Code already exists!");
                return;
            }

            // 3. Get optional dates
            DateTime plannedReturn = dtpPlannedReturn.Checked
                ? dtpPlannedReturn.Value
                : DateTime.MinValue;

            DateTime actualLaunch = dtpActualLaunch.Checked
                ? dtpActualLaunch.Value
                : DateTime.MinValue;

            // 4. Get optional Outpost ID
            int outpostID = cmbOutpost.SelectedValue == null
                ? 0
                : Convert.ToInt32(cmbOutpost.SelectedValue);

            // 5. Call Controller AddMission
            int result = controllerObj.AddMission(
                code,
                txtMissionName.Text.Trim(),
                cmbClassification.Text,
                txtObjective.Text.Trim(),
                dtpPlannedLaunch.Value,
                plannedReturn,
                actualLaunch,
                cmbMissionStatus.Text,
                txtLaunchWindow.Text.Trim(),
                Convert.ToInt32(cmbSpacecraft.SelectedValue),
                Convert.ToInt32(cmbLaunchpad.SelectedValue),
                Convert.ToInt32(cmbCelestialBody.SelectedValue),
                Convert.ToInt32(cmbPlanner.SelectedValue),
                outpostID
            );

            // 6. Check result
            if (result > 0)
            {
                MessageBox.Show("Mission added successfully!");

                LoadMissions();
                ClearControls();
            }
            else
            {
                MessageBox.Show("Failed to add mission.");
            }
            LoadMissions();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Make sure a mission is selected
            if (selectedMissionID == -1)
            {
                MessageBox.Show("Please select a mission first.");
                return;
            }

            // Validate data
            if (!IsMissionDataValid())
                return;

            if (!IsMissionDateValid())
                return;

            // Check code uniqueness, excluding the selected mission
            string code = txtMissionCode.Text.Trim();

            if (!controllerObj.IsMissionCodeAvailable(code, selectedMissionID))
            {
                MessageBox.Show("This Mission Code is already used by another mission.");
                return;
            }

            DateTime plannedReturn = dtpPlannedReturn.Checked
                ? dtpPlannedReturn.Value
                : DateTime.MinValue;

            DateTime actualLaunch = dtpActualLaunch.Checked
                ? dtpActualLaunch.Value
                : DateTime.MinValue;

            int outpostID = cmbOutpost.SelectedValue == null
                ? 0
                : Convert.ToInt32(cmbOutpost.SelectedValue);

            int result = controllerObj.UpdateMission(
                selectedMissionID,
                code,
                txtMissionName.Text.Trim(),
                cmbClassification.Text,
                txtObjective.Text.Trim(),
                dtpPlannedLaunch.Value,
                plannedReturn,
                actualLaunch,
                cmbMissionStatus.Text,
                txtLaunchWindow.Text.Trim(),
                Convert.ToInt32(cmbSpacecraft.SelectedValue),
                Convert.ToInt32(cmbLaunchpad.SelectedValue),
                Convert.ToInt32(cmbCelestialBody.SelectedValue),
                Convert.ToInt32(cmbPlanner.SelectedValue),
                outpostID
            );

            if (result > 0)
            {
                MessageBox.Show("Mission updated successfully!");
                LoadMissions();
                ClearControls();
            }
            else
            {
                MessageBox.Show("Failed to update mission.");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Check if a mission is selected
            if (selectedMissionID == -1)
            {
                MessageBox.Show("Please select a mission to delete.");
                return;
            }

            // Confirm deletion
            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this mission?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (answer == DialogResult.No)
                return;

            // Delete mission
            int result = controllerObj.DeleteMission(selectedMissionID);

            if (result > 0)
            {
                MessageBox.Show("Mission deleted successfully!");

                LoadMissions();
                ClearControls();
            }
            else
            {
                MessageBox.Show("Failed to delete mission.");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearControls();
        }
    }


}
