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
    public partial class EmergencyProtocolForm : Form
    {
        Controller controllerObj;
        private int selectedAssignedProtocolID = -1;
        private int selectedLibraryProtocolID = -1;
        public EmergencyProtocolForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
            LoadComboBoxes();
            LoadLibrary();

            // attached after the box is filled, so it does not run while the data is being loaded
            cmbOutpost.SelectedIndexChanged += new System.EventHandler(this.cmbOutpost_SelectedIndexChanged);
        }
        private void LoadComboBoxes()
        {
            // Outposts (name shown, ID kept behind it)
            cmbOutpost.DataSource = controllerObj.GetOutposts();
            cmbOutpost.DisplayMember = "Outpost_Name";
            cmbOutpost.ValueMember = "Outpost_ID";
            cmbOutpost.SelectedIndex = -1;

            cmbHazard.Items.Clear();
            cmbHazard.Items.AddRange(new string[]
            {
                "Oxygen System", "Pressure Loss", "Thermal Control", "Water Supply", "Fire", "Medical",
                "Radiation", "Dust Storm", "Supply Shortage", "Equipment Malfunction", "Communication Loss"
            });
            cmbHazard.SelectedIndex = -1;

            cmbSeverity.Items.Clear();
            cmbSeverity.Items.AddRange(new string[] { "Low", "Medium", "High", "Critical" });
            cmbSeverity.SelectedIndex = -1;
        }
        private void LoadLibrary()
        {
            dgvLibrary.DataSource = controllerObj.GetProtocolLibrary(cmbHazard.Text, cmbSeverity.Text);
            HideColumns(dgvLibrary);
            selectedLibraryProtocolID = -1;
        }
        private void LoadAssigned()
        {
            int outpostID = Convert.ToInt32(cmbOutpost.SelectedValue);

            if (outpostID <= 0)
            {
                dgvAssigned.DataSource = null;
                lblOutpostStatus.Text = "Outpost status: -";
                selectedAssignedProtocolID = -1;
                return;
            }

            dgvAssigned.DataSource = controllerObj.GetOutpostProtocols(outpostID);
            HideColumns(dgvAssigned);
            selectedAssignedProtocolID = -1;
            lblOutpostStatus.Text = "Outpost status: " + controllerObj.GetOutpostStatus(outpostID);
        }
        private void HideColumns(DataGridView grid)
        {
            string[] hidden = new string[] { "Outpost_ID", "Protocol_ID", "Response_Steps", "Op_Status" };

            foreach (string columnName in hidden)
            {
                if (grid.Columns.Contains(columnName))
                    grid.Columns[columnName].Visible = false;
            }
        }

        // Active protocols are shown in red, resolved ones in green
        private void dgvAssigned_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (!dgvAssigned.Columns.Contains("Activation_Status"))
                return;

            foreach (DataGridViewRow row in dgvAssigned.Rows)
            {
                string status = Convert.ToString(row.Cells["Activation_Status"].Value);

                if (status == "Active")
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
                else if (status == "Resolved")
                    row.DefaultCellStyle.BackColor = Color.Honeydew;
            }
        }

        private void cmbOutpost_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAssigned();
            txtSteps.Clear();
        }

        private void dgvAssigned_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvAssigned.Rows[e.RowIndex];

            selectedAssignedProtocolID = Convert.ToInt32(row.Cells["Protocol_ID"].Value);
            txtSteps.Text = row.Cells["Protocol_Code"].Value + " - " + row.Cells["Hazard_Cat"].Value
                + " (" + row.Cells["Severity_Level"].Value + ")" + Environment.NewLine
                + row.Cells["Response_Steps"].Value;
        }

        private void dgvLibrary_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvLibrary.Rows[e.RowIndex];

            selectedLibraryProtocolID = Convert.ToInt32(row.Cells["Protocol_ID"].Value);
            txtSteps.Text = row.Cells["Protocol_Code"].Value + " - " + row.Cells["Hazard_Cat"].Value
                + " (" + row.Cells["Severity_Level"].Value + ")" + Environment.NewLine
                + row.Cells["Response_Steps"].Value;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadLibrary();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            cmbHazard.SelectedIndex = -1;
            cmbSeverity.SelectedIndex = -1;
            LoadLibrary();
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            int outpostID = Convert.ToInt32(cmbOutpost.SelectedValue);

            if (outpostID <= 0)
            {
                MessageBox.Show("Please select an outpost first.");
                return;
            }

            if (selectedLibraryProtocolID == -1)
            {
                MessageBox.Show("Please select a protocol from the library first.");
                return;
            }

            if (controllerObj.IsProtocolAssigned(outpostID, selectedLibraryProtocolID))
            {
                MessageBox.Show("This protocol is already assigned to the outpost.");
                return;
            }

            int result = controllerObj.AssignProtocolToOutpost(outpostID, selectedLibraryProtocolID);

            if (result > 0)
            {
                MessageBox.Show("Protocol assigned (status: Standby).");
                LoadAssigned();
            }
        }

        private void btnActivate_Click(object sender, EventArgs e)
        {
            ChangeStatus("Active");
        }

        private void btnStandby_Click(object sender, EventArgs e)
        {
            ChangeStatus("Standby");
        }

        private void btnResolve_Click(object sender, EventArgs e)
        {
            ChangeStatus("Resolved");
        }

        private void ChangeStatus(string newStatus)
        {
            int outpostID = Convert.ToInt32(cmbOutpost.SelectedValue);

            if (outpostID <= 0 || selectedAssignedProtocolID == -1)
            {
                MessageBox.Show("Please select an outpost and one of its assigned protocols first.");
                return;
            }

            if (newStatus == "Active")
            {
                DialogResult confirm = MessageBox.Show(
                    "Activate this emergency protocol now?",
                    "Confirm activation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (confirm != DialogResult.Yes)
                    return;
            }

            int result = controllerObj.SetProtocolActivation(outpostID, selectedAssignedProtocolID, newStatus);

            if (result > 0)
            {
                LoadAssigned();
                // the trigger trg_Applies_StatusSync may have changed the outpost status
                MessageBox.Show("Protocol is now " + newStatus + ". " + lblOutpostStatus.Text);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            int outpostID = Convert.ToInt32(cmbOutpost.SelectedValue);

            if (outpostID <= 0 || selectedAssignedProtocolID == -1)
            {
                MessageBox.Show("Please select an outpost and one of its assigned protocols first.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Remove this protocol from the outpost?",
                "Confirm Remove",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.Yes)
            {
                int result = controllerObj.RemoveProtocolFromOutpost(outpostID, selectedAssignedProtocolID);

                if (result > 0)
                {
                    MessageBox.Show("Protocol removed from the outpost.");
                    LoadAssigned();
                    txtSteps.Clear();
                }
            }
        }
    }
}