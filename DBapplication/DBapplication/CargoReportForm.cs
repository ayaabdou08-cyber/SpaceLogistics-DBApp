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
    public partial class CargoReportForm : Form
    {
        Controller controllerObj;
        public CargoReportForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
            LoadCargoStatistics();
            LoadManifestStatusStatistics();
            LoadCargoByCategory();
            LoadCargoByStorage();
            LoadCargoReports();
            LoadCargoFilterComboBoxes();
        }
        private void FormatCargoReportsGrid()
        {
            dgvCargoReports.Columns["Manifest_ID"].HeaderText = "Manifest ID";
            dgvCargoReports.Columns["Manifest_Code"].HeaderText = "Manifest Code";
            dgvCargoReports.Columns["Mission_Code"].HeaderText = "Mission Code";
            dgvCargoReports.Columns["Shipment_Status"].HeaderText = "Shipment Status";
            dgvCargoReports.Columns["Cargo_ID"].HeaderText = "Cargo ID";
            dgvCargoReports.Columns["Item_Name"].HeaderText = "Item Name";
            dgvCargoReports.Columns["Category"].HeaderText = "Category";
            dgvCargoReports.Columns["Storage_Req"].HeaderText = "Storage Requirement";
            dgvCargoReports.Columns["Unit_Mass_Kg"].HeaderText = "Unit Mass (kg)";
            dgvCargoReports.Columns["Required_Qty"].HeaderText = "Required Qty";
            dgvCargoReports.Columns["Received_Qty"].HeaderText = "Received Qty";
            dgvCargoReports.Columns["Total_Mass_Kg"].HeaderText = "Total Mass (kg)";
        }
        private void LoadCargoStatistics()
        {
            DataTable dt = controllerObj.GetCargoStatistics();

            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                lblTotalCargoTypes.Text =
                    "Total Cargo Types: " + row["Total_Cargo_Types"].ToString();

                lblTotalManifests.Text =
                    "Total Manifests: " + row["Total_Manifests"].ToString();

                lblTotalRequiredQty.Text =
                    "Total Required Qty: " + row["Total_Required_Qty"].ToString();

                lblTotalRecievedQty.Text =
                    "Total Received Qty: " + row["Total_Received_Qty"].ToString();

                decimal totalMass = Convert.ToDecimal(row["Total_Cargo_Mass"]);

                lblTotalCargoMass.Text =
                    "Total Cargo Mass: " + totalMass.ToString("N2") + " kg";

                lblPendingManifests.Text =
                    "Pending Manifests: " + row["Pending_Manifests"].ToString();
            }
        }
        private void LoadManifestStatusStatistics()
        {
            DataTable dt = controllerObj.GetManifestStatusStatistics();

            if (dt != null)
            {
                // Reset all labels first
                lblPendingCount.Text = "Pending: 0";
                lblLoadedCount.Text = "Loaded: 0";
                lblInTransitCount.Text = "In Transit: 0";
                lblPartiallyRecievedCount.Text = "Partially Received: 0";
                lblDeliveredCount.Text = "Delivered: 0";

                foreach (DataRow row in dt.Rows)
                {
                    string status = row["Shipment_Status"].ToString();
                    string count = row["Manifest_Count"].ToString();

                    switch (status)
                    {
                        case "Pending":
                            lblPendingCount.Text = "Pending: " + count;
                            break;

                        case "Loaded":
                            lblLoadedCount.Text = "Loaded: " + count;
                            break;

                        case "In Transit":
                            lblInTransitCount.Text = "In Transit: " + count;
                            break;

                        case "Partially Received":
                            lblPartiallyRecievedCount.Text = "Partially Received: " + count;
                            break;

                        case "Delivered":
                            lblDeliveredCount.Text = "Delivered: " + count;
                            break;
                    }
                }
            }
        }
        private void LoadCargoByCategory()
        {
            DataTable dt = controllerObj.GetCargoByCategory();

            if (dt != null)
            {
                dgvCargoByCategory.DataSource = dt;

                dgvCargoByCategory.Columns["Category"].HeaderText = "Category";
                dgvCargoByCategory.Columns["Total_Required_Qty"].HeaderText = "Required Qty";
                dgvCargoByCategory.Columns["Total_Received_Qty"].HeaderText = "Received Qty";
                dgvCargoByCategory.Columns["Total_Mass_Kg"].HeaderText = "Total Mass (kg)";

                dgvCargoByCategory.ClearSelection();
            }
        }
        private void LoadCargoByStorage()
        {
            DataTable dt = controllerObj.GetCargoByStorage();

            if (dt != null)
            {
                dgvCargoByStorage.DataSource = dt;

                dgvCargoByStorage.Columns["Storage_Req"].HeaderText = "Storage Requirement";
                dgvCargoByStorage.Columns["Total_Required_Qty"].HeaderText = "Required Qty";
                dgvCargoByStorage.Columns["Total_Received_Qty"].HeaderText = "Received Qty";
                dgvCargoByStorage.Columns["Total_Mass_Kg"].HeaderText = "Total Mass (kg)";

                dgvCargoByStorage.ClearSelection();
            }
        }
        private void LoadCargoReports()
        {
            DataTable dt = controllerObj.GetAllCargoReports();

            if (dt != null)
            {
                dgvCargoReports.DataSource = dt;

                FormatCargoReportsGrid();

                dgvCargoReports.ClearSelection();
            }
        }
        private void LoadCargoFilterComboBoxes()
        {
            // Manifest Status
            cmbManifestStatus.Items.Clear();

            cmbManifestStatus.Items.Add("All Statuses");
            cmbManifestStatus.Items.Add("Pending");
            cmbManifestStatus.Items.Add("Loaded");
            cmbManifestStatus.Items.Add("In Transit");
            cmbManifestStatus.Items.Add("Partially Received");
            cmbManifestStatus.Items.Add("Delivered");

            cmbManifestStatus.SelectedIndex = 0;


            // Cargo Category
            cmbCargoCategory.Items.Clear();

            cmbCargoCategory.Items.Add("All Categories");

            DataTable categories = controllerObj.GetCargoByCategory();

            if (categories != null)
            {
                foreach (DataRow row in categories.Rows)
                {
                    cmbCargoCategory.Items.Add(row["Category"].ToString());
                }
            }

            cmbCargoCategory.SelectedIndex = 0;


            // Storage Requirement
            cmbStorageRequirement.Items.Clear();

            cmbStorageRequirement.Items.Add("All Storage Requirements");

            cmbStorageRequirement.Items.Add("Ambient");
            cmbStorageRequirement.Items.Add("Pressurized");
            cmbStorageRequirement.Items.Add("Refrigerated");
            cmbStorageRequirement.Items.Add("Hazardous");

            cmbStorageRequirement.SelectedIndex = 0;
        }
        private void ApplyCargoFilters()
        {
            DataTable dt = controllerObj.GetCargoReportsByFilters(
                cmbManifestStatus.Text,
                cmbCargoCategory.Text,
                cmbStorageRequirement.Text
            );

            if (dt != null)
            {
                dgvCargoReports.DataSource = dt;

                FormatCargoReportsGrid();

                dgvCargoReports.ClearSelection();
            }
        }

        private void btnApplyCargoFilter_Click(object sender, EventArgs e)
        {
            ApplyCargoFilters();
        }
        private void ResetCargoFilters()
        {
            cmbManifestStatus.SelectedIndex = 0;
            cmbCargoCategory.SelectedIndex = 0;
            cmbStorageRequirement.SelectedIndex = 0;

            LoadCargoReports();
        }

        private void btnResetcargoFilter_Click(object sender, EventArgs e)
        {
            ResetCargoFilters();
        }

    }
}
