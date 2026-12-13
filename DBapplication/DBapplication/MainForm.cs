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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            lblWelcome.Text = "Welcome, " + Session.FullName + " (" + Session.RoleName(Session.Role) + ")";
            ApplyRole();
        }

        // Each role only sees the tasks it needs. The menus are grouped by task, not by table.
        private void ApplyRole()
        {
            bool isAdmin = Session.Role == "ADMIN";
            bool isPlanner = Session.Role == "PLANNER";
            bool isOfficer = Session.Role == "OUTPOST_OFFICER";

            grpAdmin.Visible = isAdmin;
            grpCrewFleet.Visible = isAdmin;
            grpPlanning.Visible = isAdmin || isPlanner;
            grpOutposts.Visible = isAdmin || isOfficer;

            // stack the visible groups one under the other
            int y = 150;
            GroupBox[] groups = new GroupBox[] { grpAdmin, grpCrewFleet, grpPlanning, grpOutposts };

            foreach (GroupBox group in groups)
            {
                if (group.Visible)
                {
                    group.Top = y;
                    y += group.Height + 20;
                }
            }
        }

        // ---------- Administration ----------
        private void btnUsers_Click(object sender, EventArgs e)
        {
            new UserManagementForm().ShowDialog();
        }
        private void btnSpecializations_Click(object sender, EventArgs e)
        {
            new SpecializationForm().ShowDialog();
        }
        private void btnBodies_Click(object sender, EventArgs e)
        {
            new CelestialBodyForm().ShowDialog();
        }
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            new AdminDashboardForm().ShowDialog();
        }

        // ---------- Crew and fleet ----------
        private void btnCrewFleet_Click(object sender, EventArgs e)
        {
            new CrewFleetMenuForm().ShowDialog();
        }

        // ---------- Mission planning ----------
        private void btnMissions_Click(object sender, EventArgs e)
        {
            new MissionForm().ShowDialog();
        }
        private void btnCrewAssignment_Click(object sender, EventArgs e)
        {
            new CrewAssignmentForm().ShowDialog();
        }
        private void btnManifests_Click(object sender, EventArgs e)
        {
            new SupplyManifestForm().ShowDialog();
        }
        private void btnCargoItems_Click(object sender, EventArgs e)
        {
            new CargoItemForm().ShowDialog();
        }
        private void btnAvailability_Click(object sender, EventArgs e)
        {
            new AvailabilityForm().ShowDialog();
        }
        private void btnMissionReport_Click(object sender, EventArgs e)
        {
            new MissionReportForm().ShowDialog();
        }
        private void btnCargoReport_Click(object sender, EventArgs e)
        {
            new CargoReportForm().ShowDialog();
        }

        // ---------- Outpost operations ----------
        private void btnOutposts_Click(object sender, EventArgs e)
        {
            new OutpostMenuForm().ShowDialog();
        }

        // ---------- Account ----------
        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            new ChangePasswordForm().ShowDialog();
        }
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
