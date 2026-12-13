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
    public partial class ChangePasswordForm : Form
    {
        Controller controllerObj;
        public ChangePasswordForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            if (txtCurrent.Text == "")
            {
                MessageBox.Show("Please enter your current password.");
                return;
            }

            if (!controllerObj.IsPasswordStrong(txtNew.Text))
                return;

            if (txtNew.Text != txtConfirm.Text)
            {
                MessageBox.Show("The two new passwords do not match.");
                return;
            }

            if (txtNew.Text == txtCurrent.Text)
            {
                MessageBox.Show("The new password must be different from the current one.");
                return;
            }

            int result = controllerObj.ChangePassword(Session.UserID, txtCurrent.Text, txtNew.Text);

            if (result > 0)
            {
                MessageBox.Show("Password changed successfully.");
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

