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
    public partial class LoginForm : Form
    {
        Controller controllerObj;
        public LoginForm()
        {
            InitializeComponent();
            controllerObj = new Controller();
            this.AcceptButton = btnLogin;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || txtPassword.Text == "")
            {
                MessageBox.Show("Please enter your email and password.");
                return;
            }

            DataTable dt = controllerObj.Login(txtEmail.Text, txtPassword.Text);

            if (dt == null)
                return;

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Wrong email or password.");
                txtPassword.Clear();
                return;
            }

            DataRow row = dt.Rows[0];

            if (row["Account_Status"].ToString() != "Active")
            {
                MessageBox.Show("This account is inactive. Please contact an administrator.");
                txtPassword.Clear();
                return;
            }

            Session.Start(
                Convert.ToInt32(row["User_ID"]),
                row["Full_Name"].ToString(),
                row["Role_Type"].ToString()
            );

            this.Hide();
            new MainForm().ShowDialog();

            // the main window was closed: the user signed out
            Session.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            this.Show();
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            this.Hide();
            new SignUpForm().ShowDialog();
            this.Show();
        }
    }
}

