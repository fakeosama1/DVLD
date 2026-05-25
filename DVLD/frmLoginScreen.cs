using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD.Classes;
using DVLD_BusinessLayer;
namespace DVLD
{
    public partial class frmLoginScreen: Form
    {
        public frmLoginScreen()
        {
            InitializeComponent();
     
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            clsLogin login = clsLogin.ValidLogin(txtUserName.Text, txtPassword.Text);
            if (login != null)
            {
                if (chkRemeberme.Checked)
                {
                    //store username and password
                    clsGlobal.RememberUsernameAndPassword(txtUserName.Text.Trim(), txtPassword.Text.Trim());

                }
                else
                {
                    //store empty username and password
                    clsGlobal.RememberUsernameAndPassword("", "");

                }
                // Login successful
                if (login.IsActive == 0)
                {
                    // Show error for empty fields
                    MessageBox.Show("you are not active contact the admin.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else { 
                    clsCurrentUser.UserID = login.UserID;
                    clsGlobal.CurrentUser = clsUser.Find(login.UserID);
                    frmMain mainForm = new frmMain(this);
                mainForm.Show();
                this.Hide(); }
              
               
            }
          
            else
            {
                // Login failed
                MessageBox.Show("Invalid username or password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserName, "Username cannot be empty");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtUserName, "");
            }
        }
     
        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, "Password cannot be empty");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPassword, "");
            }
        }
    }
}
