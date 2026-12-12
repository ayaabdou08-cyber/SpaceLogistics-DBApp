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
    public partial class AstronautForm : Form
    {
        Controller controllerObj;
        private int selectedAstronautID = -1;
        public AstronautForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
            LoadComboBoxes();
            LoadAstronauts();
        }
        private void ClearControls()
        {
            txtFirstName.Clear();
            txtMiddleInitial.Clear();
            txtLastName.Clear();
            txtNationality.Clear();
            txtQualifications.Clear();

            dtpDOB.Value = new DateTime(1990, 1, 1);
            nudExperience.Value = 0;
            cmbStatus.SelectedIndex = -1;
            cmbSpecialization.SelectedIndex = -1;

            selectedAstronautID = -1;

            dgvAstronauts.ClearSelection();
        }
        private void LoadComboBoxes()
        {
            // Load Specializations (the form shows the title, the ID is kept behind it)
            cmbSpecialization.DataSource = controllerObj.GetSpecializations();
            cmbSpecialization.DisplayMember = "Spec_Title";
            cmbSpecialization.ValueMember = "Spec_ID";
            cmbSpecialization.SelectedIndex = -1;

            cmbSearchSpecialization.DataSource = controllerObj.GetSpecializations();
            cmbSearchSpecialization.DisplayMember = "Spec_Title";
            cmbSearchSpecialization.ValueMember = "Spec_ID";
            cmbSearchSpecialization.SelectedIndex = -1;

            // Load Availability statuses
            string[] statuses = new string[]
            {
        "Available",
        "Training",
        "On Leave",
        "Retired"
            };

            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(statuses);
            cmbStatus.SelectedIndex = -1;

            cmbSearchStatus.Items.Clear();
            cmbSearchStatus.Items.AddRange(statuses);
            cmbSearchStatus.SelectedIndex = -1;

            // Limits
            nudExperience.Minimum = 0;
            nudExperience.Maximum = 50;
            nudSearchExperience.Minimum = 0;
            nudSearchExperience.Maximum = 50;

            dtpDOB.MinDate = new DateTime(1930, 1, 1);
            dtpDOB.MaxDate = DateTime.Today.AddYears(-21);
            dtpDOB.Value = new DateTime(1990, 1, 1);
        }
        private void LoadAstronauts()
        {
            dgvAstronauts.DataSource = controllerObj.GetAllAstronauts();
            HideColumns();
        }
        private void HideColumns()
        {
            string[] hidden = new string[] { "Astronaut_ID", "Fname", "Minit", "Lname", "Spec_ID" };

            foreach (string columnName in hidden)
            {
                if (dgvAstronauts.Columns.Contains(columnName))
                    dgvAstronauts.Columns[columnName].Visible = false;
            }
        }

        private void dgvAstronauts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            selectedAstronautID = Convert.ToInt32(
                dgvAstronauts.Rows[e.RowIndex].Cells["Astronaut_ID"].Value);

            DataTable dt = controllerObj.GetAstronautByID(selectedAstronautID);

            if (dt == null || dt.Rows.Count == 0)
                return;

            DataRow row = dt.Rows[0];

            txtFirstName.Text = row["Fname"].ToString();
            txtMiddleInitial.Text = row["Minit"] == DBNull.Value ? "" : row["Minit"].ToString().Trim();
            txtLastName.Text = row["Lname"].ToString();
            txtNationality.Text = row["Nationality"].ToString();
            txtQualifications.Text = row["Qualifications"] == DBNull.Value ? "" : row["Qualifications"].ToString();

            dtpDOB.Value = Convert.ToDateTime(row["DOB"]);
            nudExperience.Value = Convert.ToInt32(row["Years_Experience"]);
            cmbStatus.SelectedItem = row["Availability_Status"].ToString();
            cmbSpecialization.SelectedValue = Convert.ToInt32(row["Spec_ID"]);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!controllerObj.IsAstronautDataValid(
                txtFirstName.Text,
                txtLastName.Text,
                txtNationality.Text,
                Convert.ToInt32(cmbSpecialization.SelectedValue),
                cmbStatus.Text))
                return;

            int result = controllerObj.AddAstronaut(
                txtFirstName.Text.Trim(),
                txtMiddleInitial.Text,
                txtLastName.Text.Trim(),
                dtpDOB.Value,
                txtNationality.Text.Trim(),
                Convert.ToInt32(nudExperience.Value),
                cmbStatus.Text,
                Convert.ToInt32(cmbSpecialization.SelectedValue),
                txtQualifications.Text
            );

            if (result > 0)
            {
                MessageBox.Show("Astronaut added successfully.");
                LoadAstronauts();
                ClearControls();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedAstronautID == -1)
            {
                MessageBox.Show("Please select an astronaut first.");
                return;
            }

            if (!controllerObj.IsAstronautDataValid(
                txtFirstName.Text,
                txtLastName.Text,
                txtNationality.Text,
                Convert.ToInt32(cmbSpecialization.SelectedValue),
                cmbStatus.Text))
                return;

            int result = controllerObj.UpdateAstronaut(
                selectedAstronautID,
                txtFirstName.Text.Trim(),
                txtMiddleInitial.Text,
                txtLastName.Text.Trim(),
                dtpDOB.Value,
                txtNationality.Text.Trim(),
                Convert.ToInt32(nudExperience.Value),
                cmbStatus.Text,
                Convert.ToInt32(cmbSpecialization.SelectedValue),
                txtQualifications.Text
            );

            if (result > 0)
            {
                MessageBox.Show("Astronaut updated successfully.");
                LoadAstronauts();
                ClearControls();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedAstronautID == -1)
            {
                MessageBox.Show("Please select an astronaut first.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this astronaut?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.Yes)
            {
                int result = controllerObj.DeleteAstronaut(selectedAstronautID);

                if (result > 0)
                {
                    MessageBox.Show("Astronaut deleted successfully.");
                    LoadAstronauts();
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
            dgvAstronauts.DataSource = controllerObj.SearchAstronauts(
                txtSearchName.Text,
                Convert.ToInt32(cmbSearchSpecialization.SelectedValue),
                cmbSearchStatus.Text,
                Convert.ToInt32(nudSearchExperience.Value)
            );
            HideColumns();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearchName.Clear();
            cmbSearchSpecialization.SelectedIndex = -1;
            cmbSearchStatus.SelectedIndex = -1;
            nudSearchExperience.Value = 0;
            LoadAstronauts();
        }
    }
}