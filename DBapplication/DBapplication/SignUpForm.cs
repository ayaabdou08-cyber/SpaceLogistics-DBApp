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
    public partial class SignUpForm : Form
    {
        Controller controllerObj;
        public SignUpForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
            LoadComboBoxes();
        }
        private void LoadComboBoxes()
        {
            // Only these two roles can register themselves. Admins are created by another admin.
            cmbRole.Items.Clear();
            cmbRole.Items.AddRange(new string[]
            {
        "Planner",
        "Outpost officer"
            });
            cmbRole.SelectedIndex = 0;
        }
        private string GetRoleCode()
        {
            if (cmbRole.SelectedIndex == 0)
                return "PLANNER";
            if (cmbRole.SelectedIndex == 1)
                return "OUTPOST_OFFICER";
            return "";
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            string role = GetRoleCode();

            cmbDetail.Items.Clear();
            cmbDetail.Text = "";

            if (role == "PLANNER")
            {
                lblDetail.Text = "Planning division";
                cmbDetail.Items.AddRange(new string[]
                {
            "Deep Space Logistics",
            "Orbital Trajectory Div",
            "Lunar & Mars Operations",
            "Cargo & Manifest Div",
            "Crew Scheduling Div"
                });
            }
            else if (role == "OUTPOST_OFFICER")
            {
                lblDetail.Text = "Assigned shift";
                cmbDetail.Items.AddRange(new string[]
                {
            "Alpha Shift (00:00-08:00)",
            "Beta Shift (08:00-16:00)",
            "Gamma Shift (16:00-00:00)"
                });
            }
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            string role = GetRoleCode();

            if (!controllerObj.IsUserDataValid(txtFullName.Text, txtEmail.Text, role, cmbDetail.Text))
                return;

            if (!controllerObj.IsEmailAvailable(txtEmail.Text))
            {
                MessageBox.Show("An account with this email already exists.");
                return;
            }

            if (!controllerObj.IsPasswordStrong(txtPassword.Text))
                return;

            if (txtPassword.Text != txtConfirm.Text)
            {
                MessageBox.Show("The two passwords do not match.");
                return;
            }

            int result = controllerObj.SignUp(
                txtFullName.Text,
                txtEmail.Text,
                txtPassword.Text,
                role,
                cmbDetail.Text
            );

            if (result > 0)
            {
                MessageBox.Show("Account created successfully. You can sign in now.");
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
