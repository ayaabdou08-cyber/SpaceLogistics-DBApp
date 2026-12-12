using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace DBapplication
{
    public partial class OutpostReportForm : Form
    {
        Controller controllerObj;
        public OutpostReportForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
            LoadComboBoxes();
        }
        private void LoadComboBoxes()
        {
            cmbReport.Items.Clear();
            cmbReport.Items.AddRange(new string[]
            {
                "Resource availability by outpost",
                "Resources by type (all outposts)",
                "Supply consumption",
                "Life-support conditions (latest reading)",
                "Life-support alerts",
                "Emergency protocols per outpost"
            });
            cmbReport.SelectedIndex = 0;
        }
        private void HideColumns()
        {
            string[] hidden = new string[] { "Outpost_ID", "Protocol_ID", "Cargo_ID", "Alert_Flag", "Response_Steps" };

            foreach (string columnName in hidden)
            {
                if (dgvReport.Columns.Contains(columnName))
                    dgvReport.Columns[columnName].Visible = false;
            }
        }

        // Alerts and active protocols are shown in red
        private void dgvReport_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            string[] columns = new string[] { "Condition_Status", "Alert_Status", "Activation_Status" };
            string[] redValues = new string[] { "ALERT", "ALERT", "Active" };

            for (int i = 0; i < columns.Length; i++)
            {
                if (!dgvReport.Columns.Contains(columns[i]))
                    continue;

                foreach (DataGridViewRow row in dgvReport.Rows)
                {
                    if (Convert.ToString(row.Cells[columns[i]].Value) == redValues[i])
                        row.DefaultCellStyle.BackColor = Color.MistyRose;
                }
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            DataTable dt = null;

            switch (cmbReport.SelectedIndex)
            {
                case 0: dt = controllerObj.GetResourceAvailabilityReport(); break;
                case 1: dt = controllerObj.GetResourcesByTypeReport(); break;
                case 2: dt = controllerObj.GetSupplyConsumptionReport(); break;
                case 3: dt = controllerObj.GetLifeSupportConditionsReport(); break;
                case 4: dt = controllerObj.GetLifeSupportAlertsReport(); break;
                case 5: dt = controllerObj.GetEmergencyProtocolReport(); break;
                default:
                    MessageBox.Show("Please select a report.");
                    return;
            }

            dgvReport.DataSource = dt;
            HideColumns();

            if (dt != null)
                lblSummary.Text = cmbReport.Text + ": " + dt.Rows.Count + " row(s)";
            else
                lblSummary.Text = "";
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            DataTable dt = dgvReport.DataSource as DataTable;

            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Show a report first.");
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "CSV file (*.csv)|*.csv";
            dialog.FileName = cmbReport.Text + ".csv";

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            StringBuilder sb = new StringBuilder();

            List<string> names = new List<string>();
            foreach (DataColumn col in dt.Columns)
                names.Add("\"" + col.ColumnName.Replace("\"", "\"\"") + "\"");
            sb.AppendLine(string.Join(",", names));

            foreach (DataRow row in dt.Rows)
            {
                List<string> values = new List<string>();
                foreach (object item in row.ItemArray)
                    values.Add("\"" + Convert.ToString(item).Replace("\"", "\"\"") + "\"");
                sb.AppendLine(string.Join(",", values));
            }

            File.WriteAllText(dialog.FileName, sb.ToString(), new UTF8Encoding(true));
            MessageBox.Show("Report exported successfully.");
        }
    }
}
