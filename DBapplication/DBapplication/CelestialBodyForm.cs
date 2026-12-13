using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace DBapplication
{
    public partial class CelestialBodyForm : Form
    {
        Controller controllerObj;
        private int selectedBodyID = -1;
        public CelestialBodyForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
            LoadComboBoxes();
            LoadBodies();
        }
        private void ClearControls()
        {
            txtName.Clear();
            txtAtmosphere.Clear();

            cmbType.SelectedIndex = -1;
            nudDistance.Value = 0;
            nudGravity.Value = 0;

            selectedBodyID = -1;

            dgvBodies.ClearSelection();
        }
        private void LoadComboBoxes()
        {
            string[] types = new string[]
            {
        "Planet",
        "Moon",
        "Dwarf Planet",
        "Asteroid"
            };

            cmbType.Items.Clear();
            cmbType.Items.AddRange(types);
            cmbType.SelectedIndex = -1;

            cmbSearchType.Items.Clear();
            cmbSearchType.Items.AddRange(types);
            cmbSearchType.SelectedIndex = -1;

            nudDistance.DecimalPlaces = 4;
            nudDistance.Increment = 0.1M;
            nudDistance.Minimum = 0;
            nudDistance.Maximum = 1000;

            nudGravity.DecimalPlaces = 3;
            nudGravity.Increment = 0.1M;
            nudGravity.Minimum = 0;
            nudGravity.Maximum = 100;
        }
        private void LoadBodies()
        {
            dgvBodies.DataSource = controllerObj.GetAllBodies();

            if (dgvBodies.Columns.Contains("Body_ID"))
                dgvBodies.Columns["Body_ID"].Visible = false;
        }

        private void dgvBodies_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            selectedBodyID = Convert.ToInt32(
                dgvBodies.Rows[e.RowIndex].Cells["Body_ID"].Value);

            DataTable dt = controllerObj.GetBodyByID(selectedBodyID);

            if (dt == null || dt.Rows.Count == 0)
                return;

            DataRow row = dt.Rows[0];

            txtName.Text = row["Body_Name"].ToString();
            cmbType.SelectedItem = row["Body_Type"].ToString();
            txtAtmosphere.Text = row["Atmosphere"] == DBNull.Value ? "" : row["Atmosphere"].ToString();

            nudDistance.Value = row["Orbital_Dist_AU"] == DBNull.Value ? 0 : Math.Min(nudDistance.Maximum, Convert.ToDecimal(row["Orbital_Dist_AU"]));
            nudGravity.Value = row["Surface_Gravity"] == DBNull.Value ? 0 : Math.Min(nudGravity.Maximum, Convert.ToDecimal(row["Surface_Gravity"]));
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!controllerObj.IsBodyDataValid(
                txtName.Text,
                cmbType.Text,
                nudDistance.Value,
                nudGravity.Value,
                txtAtmosphere.Text))
                return;

            if (!controllerObj.IsBodyNameAvailable(txtName.Text))
            {
                MessageBox.Show("A celestial body with this name already exists.");
                return;
            }

            int result = controllerObj.AddBody(
                txtName.Text,
                cmbType.Text,
                nudDistance.Value,
                nudGravity.Value,
                txtAtmosphere.Text
            );

            if (result > 0)
            {
                MessageBox.Show("Celestial body added successfully.");
                LoadBodies();
                ClearControls();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedBodyID == -1)
            {
                MessageBox.Show("Please select a celestial body first.");
                return;
            }

            if (!controllerObj.IsBodyDataValid(
                txtName.Text,
                cmbType.Text,
                nudDistance.Value,
                nudGravity.Value,
                txtAtmosphere.Text))
                return;

            if (!controllerObj.IsBodyNameAvailable(txtName.Text, selectedBodyID))
            {
                MessageBox.Show("A celestial body with this name already exists.");
                return;
            }

            int result = controllerObj.UpdateBody(
                selectedBodyID,
                txtName.Text,
                cmbType.Text,
                nudDistance.Value,
                nudGravity.Value,
                txtAtmosphere.Text
            );

            if (result > 0)
            {
                MessageBox.Show("Celestial body updated successfully.");
                LoadBodies();
                ClearControls();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedBodyID == -1)
            {
                MessageBox.Show("Please select a celestial body first.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this celestial body?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.Yes)
            {
                int result = controllerObj.DeleteBody(selectedBodyID);

                if (result > 0)
                {
                    MessageBox.Show("Celestial body deleted successfully.");
                    LoadBodies();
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
            dgvBodies.DataSource = controllerObj.SearchBodies(txtSearch.Text, cmbSearchType.Text);

            if (dgvBodies.Columns.Contains("Body_ID"))
                dgvBodies.Columns["Body_ID"].Visible = false;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbSearchType.SelectedIndex = -1;
            LoadBodies();
        }
    }
}
