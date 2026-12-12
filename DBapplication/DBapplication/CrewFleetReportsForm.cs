// Member 2 reports: astronaut roster (by specialization / experience) and fleet + launchpad status
// Uses views: vw_AstronautRosterBySpec, vw_AstronautRoster, vw_FleetStatus,
//             vw_LaunchpadUtilization, vw_FleetStatusSummary
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using static DBapplication.CrewFleetDb;

namespace DBapplication
{
    public class CrewFleetReportsForm : Form
    {
        private readonly TabControl _tabs = new TabControl();
        private readonly List<DataGridView> _grids = new List<DataGridView>();
        private readonly List<string> _views = new List<string>();
        private readonly List<string> _orders = new List<string>();
        private readonly List<string> _files = new List<string>();

        public CrewFleetReportsForm()
        {
            Text = "Crew and fleet reports";
            Size = new Size(1150, 650);
            StartPosition = FormStartPosition.CenterParent;

            FlowLayoutPanel top = new FlowLayoutPanel();
            top.Dock = DockStyle.Top; top.Height = 44; top.Padding = new Padding(6);
            top.Controls.Add(CrewFleetUi.Btn("Refresh", LoadAll));
            top.Controls.Add(CrewFleetUi.Btn("Export this report to CSV", Export));

            _tabs.Dock = DockStyle.Fill;
            AddTab("Roster by specialization", "vw_AstronautRosterBySpec", "Spec_Title", "Astronaut roster by specialization.csv");
            AddTab("Roster by experience",     "vw_AstronautExperienceBands", "Spec_Title", "Astronaut roster by experience.csv");
            AddTab("Astronaut roster",         "vw_AstronautRoster",       "Spec_Title, Years_Experience DESC", "Astronaut roster.csv");
            AddTab("Fleet status",             "vw_FleetStatus",           "Spacecraft_Name", "Fleet status.csv");
            AddTab("Launchpad utilization",    "vw_LaunchpadUtilization",  "Pad_Name", "Launchpad utilization.csv");
            AddTab("Status summary",           "vw_FleetStatusSummary",    "Asset_Type, Status_Value", "Fleet status summary.csv");

            Controls.Add(_tabs);
            Controls.Add(top);
            Load += delegate { CrewFleetUi.Try(LoadAll); };
        }

        private void AddTab(string title, string view, string order, string fileName)
        {
            DataGridView g = CrewFleetUi.Grid();
            TabPage page = new TabPage(title);
            page.Controls.Add(g);
            _tabs.TabPages.Add(page);
            _grids.Add(g); _views.Add(view); _orders.Add(order); _files.Add(fileName);
        }

        private void LoadAll()
        {
            for (int i = 0; i < _grids.Count; i++)
            {
                _grids[i].DataSource = View(_views[i], _orders[i]);
                CrewFleetUi.Hide(_grids[i], "Spec_ID", "Astronaut_ID", "Spacecraft_ID", "Pad_ID");
            }
        }

        private void Export()
        {
            int i = _tabs.SelectedIndex;
            if (i >= 0) CrewFleetUi.ExportCsv(_grids[i], _files[i]);
        }
    }
}
