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
    public partial class SpecializationForm : Form
    {
        Controller controllerObj;
        private int selectedSpecID = -1;
        public SpecializationForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
            LoadSpecializations();
        }
        private void ClearControls()
        {
            txtTitle.Clear();
            txtDescription.Clear();
            txtCert.Clear();

            selectedSpecID = -1;

            dgvSpecializations.ClearSelection();
        }
        private void LoadSpecializations()
        {
            dgvSpecializations.DataSource = controllerObj.GetAllSpecializations();

            if (dgvSpecializations.Columns.Contains("Spec_ID"))
                dgvSpecializations.Columns["Spec_ID"].Visible = false;
        }

        private void dgvSpecializations_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            selectedSpecID = Convert.ToInt32(
                dgvSpecializations.Rows[e.RowIndex].Cells["Spec_ID"].Value);

            DataTable dt = controllerObj.GetSpecializationByID(selectedSpecID);

            if (dt == null || dt.Rows.Count == 0)
                return;

            DataRow row = dt.Rows[0];

            txtTitle.Text = row["Spec_Title"].ToString();
            txtDescription.Text = row["Description"] == DBNull.Value ? "" : row["Description"].ToString();
            txtCert.Text = row["Required_Cert"] == DBNull.Value ? "" : row["Required_Cert"].ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!controllerObj.IsSpecializationDataValid(txtTitle.Text, txtDescription.Text, txtCert.Text))
                return;

            if (!controllerObj.IsSpecializationTitleAvailable(txtTitle.Text))
            {
                MessageBox.Show("A specialization with this title already exists.");
                return;
            }

            int result = controllerObj.AddSpecialization(
                txtTitle.Text,
                txtDescription.Text,
                txtCert.Text
            );

            if (result > 0)
            {
                MessageBox.Show("Specialization added successfully.");
                LoadSpecializations();
                ClearControls();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedSpecID == -1)
            {
                MessageBox.Show("Please select a specialization first.");
                return;
            }

            if (!controllerObj.IsSpecializationDataValid(txtTitle.Text, txtDescription.Text, txtCert.Text))
                return;

            if (!controllerObj.IsSpecializationTitleAvailable(txtTitle.Text, selectedSpecID))
            {
                MessageBox.Show("A specialization with this title already exists.");
                return;
            }

            int result = controllerObj.UpdateSpecialization(
                selectedSpecID,
                txtTitle.Text,
                txtDescription.Text,
                txtCert.Text
            );

            if (result > 0)
            {
                MessageBox.Show("Specialization updated successfully.");
                LoadSpecializations();
                ClearControls();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedSpecID == -1)
            {
                MessageBox.Show("Please select a specialization first.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this specialization?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.Yes)
            {
                int result = controllerObj.DeleteSpecialization(selectedSpecID);

                if (result > 0)
                {
                    MessageBox.Show("Specialization deleted successfully.");
                    LoadSpecializations();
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
            dgvSpecializations.DataSource = controllerObj.SearchSpecializations(txtSearch.Text);

            if (dgvSpecializations.Columns.Contains("Spec_ID"))
                dgvSpecializations.Columns["Spec_ID"].Visible = false;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadSpecializations();
        }
    }
}
