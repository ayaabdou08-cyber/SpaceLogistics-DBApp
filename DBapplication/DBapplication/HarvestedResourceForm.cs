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
    public partial class HarvestedResourceForm : Form
    {
        Controller controllerObj;
        private int selectedResourceID = -1;
        public HarvestedResourceForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
            LoadComboBoxes();
            LoadResources();
        }
        private void ClearControls()
        {
            txtSite.Clear();

            cmbOutpost.SelectedIndex = -1;
            cmbResourceType.SelectedIndex = -1;
            cmbUnit.SelectedIndex = -1;
            cmbRecordedBy.SelectedIndex = -1;

            nudQuantity.Value = 1;
            dtpCollected.Value = DateTime.Now;

            selectedResourceID = -1;

            dgvResources.ClearSelection();
        }
        private void LoadComboBoxes()
        {
            string[] resourceTypes = new string[]
            {
                "Water Ice", "Oxygen", "Hydrogen", "Methane", "Ethane", "Nitrogen", "Carbon Dioxide",
                "Ammonia", "Helium-3", "Regolith", "Iron Ore", "Nickel", "Silicon"
            };

            string[] units = new string[] { "kg", "t", "L", "m3" };

            // Outposts (name shown, ID kept behind it) - two separate tables so the two boxes work independently
            cmbOutpost.DataSource = controllerObj.GetOutposts();
            cmbOutpost.DisplayMember = "Outpost_Name";
            cmbOutpost.ValueMember = "Outpost_ID";
            cmbOutpost.SelectedIndex = -1;

            cmbSearchOutpost.DataSource = controllerObj.GetOutposts();
            cmbSearchOutpost.DisplayMember = "Outpost_Name";
            cmbSearchOutpost.ValueMember = "Outpost_ID";
            cmbSearchOutpost.SelectedIndex = -1;

            // Officers who record the harvest
            cmbRecordedBy.DataSource = controllerObj.GetOutpostOfficers();
            cmbRecordedBy.DisplayMember = "Full_Name";
            cmbRecordedBy.ValueMember = "User_ID";
            cmbRecordedBy.SelectedIndex = -1;

            cmbResourceType.Items.Clear();
            cmbResourceType.Items.AddRange(resourceTypes);
            cmbResourceType.SelectedIndex = -1;

            cmbSearchType.Items.Clear();
            cmbSearchType.Items.AddRange(resourceTypes);
            cmbSearchType.SelectedIndex = -1;

            cmbUnit.Items.Clear();
            cmbUnit.Items.AddRange(units);
            cmbUnit.SelectedIndex = -1;

            // Limits
            nudQuantity.Minimum = 0.01M;
            nudQuantity.Maximum = 1000000000M;
            nudQuantity.Increment = 1M;
            nudQuantity.Value = 1M;

            dtpCollected.MinDate = new DateTime(2000, 1, 1);
            dtpCollected.Value = DateTime.Now;
        }
        private void LoadResources()
        {
            dgvResources.DataSource = controllerObj.GetAllHarvestedResources();
            HideColumns();
        }
        private void HideColumns()
        {
            string[] hidden = new string[] { "Resource_ID", "Outpost_ID", "Recorded_By" };

            foreach (string columnName in hidden)
            {
                if (dgvResources.Columns.Contains(columnName))
                    dgvResources.Columns[columnName].Visible = false;
            }
        }

        private void dgvResources_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            selectedResourceID = Convert.ToInt32(
                dgvResources.Rows[e.RowIndex].Cells["Resource_ID"].Value);

            DataTable dt = controllerObj.GetHarvestedResourceByID(selectedResourceID);

            if (dt == null || dt.Rows.Count == 0)
                return;

            DataRow row = dt.Rows[0];

            txtSite.Text = row["Collection_Site"].ToString();

            cmbOutpost.SelectedValue = Convert.ToInt32(row["Outpost_ID"]);
            cmbResourceType.SelectedItem = row["Resource_Type"].ToString();
            cmbUnit.SelectedItem = row["Unit_Measure"].ToString().Trim();
            cmbRecordedBy.SelectedValue = Convert.ToInt32(row["Recorded_By"]);

            decimal quantity = Convert.ToDecimal(row["Quantity"]);
            nudQuantity.Value = Math.Min(nudQuantity.Maximum, Math.Max(nudQuantity.Minimum, quantity));
            dtpCollected.Value = Convert.ToDateTime(row["Collection_Dt"]);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!controllerObj.IsHarvestedResourceDataValid(
                Convert.ToInt32(cmbOutpost.SelectedValue),
                cmbResourceType.Text,
                nudQuantity.Value,
                cmbUnit.Text,
                txtSite.Text,
                Convert.ToInt32(cmbRecordedBy.SelectedValue)))
                return;

            int result = controllerObj.AddHarvestedResource(
                cmbResourceType.Text,
                nudQuantity.Value,
                cmbUnit.Text,
                txtSite.Text.Trim(),
                dtpCollected.Value,
                Convert.ToInt32(cmbOutpost.SelectedValue),
                Convert.ToInt32(cmbRecordedBy.SelectedValue)
            );

            if (result > 0)
            {
                MessageBox.Show("Harvested resource recorded successfully.");
                LoadResources();
                ClearControls();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedResourceID == -1)
            {
                MessageBox.Show("Please select a record first.");
                return;
            }

            if (!controllerObj.IsHarvestedResourceDataValid(
                Convert.ToInt32(cmbOutpost.SelectedValue),
                cmbResourceType.Text,
                nudQuantity.Value,
                cmbUnit.Text,
                txtSite.Text,
                Convert.ToInt32(cmbRecordedBy.SelectedValue)))
                return;

            int result = controllerObj.UpdateHarvestedResource(
                selectedResourceID,
                cmbResourceType.Text,
                nudQuantity.Value,
                cmbUnit.Text,
                txtSite.Text.Trim(),
                dtpCollected.Value,
                Convert.ToInt32(cmbOutpost.SelectedValue),
                Convert.ToInt32(cmbRecordedBy.SelectedValue)
            );

            if (result > 0)
            {
                MessageBox.Show("Harvested resource updated successfully.");
                LoadResources();
                ClearControls();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedResourceID == -1)
            {
                MessageBox.Show("Please select a record first.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this record?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.Yes)
            {
                int result = controllerObj.DeleteHarvestedResource(selectedResourceID);

                if (result > 0)
                {
                    MessageBox.Show("Record deleted successfully.");
                    LoadResources();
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
            dgvResources.DataSource = controllerObj.SearchHarvestedResources(
                Convert.ToInt32(cmbSearchOutpost.SelectedValue),
                cmbSearchType.Text
            );
            HideColumns();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            cmbSearchOutpost.SelectedIndex = -1;
            cmbSearchType.SelectedIndex = -1;
            LoadResources();
        }
    }
}