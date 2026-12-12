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
    public partial class CrewFleetMenuForm : Form
    {
        public CrewFleetMenuForm()
        {
            InitializeComponent();
        }

        private void btnAstronauts_Click(object sender, EventArgs e)
        {
            new AstronautForm().ShowDialog();
        }
        private void btnSpacecraft_Click(object sender, EventArgs e)
        {
            new SpacecraftForm().ShowDialog();
        }
        private void btnLaunchpads_Click(object sender, EventArgs e)
        {
            new LaunchpadForm().ShowDialog();
        }
        private void btnAvailability_Click(object sender, EventArgs e)
        {
            new AvailabilityForm().ShowDialog();
        }
        private void btnReports_Click(object sender, EventArgs e)
        {
            new CrewFleetReportsForm().ShowDialog();
        }
    }
}
