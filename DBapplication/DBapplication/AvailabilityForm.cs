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
    public partial class AvailabilityForm : Form
    {
        Controller controllerObj;
        private int excludeMissionID = -1;

        public AvailabilityForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
            LoadComboBoxes();
            dtpStart.Value = DateTime.Today.AddDays(7);
            dtpEnd.Value = DateTime.Today.AddDays(37);
        }
        // Optional: open the checker already filled with a mission's dates (used by Member 3's scheduling form)
        public AvailabilityForm(DateTime start, DateTime end, int missionID) : this()
        {
            dtpStart.Value = start;
            dtpEnd.Value = end;
            excludeMissionID = missionID;
            btnCheck_Click(null, null);
        }
        private void LoadComboBoxes()
        {
            cmbFilterSpecialization.DataSource = controllerObj.GetSpecializations();
            cmbFilterSpecialization.DisplayMember = "Spec_Title";
            cmbFilterSpecialization.ValueMember = "Spec_ID";
            cmbFilterSpecialization.SelectedIndex = -1;

            cmbFilterPayload.Items.Clear();
            cmbFilterPayload.Items.AddRange(new string[]
            {
        "Light",
        "Medium",
        "Heavy",
        "Super Heavy"
            });
            cmbFilterPayload.SelectedIndex = -1;

            nudMinCrew.Minimum = 0;
            nudMinCrew.Maximum = 100;
            nudMinCargo.Minimum = 0;
            nudMinCargo.Maximum = 1000000;
            nudMinCargo.ThousandsSeparator = true;
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            if (dtpEnd.Value.Date < dtpStart.Value.Date)
            {
                MessageBox.Show("The end date must be on or after the start date.");
                return;
            }

            DateTime start = dtpStart.Value.Date;
            DateTime end = dtpEnd.Value.Date;
            bool onlyAvailable = chkOnlyAvailable.Checked;

            int specID = cmbFilterSpecialization.SelectedIndex == -1 ? 0 : Convert.ToInt32(cmbFilterSpecialization.SelectedValue);
            string payload = cmbFilterPayload.SelectedIndex == -1 ? "" : cmbFilterPayload.Text;

            dgvAstronauts.DataSource = controllerObj.GetAvailableAstronauts(start, end, specID, excludeMissionID, onlyAvailable);
            dgvSpacecraft.DataSource = controllerObj.GetAvailableSpacecraft(start, end, Convert.ToInt32(nudMinCrew.Value), nudMinCargo.Value, excludeMissionID, onlyAvailable);
            dgvLaunchpads.DataSource = controllerObj.GetAvailableLaunchpads(start, end, payload, excludeMissionID, onlyAvailable);

            lblSummary.Text = "Free for " + start.ToString("yyyy-MM-dd") + " to " + end.ToString("yyyy-MM-dd") + ":   "
                + CountFree(dgvAstronauts) + " astronauts   |   "
                + CountFree(dgvSpacecraft) + " spacecraft   |   "
                + CountFree(dgvLaunchpads) + " launchpads";
        }

        private int CountFree(DataGridView grid)
        {
            DataTable dt = grid.DataSource as DataTable;
            if (dt == null || !dt.Columns.Contains("Is_Available"))
                return 0;

            int count = 0;
            foreach (DataRow row in dt.Rows)
            {
                if (Convert.ToInt32(row["Is_Available"]) == 1)
                    count++;
            }
            return count;
        }

        // Colour the rows: green = free, red = busy / not usable, and hide helper columns
        private void ColourRows(DataGridView grid)
        {
            if (grid.Columns.Contains("Is_Available"))
                grid.Columns["Is_Available"].Visible = false;

            foreach (string idName in new string[] { "Astronaut_ID", "Spacecraft_ID", "Pad_ID", "Spec_ID" })
            {
                if (grid.Columns.Contains(idName))
                    grid.Columns[idName].Visible = false;
            }

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.Cells["Is_Available"].Value == null || row.Cells["Is_Available"].Value == DBNull.Value)
                    continue;

                bool free = Convert.ToInt32(row.Cells["Is_Available"].Value) == 1;
                row.DefaultCellStyle.BackColor = free ? Color.FromArgb(220, 245, 220) : Color.FromArgb(250, 220, 220);
            }
        }

        private void dgvAstronauts_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            ColourRows(dgvAstronauts);
        }
        private void dgvSpacecraft_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            ColourRows(dgvSpacecraft);
        }
        private void dgvLaunchpads_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            ColourRows(dgvLaunchpads);
        }
    }
}