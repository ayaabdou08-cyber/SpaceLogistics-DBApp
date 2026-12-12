using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DBapplication
{
    public partial class CrewFleetReportsForm : Form
    {
        Controller controllerObj;
        public CrewFleetReportsForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
            LoadReports();
        }
        private void LoadReports()
        {
            dgvRosterBySpec.DataSource = controllerObj.GetAstronautRosterBySpecialization();
            dgvRoster.DataSource = controllerObj.GetAstronautRoster();
            dgvFleet.DataSource = controllerObj.GetFleetStatus();
            dgvPads.DataSource = controllerObj.GetLaunchpadUtilization();
            dgvSummary.DataSource = controllerObj.GetFleetStatusSummary();

            HideIDColumns(dgvRosterBySpec);
            HideIDColumns(dgvRoster);
            HideIDColumns(dgvFleet);
            HideIDColumns(dgvPads);
            HideIDColumns(dgvSummary);
        }
        private void HideIDColumns(DataGridView grid)
        {
            foreach (string idName in new string[] { "Astronaut_ID", "Spacecraft_ID", "Pad_ID", "Spec_ID" })
            {
                if (grid.Columns.Contains(idName))
                    grid.Columns[idName].Visible = false;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadReports();
        }

        // Exports the grid of the tab that is currently open to a CSV file
        private void btnExport_Click(object sender, EventArgs e)
        {
            DataGridView grid = null;

            switch (tabReports.SelectedIndex)
            {
                case 0: grid = dgvRosterBySpec; break;
                case 1: grid = dgvRoster; break;
                case 2: grid = dgvFleet; break;
                case 3: grid = dgvPads; break;
                case 4: grid = dgvSummary; break;
            }

            if (grid == null || grid.Rows.Count == 0)
            {
                MessageBox.Show("There is nothing to export.");
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "CSV file (*.csv)|*.csv";
            dialog.FileName = "Report_" + DateTime.Today.ToString("yyyy-MM-dd") + ".csv";

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            StringBuilder sb = new StringBuilder();

            List<string> headers = new List<string>();
            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (col.Visible)
                    headers.Add(CsvCell(col.HeaderText));
            }
            sb.AppendLine(string.Join(",", headers));

            foreach (DataGridViewRow row in grid.Rows)
            {
                List<string> cells = new List<string>();
                foreach (DataGridViewColumn col in grid.Columns)
                {
                    if (col.Visible)
                        cells.Add(CsvCell(Convert.ToString(row.Cells[col.Index].Value)));
                }
                sb.AppendLine(string.Join(",", cells));
            }

            File.WriteAllText(dialog.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show("Report exported successfully.");
        }

        private string CsvCell(string text)
        {
            return "\"" + (text ?? "").Replace("\"", "\"\"") + "\"";
        }
    }
}
