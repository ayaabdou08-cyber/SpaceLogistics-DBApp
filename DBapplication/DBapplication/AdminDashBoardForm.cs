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
    public partial class AdminDashboardForm : Form
    {
        Controller controllerObj;
        public AdminDashboardForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
            LoadDashboard();
        }
        private void LoadDashboard()
        {
            dgvUsersPerRole.DataSource = controllerObj.GetUserSummary();
            dgvMissionsByStatus.DataSource = controllerObj.GetMissionsByStatus();
            dgvActivity.DataSource = controllerObj.GetSystemActivity();
            dgvRecentMissions.DataSource = controllerObj.GetRecentMissions();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDashboard();
        }
    }
}
