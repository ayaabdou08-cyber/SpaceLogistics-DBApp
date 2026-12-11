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
    public partial class CrewAssignmentForm : Form
    {
        Controller controllerObj;
        private int selectedAstronautID = -1;
        private int selectedMissionID = -1;
        public CrewAssignmentForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
            LoadComboBoxes();
            LoadAssignments();
        }
        private void ClearControls()
        {
            cmbMission.SelectedIndex = -1;
            cmbAstronaut.SelectedIndex = -1;
            cmbMissionRole.SelectedIndex = -1;

            dtpAssignmentDate.Value = DateTime.Today;

            selectedAstronautID = -1;
            selectedMissionID = -1;

            dgvAssignments.ClearSelection();
        }
        private void LoadComboBoxes()
        {
            // Load Missions
            cmbMission.DataSource = controllerObj.GetMissionForAssignment();
            cmbMission.DisplayMember = "Mission_Name";
            cmbMission.ValueMember = "Mission_ID";
            cmbMission.SelectedIndex = -1;

            // Load Astronauts
            cmbAstronaut.DataSource = controllerObj.GetAstronautForAssignment();
            cmbAstronaut.DisplayMember = "Astronaut_Name";
            cmbAstronaut.ValueMember = "Astronaut_ID";
            cmbAstronaut.SelectedIndex = -1;

            // Load Mission Roles
            cmbMissionRole.Items.Clear();

            cmbMissionRole.Items.AddRange(new string[]
            {
        "Commander",
        "Pilot",
        "Flight Engineer",
        "Mission Specialist",
        "Scientist",
        "Medical Officer"
            });

            cmbMissionRole.SelectedIndex = -1;
        }
        private void LoadAssignments()
        {
            dgvAssignments.DataSource = controllerObj.GetAllAssignments();
        }

        private void dgvAssignments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            selectedAstronautID = Convert.ToInt32(
                dgvAssignments.Rows[e.RowIndex].Cells["Astronaut_ID"].Value);

            selectedMissionID = Convert.ToInt32(
                dgvAssignments.Rows[e.RowIndex].Cells["Mission_ID"].Value);

            DataTable dt = controllerObj.GetAssignmentByID(selectedAstronautID, selectedMissionID);

            if (dt.Rows.Count == 0)
                return;

            DataRow row = dt.Rows[0];

            cmbMission.SelectedValue = selectedMissionID;
            cmbAstronaut.SelectedValue = selectedAstronautID;

            cmbMissionRole.SelectedItem = row["Mission_Role"].ToString();

            dtpAssignmentDate.Value =
                Convert.ToDateTime(row["Assignment_Date"]);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!controllerObj.IsAssignmentDataValid(
        Convert.ToInt32(cmbMission.SelectedValue),
        Convert.ToInt32(cmbAstronaut.SelectedValue),
        cmbMissionRole.Text))
                return;

            int missionID = Convert.ToInt32(cmbMission.SelectedValue);
            int astronautID = Convert.ToInt32(cmbAstronaut.SelectedValue);

            if (!controllerObj.IsAssignmentAvailable(astronautID, missionID))
            {
                MessageBox.Show("This astronaut is already assigned to this mission.");
                return;
            }
            MessageBox.Show("Mission ID: " + missionID + ", Astronaut ID: " + astronautID);

            int result = controllerObj.AddAssignment(
                astronautID,
                missionID,
                cmbMissionRole.Text,
                dtpAssignmentDate.Value
            );

            if (result > 0)
            {
                MessageBox.Show("Assignment added successfully.");
                LoadAssignments();
                ClearControls();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedAstronautID == -1 || selectedMissionID == -1)
            {
                MessageBox.Show("Please select an assignment first.");
                return;
            }

            if (!controllerObj.IsAssignmentDataValid(
                selectedMissionID,
                selectedAstronautID,
                cmbMissionRole.Text))
                return;

            int result = controllerObj.UpdateAssignment(
                selectedAstronautID,
                selectedMissionID,
                cmbMissionRole.Text,
                dtpAssignmentDate.Value
            );

            if (result > 0)
            {
                MessageBox.Show("Assignment updated successfully.");
                LoadAssignments();
                ClearControls();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedAstronautID == -1 || selectedMissionID == -1)
            {
                MessageBox.Show("Please select an assignment first.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to remove this assignment?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.Yes)
            {
                int result = controllerObj.DeleteAssignment(
                    selectedAstronautID,
                    selectedMissionID
                );

                if (result > 0)
                {
                    MessageBox.Show("Assignment deleted successfully.");
                    LoadAssignments();
                    ClearControls();
                }
            }
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            ClearControls();
        }
    }
}
