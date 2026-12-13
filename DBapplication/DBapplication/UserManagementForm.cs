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
    public partial class UserManagementForm : Form
    {
        Controller controllerObj;
        private int selectedUserID = -1;
        public UserManagementForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
            LoadComboBoxes();
            LoadUsers();
        }
        private void ClearControls()
        {
            txtFullName.Clear();
            txtEmail.Clear();
            txtPassword.Clear();

            cmbRole.Enabled = true;
            cmbRole.SelectedIndex = -1;
            cmbDetail.Text = "";

            selectedUserID = -1;

            dgvUsers.ClearSelection();
        }
        private string GetRoleCode(int index)
        {
            if (index == 0)
                return "ADMIN";
            if (index == 1)
                return "PLANNER";
            if (index == 2)
                return "OUTPOST_OFFICER";
            return "";
        }
        private int GetRoleIndex(string roleCode)
        {
            if (roleCode == "ADMIN")
                return 0;
            if (roleCode == "PLANNER")
                return 1;
            if (roleCode == "OUTPOST_OFFICER")
                return 2;
            return -1;
        }
        private void LoadComboBoxes()
        {
            string[] roles = new string[]
            {
        "Admin",
        "Planner",
        "Outpost officer"
            };

            cmbRole.Items.Clear();
            cmbRole.Items.AddRange(roles);
            cmbRole.SelectedIndex = -1;

            cmbSearchRole.Items.Clear();
            cmbSearchRole.Items.AddRange(roles);
            cmbSearchRole.SelectedIndex = -1;

            string[] statuses = new string[]
            {
        "Active",
        "Inactive"
            };

            cmbSearchStatus.Items.Clear();
            cmbSearchStatus.Items.AddRange(statuses);
            cmbSearchStatus.SelectedIndex = -1;
        }
        private void LoadUsers()
        {
            dgvUsers.DataSource = controllerObj.GetAllUsers();

            if (dgvUsers.Columns.Contains("User_ID"))
                dgvUsers.Columns["User_ID"].Visible = false;
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            string role = GetRoleCode(cmbRole.SelectedIndex);

            cmbDetail.Items.Clear();

            if (role == "ADMIN")
            {
                lblDetail.Text = "Admin clearance";
                cmbDetail.Items.AddRange(new string[]
                {
            "Level-2 System Support",
            "Level-3 Audit & Access",
            "Level-3 Security Ops",
            "Level-4 Fleet Command"
                });
            }
            else if (role == "PLANNER")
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

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            selectedUserID = Convert.ToInt32(
                dgvUsers.Rows[e.RowIndex].Cells["User_ID"].Value);

            DataTable dt = controllerObj.GetUserByID(selectedUserID);

            if (dt == null || dt.Rows.Count == 0)
                return;

            DataRow row = dt.Rows[0];
            string role = row["Role_Type"].ToString();

            txtFullName.Text = row["Full_Name"].ToString();
            txtEmail.Text = row["Email"].ToString();
            txtPassword.Clear();

            // the role of an existing user cannot be changed
            cmbRole.SelectedIndex = GetRoleIndex(role);
            cmbRole.Enabled = false;

            if (role == "ADMIN")
                cmbDetail.Text = row["Admin_Clearance"].ToString();
            else if (role == "PLANNER")
                cmbDetail.Text = row["Planning_Division"].ToString();
            else
                cmbDetail.Text = row["Assigned_Shift"].ToString();
        }

        // Inactive accounts are shown in grey
        private void dgvUsers_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvUsers.Rows)
            {
                if (row.Cells["Account_Status"].Value != null && row.Cells["Account_Status"].Value.ToString() == "Inactive")
                    row.DefaultCellStyle.ForeColor = Color.Gray;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (selectedUserID != -1)
            {
                MessageBox.Show("A user is selected. Press Clear first to create a new user.");
                return;
            }

            string role = GetRoleCode(cmbRole.SelectedIndex);

            if (!controllerObj.IsUserDataValid(txtFullName.Text, txtEmail.Text, role, cmbDetail.Text))
                return;

            if (!controllerObj.IsEmailAvailable(txtEmail.Text))
            {
                MessageBox.Show("An account with this email already exists.");
                return;
            }

            if (!controllerObj.IsPasswordStrong(txtPassword.Text))
                return;

            int result = controllerObj.CreateUser(
                txtFullName.Text,
                txtEmail.Text,
                txtPassword.Text,
                role,
                cmbDetail.Text
            );

            if (result > 0)
            {
                MessageBox.Show("User created successfully.");
                LoadUsers();
                ClearControls();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedUserID == -1)
            {
                MessageBox.Show("Please select a user first.");
                return;
            }

            string role = GetRoleCode(cmbRole.SelectedIndex);

            if (!controllerObj.IsUserDataValid(txtFullName.Text, txtEmail.Text, role, cmbDetail.Text))
                return;

            if (!controllerObj.IsEmailAvailable(txtEmail.Text, selectedUserID))
            {
                MessageBox.Show("An account with this email already exists.");
                return;
            }

            int result = controllerObj.UpdateUser(
                selectedUserID,
                txtFullName.Text,
                txtEmail.Text,
                role,
                cmbDetail.Text
            );

            if (result > 0)
            {
                MessageBox.Show("User updated successfully.");
                LoadUsers();
                ClearControls();
            }
        }

        private void btnActivate_Click(object sender, EventArgs e)
        {
            if (selectedUserID == -1)
            {
                MessageBox.Show("Please select a user first.");
                return;
            }

            int result = controllerObj.SetAccountStatus(selectedUserID, "Active");

            if (result > 0)
            {
                MessageBox.Show("Account activated successfully.");
                LoadUsers();
                ClearControls();
            }
        }

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            if (selectedUserID == -1)
            {
                MessageBox.Show("Please select a user first.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to deactivate this account? The user will not be able to sign in.",
                "Confirm Deactivate",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.Yes)
            {
                int result = controllerObj.SetAccountStatus(selectedUserID, "Inactive");

                if (result > 0)
                {
                    MessageBox.Show("Account deactivated successfully.");
                    LoadUsers();
                    ClearControls();
                }
            }
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            if (selectedUserID == -1)
            {
                MessageBox.Show("Please select a user first.");
                return;
            }

            if (!controllerObj.IsPasswordStrong(txtPassword.Text))
                return;

            int result = controllerObj.ResetPassword(selectedUserID, txtPassword.Text);

            if (result > 0)
            {
                MessageBox.Show("Password reset successfully.");
                txtPassword.Clear();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearControls();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            dgvUsers.DataSource = controllerObj.SearchUsers(
                txtSearchName.Text,
                GetRoleCode(cmbSearchRole.SelectedIndex),
                cmbSearchStatus.Text
            );

            if (dgvUsers.Columns.Contains("User_ID"))
                dgvUsers.Columns["User_ID"].Visible = false;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearchName.Clear();
            cmbSearchRole.SelectedIndex = -1;
            cmbSearchStatus.SelectedIndex = -1;
            LoadUsers();
        }
    }
}
