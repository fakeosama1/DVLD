using DVLD_BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    public partial class frmChangePassword : Form
    {
   
        private int _UserID;
        public frmChangePassword(int UserID)
        {
            InitializeComponent();
          
            _UserID = UserID;
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            ctrUserDetails1.TheUserDetails(_UserID);
            person_details1.Person_details_Load(clsUser.Find(_UserID).PersonID);

        }

        private void txtCurrentPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtCurrentPassword.Text))
            {
                e.Cancel = true; // Prevents focus from leaving the control
                txtCurrentPassword.Focus(); // Sets focus back to the control
                errorProvider1.SetError(txtCurrentPassword, "Current Password is required.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtCurrentPassword, ""); // Clears the error
                if (!clsUser.isPasswordCorrect(_UserID, txtCurrentPassword.Text))
                {
                    e.Cancel = true; // Prevents focus from leaving the control
                    txtConfirmPassword.Focus(); // Sets focus back to the control
                    errorProvider1.SetError(txtCurrentPassword, "Password is wrong");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider1.SetError(txtCurrentPassword, ""); // Clears the error
                }
            }
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (txtConfirmPassword.Text == txtCurrentPassword.Text)
            {
                e.Cancel = true;
                txtPassword.Focus();
                errorProvider1.SetError(txtPassword, "New Password must be different from Current Password.");
            }
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                e.Cancel = true; // Prevents focus from leaving the control
                txtPassword.Focus(); // Sets focus back to the control
                errorProvider1.SetError(txtPassword, "Password is required.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPassword, ""); // Clears the error
                if (txtConfirmPassword.Text == txtCurrentPassword.Text)
                {
                    e.Cancel = true;
                    txtPassword.Focus();
                    errorProvider1.SetError(txtPassword, "New Password must be different from Current Password.");
                }
            }
        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtConfirmPassword.Text))
            {
                e.Cancel = true; // Prevents focus from leaving the control
                txtPassword.Focus(); // Sets focus back to the control
                errorProvider1.SetError(txtConfirmPassword, "is required.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtConfirmPassword, ""); // Clears the error
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
            if (txtConfirmPassword.Text != txtPassword.Text)
            {
                MessageBox.Show("Passwords do not match. Please try again.");
                return;
            }

            if (clsUser.ChangePassword(_UserID, txtPassword.Text))
            {
                MessageBox.Show("Password changed successfully.");
            
            }
            else
            {
                MessageBox.Show("Failed to change password. Please try again.");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
