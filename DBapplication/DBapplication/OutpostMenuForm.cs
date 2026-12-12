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
    public partial class OutpostMenuForm : Form
    {
        public OutpostMenuForm()
        {
            InitializeComponent();
        }

        private void btnOutposts_Click(object sender, EventArgs e)
        {
            new OutpostForm().Show();
        }

        private void btnResources_Click(object sender, EventArgs e)
        {
            new HarvestedResourceForm().Show();
        }

        private void btnCargo_Click(object sender, EventArgs e)
        {
            new ReceiveCargoForm().Show();
        }

        private void btnLifeSupport_Click(object sender, EventArgs e)
        {
            new LifeSupportForm().Show();
        }

        private void btnEmergency_Click(object sender, EventArgs e)
        {
            new EmergencyProtocolForm().Show();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            new OutpostReportForm().Show();
        }
    }
}