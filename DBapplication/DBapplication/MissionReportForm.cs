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
    public partial class MissionReportForm : Form
    {
        Controller controllerObj;
        public MissionReportForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
            LoadMissionStatistics();
            LoadMissionReports();
            LoadFilterComboBoxes();
        }
        private void FormatMissionReportsGrid()
        {
            dgvMissionReports.Columns["Mission_ID"].HeaderText = "Mission ID";
            dgvMissionReports.Columns["Mission_Code"].HeaderText = "Mission Code";
            dgvMissionReports.Columns["Mission_Name"].HeaderText = "Mission Name";
            dgvMissionReports.Columns["Classification"].HeaderText = "Classification";
            dgvMissionReports.Columns["Planned_Launch"].HeaderText = "Planned Launch";
            dgvMissionReports.Columns["Planned_Return"].HeaderText = "Planned Return";
            dgvMissionReports.Columns["Actual_Launch"].HeaderText = "Actual Launch";
            dgvMissionReports.Columns["Mission_Status"].HeaderText = "Status";
            dgvMissionReports.Columns["Launch_Window"].HeaderText = "Launch Window";
            dgvMissionReports.Columns["Spacecraft_Name"].HeaderText = "Spacecraft";
            dgvMissionReports.Columns["Pad_Name"].HeaderText = "Launchpad";
            dgvMissionReports.Columns["Body_Name"].HeaderText = "Celestial Body";
            dgvMissionReports.Columns["Planner_Name"].HeaderText = "Planner";
            dgvMissionReports.Columns["Outpost_Name"].HeaderText = "Outpost";
        }
        private void ApplyMissionFilters()
        {
            DataTable dt = controllerObj.GetMissionReportsByFilters(
                cmbFilterStatus.Text,
                cmbFilterClassification.Text,
                null,
                null);

            if (dt == null)
            {
                MessageBox.Show("Controller returned NULL.");
                return;
            }

            

            dgvMissionReports.DataSource = dt;
        }
        private void DisplayMissionDetails()
        {
            if (dgvMissionReports.CurrentRow == null ||
                dgvMissionReports.CurrentRow.IsNewRow)
                return;

            DataGridViewRow row = dgvMissionReports.CurrentRow;

            lblMissionCodeValue.Text =
                row.Cells["Mission_Code"].Value.ToString();

            lblMissionNameValue.Text =
                row.Cells["Mission_Name"].Value.ToString();

            lblSpacecraftValue.Text =
                row.Cells["Spacecraft_Name"].Value.ToString();

            lblLaunchpadValue.Text =
                row.Cells["Pad_Name"].Value.ToString();

            lblCelestialBodyValue.Text =
                row.Cells["Body_Name"].Value.ToString();

            lblPlannerValue.Text =
                row.Cells["Planner_Name"].Value.ToString();

            lblOutpostValue.Text =
                row.Cells["Outpost_Name"].Value == DBNull.Value
                ? "No Outpost Assigned"
                : row.Cells["Outpost_Name"].Value.ToString();
            int missionID = Convert.ToInt32(row.Cells["Mission_ID"].Value);

            LoadMissionCrew(missionID);
        }
        private void ClearMissionDetails()
        {
            lblMissionCodeValue.Text = "-";
            lblMissionNameValue.Text = "-";
            lblSpacecraftValue.Text = "-";
            lblLaunchpadValue.Text = "-";
            lblCelestialBodyValue.Text = "-";
            lblPlannerValue.Text = "-";
            lblOutpostValue.Text = "-";

            dgvMissionCrew.DataSource = null;
        }
        private void LoadMissionReports()
        {
            DataTable dt = controllerObj.GetAllMissionReports();

            if (dt != null)
            {
                dgvMissionReports.DataSource = dt;

                FormatMissionReportsGrid();

                dgvMissionReports.ClearSelection();

                ClearMissionDetails();
            }
        }
        private void LoadFilterComboBoxes()
        {
            cmbFilterStatus.Items.Clear();

            cmbFilterStatus.Items.Add("All Statuses");
            cmbFilterStatus.Items.Add("Planned");
            cmbFilterStatus.Items.Add("Scheduled");
            cmbFilterStatus.Items.Add("In Progress");
            cmbFilterStatus.Items.Add("Completed");
            cmbFilterStatus.Items.Add("Cancelled");

            cmbFilterStatus.SelectedIndex = 0;


            cmbFilterClassification.Items.Clear();

            cmbFilterClassification.Items.Add("All Classifications");
            cmbFilterClassification.Items.Add("Exploration");
            cmbFilterClassification.Items.Add("Resupply");
            cmbFilterClassification.Items.Add("Crewed Transport");
            cmbFilterClassification.Items.Add("Research");
            cmbFilterClassification.Items.Add("Orbital");
            cmbFilterClassification.Items.Add("Flyby");

            cmbFilterClassification.SelectedIndex = 0;
        }
        private void LoadMissionStatistics()
        {
            DataTable dt = controllerObj.GetMissionStatistics();

            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                lblTotalMissions.Text =
                    "Total Missions: " + row["Total_Missions"].ToString();

                lblPlannedMissions.Text =
                    "Planned: " + row["Planned_Missions"].ToString();

                lblScheduledMissions.Text =
                    "Scheduled: " + row["Scheduled_Missions"].ToString();

                lblInProgressMissions.Text =
                    "In Progress: " + row["InProgress_Missions"].ToString();

                lblCompletedMissions.Text =
                    "Completed: " + row["Completed_Missions"].ToString();

                lblCancelledMissions.Text =
                    "Cancelled: " + row["Cancelled_Missions"].ToString();
            }
        }
        private void ResetMissionFilters()
        {
            cmbFilterStatus.SelectedIndex = 0;
            cmbFilterClassification.SelectedIndex = 0;

            dtpFromDate.Checked = false;
            dtpToDate.Checked = false;

            LoadMissionReports();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
       
            ApplyMissionFilters();
        }

        private void btnResetFilter_Click(object sender, EventArgs e)
        {
            ResetMissionFilters();
        }

        private void dgvMissionReports_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DisplayMissionDetails();
            }
        }
        private void LoadMissionCrew(int missionID)
        {
            DataTable dt = controllerObj.GetMissionCrewReport(missionID);

            if (dt != null)
            {
                dgvMissionCrew.DataSource = dt;

                dgvMissionCrew.Columns["Astronaut_ID"].HeaderText = "Astronaut ID";
                dgvMissionCrew.Columns["Astronaut_Name"].HeaderText = "Astronaut Name";
                dgvMissionCrew.Columns["Mission_Role"].HeaderText = "Mission Role";
                dgvMissionCrew.Columns["Assignment_Date"].HeaderText = "Assignment Date";

                dgvMissionCrew.ClearSelection();
            }
        }
    }
}
