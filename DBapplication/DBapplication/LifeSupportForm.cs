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
    public partial class LifeSupportForm : Form
    {
        Controller controllerObj;
        public LifeSupportForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
            LoadComboBoxes();
            LoadLogs();
        }
        private void ClearControls()
        {
            cmbOutpost.SelectedIndex = -1;

            nudOxygen.Value = 21;
            nudPressure.Value = 101;
            nudTemperature.Value = 22;
            nudWater.Value = 1000;
        }
        private void LoadComboBoxes()
        {
            // Outposts (name shown, ID kept behind it) - two separate tables so the two boxes work independently
            cmbOutpost.DataSource = controllerObj.GetOutposts();
            cmbOutpost.DisplayMember = "Outpost_Name";
            cmbOutpost.ValueMember = "Outpost_ID";
            cmbOutpost.SelectedIndex = -1;

            cmbFilterOutpost.DataSource = controllerObj.GetOutposts();
            cmbFilterOutpost.DisplayMember = "Outpost_Name";
            cmbFilterOutpost.ValueMember = "Outpost_ID";
            cmbFilterOutpost.SelectedIndex = -1;

            // Limits (the same as the CHECK constraints of LIFE_SUPPORT_LOG)
            nudOxygen.Minimum = 0;
            nudOxygen.Maximum = 100;
            nudPressure.Minimum = 0;
            nudPressure.Maximum = 200;
            nudTemperature.Minimum = -100;
            nudTemperature.Maximum = 100;
            nudWater.Minimum = 0;
            nudWater.Maximum = 100000000;

            nudOxygen.Value = 21;
            nudPressure.Value = 101;
            nudTemperature.Value = 22;
            nudWater.Value = 1000;
        }
        private void LoadLogs()
        {
            dgvLogs.DataSource = controllerObj.GetLifeSupportLogs(
                Convert.ToInt32(cmbFilterOutpost.SelectedValue),
                chkAlertsOnly.Checked);
            HideColumns();
            ShowSummary();
        }
        private void HideColumns()
        {
            string[] hidden = new string[] { "Outpost_ID", "Alert_Flag" };

            foreach (string columnName in hidden)
            {
                if (dgvLogs.Columns.Contains(columnName))
                    dgvLogs.Columns[columnName].Visible = false;
            }
        }
        private void ShowSummary()
        {
            DataTable dt = dgvLogs.DataSource as DataTable;

            if (dt == null)
            {
                lblSummary.Text = "";
                return;
            }

            int alerts = dt.Select("Alert_Status = 'ALERT'").Length;
            lblSummary.Text = "Readings shown: " + dt.Rows.Count + "     Alerts: " + alerts;
        }

        // Readings with an alert are shown in red
        private void dgvLogs_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (!dgvLogs.Columns.Contains("Alert_Status"))
                return;

            foreach (DataGridViewRow row in dgvLogs.Rows)
            {
                if (Convert.ToString(row.Cells["Alert_Status"].Value) == "ALERT")
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
            }
        }

        private void btnAddReading_Click(object sender, EventArgs e)
        {
            int outpostID = Convert.ToInt32(cmbOutpost.SelectedValue);

            if (!controllerObj.IsLifeSupportDataValid(
                outpostID,
                nudOxygen.Value,
                nudPressure.Value,
                nudTemperature.Value,
                nudWater.Value))
                return;

            // the time of the reading = now (without fractions of a second)
            DateTime now = DateTime.Now;
            DateTime readingTime = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second);

            int result = controllerObj.AddLifeSupportReading(
                outpostID,
                readingTime,
                nudOxygen.Value,
                nudPressure.Value,
                nudTemperature.Value,
                nudWater.Value
            );

            if (result > 0)
            {
                // the trigger trg_LifeSupportLog_Alert has already set the flag
                bool alert = controllerObj.GetLifeSupportAlertFlag(outpostID, readingTime);

                if (alert)
                    MessageBox.Show("Reading saved. ALERT: a value is outside the safe range. Check the emergency protocols of this outpost.");
                else
                    MessageBox.Show("Reading saved. All values are normal.");

                LoadLogs();
                ClearControls();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearControls();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadLogs();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            cmbFilterOutpost.SelectedIndex = -1;
            chkAlertsOnly.Checked = false;
            LoadLogs();
        }
    }
}