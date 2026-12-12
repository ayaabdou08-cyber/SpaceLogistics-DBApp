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
    public partial class CargoItemForm : Form
    {
        Controller controllerObj;
        private int selectedCargoID = -1;
        public CargoItemForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
            LoadComboBoxes();
            LoadCargoItems();
        }
        private void ClearControls()
        {
            txtCargoID.Clear();
            txtItemName.Clear();
            cmbCategory.SelectedIndex = -1;
            nudUnitMass.Value = 0.01m;
            cmbStorageReq.SelectedIndex = -1;

            selectedCargoID = -1;
            dgvCargoItems.ClearSelection();
        }
        private void LoadComboBoxes()
        {
            cmbStorageReq.Items.Clear();

            cmbStorageReq.Items.AddRange(new string[]
            {
             "Ambient",
             "Pressurized",
             "Refrigerated",
             "Hazardous"
            });

            cmbStorageReq.SelectedIndex = -1;
        }
        private void LoadCargoItems()
        {
            dgvCargoItems.DataSource = controllerObj.GetAllCargoItems();
        }

        private void dgvCargoItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            selectedCargoID = Convert.ToInt32(
                dgvCargoItems.Rows[e.RowIndex].Cells["Cargo_ID"].Value
            );

            DataTable dt = controllerObj.GetCargoItemByID(selectedCargoID);

            if (dt == null || dt.Rows.Count == 0)
                return;

            DataRow row = dt.Rows[0];

            txtCargoID.Text = row["Cargo_ID"].ToString();
            txtItemName.Text = row["Item_Name"].ToString();

            cmbCategory.Text = row["Category"].ToString();

            nudUnitMass.Value = Convert.ToDecimal(row["Unit_Mass_Kg"]);

            cmbStorageReq.SelectedItem = row["Storage_Req"].ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtItemName.Text.Trim();
            string category = cmbCategory.Text.Trim();
            decimal unitMass = nudUnitMass.Value;

            if (cmbStorageReq.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a storage requirement.");
                return;
            }

            string storageReq = cmbStorageReq.SelectedItem.ToString();

            // Validate data
            if (!controllerObj.IsCargoItemDataValid(name, category, unitMass, storageReq))
            {
                MessageBox.Show("Please enter valid cargo information.");
                return;
            }

            // Check item name uniqueness
            if (!controllerObj.IsCargoNameAvailable(name))
            {
                MessageBox.Show("This cargo item name already exists.");
                return;
            }

            int result = controllerObj.AddCargoItem(name, category, unitMass, storageReq);

            if (result > 0)
            {
                MessageBox.Show("Cargo item added successfully.");

                LoadCargoItems();
                ClearControls();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedCargoID == -1)
            {
                MessageBox.Show("Please select a cargo item from the grid first.");
                return;
            }

            string name = txtItemName.Text.Trim();
            string category = cmbCategory.Text.Trim();
            decimal unitMass = nudUnitMass.Value;

            if (cmbStorageReq.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a storage requirement.");
                return;
            }

            string storageReq = cmbStorageReq.SelectedItem.ToString();

            if (!controllerObj.IsCargoItemDataValid(name, category, unitMass, storageReq))
            {
                MessageBox.Show("Please enter valid cargo information.");
                return;
            }

            if (!controllerObj.IsCargoNameAvailable(name, selectedCargoID))
            {
                MessageBox.Show("Another cargo item already uses this name.");
                return;
            }

            int result = controllerObj.UpdateCargoItem(
                selectedCargoID, name, category, unitMass, storageReq
            );

            if (result > 0)
            {
                MessageBox.Show("Cargo item updated successfully.");
                LoadCargoItems();
                ClearControls();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCargoID == -1)
            {
                MessageBox.Show("Please select a cargo item from the grid first.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this cargo item?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes)
                return;

            int result = controllerObj.DeleteCargoItem(selectedCargoID);

            if (result > 0)
            {
                MessageBox.Show("Cargo item deleted successfully.");
                LoadCargoItems();
                ClearControls();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearControls();
        }
    }
}
