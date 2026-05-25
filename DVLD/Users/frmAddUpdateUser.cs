using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_BusinessLayer;
namespace DVLD.Users
{
    public partial class frmAddUpdateUser : Form
    {
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;
        private clsUser _user;

        public frmAddUpdateUser(int UserID)
        {
            InitializeComponent();
            this.UserID = UserID;
           person_details_WithFilter1.DataBack += NewUpdatePersonDataBack;
            if (UserID == -1)
            {
                _Mode = enMode.AddNew;

            }
            else
            {
                _Mode = enMode.Update;
            }
        }
        public int PersonID { get; set; }
        public int UserID { get; set; }
        private void btnNext_Click(object sender, EventArgs e)
        {
            if(_Mode == enMode.Update)
            {
                btnSave.Enabled = true;
                tpLoginInfo.Enabled = true;
                tcAddUpdateUser.SelectedTab = tpLoginInfo;
                return;
            }
            if (!clsPerson.IsExist(PersonID))
            {
                MessageBox.Show("The Person is not found");
                person_details_WithFilter1.Focus();
            }
          
            else if (clsUser.IsExistByPersonID(PersonID))
            {
                MessageBox.Show("The Person already a user");
                person_details_WithFilter1.Focus();
                
            }
            else
            {
                btnSave.Enabled = true;
                tpLoginInfo.Enabled = true;
                tcAddUpdateUser.SelectedTab = tpLoginInfo;
            }
        }


        private void NewUpdatePersonDataBack(object sender, int PersonID)
        {
            this.PersonID = PersonID;

        }
        private void _LoadData()
        {
            if (_Mode == enMode.AddNew)
            {
                _user = new clsUser();
                lblMode.Text = "Add New User";

                return;
            }
            _user = clsUser.Find(UserID);
            if (_user == null)
            {
                MessageBox.Show("The User is not found");
                this.Close();
                return;
            }

            lblMode.Text = "Update User";
            lblUserID.Text = _user.UserID.ToString();
            txtUsername.Text = _user.Username;
            this.PersonID = _user.PersonID;
            person_details_WithFilter1.LoadPersonDetailsByOuterSource(PersonID);
            cbIsActive.Checked = (_user.IsActive == 1) ? true : false;


        }

        private void txtUsername_Validating(object sender, CancelEventArgs e)
        {

            if (string.IsNullOrEmpty(txtUsername.Text))
            {
                e.Cancel = true; // Prevents focus from leaving the control
                txtUsername.Focus(); // Sets focus back to the control
                errorProvider1.SetError(txtUsername, "Username is required.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtUsername, ""); // Clears the error
            }
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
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
            }
        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtConfirmPassword.Text))
            {
                e.Cancel = true; // Prevents focus from leaving the control
                txtConfirmPassword.Focus(); // Sets focus back to the control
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
            if (txtConfirmPassword.Text != txtPassword.Text)
            {
               

                MessageBox.Show("Passwords do not match. Please try again.");
                return;
            }
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            _user.Username = txtUsername.Text.Trim();
            _user.Password = txtPassword.Text.Trim();
            _user.IsActive = (cbIsActive.Checked) ? (byte)1 : (byte)0;
            _user.PersonID = PersonID;

            if (_user.Save())
            {
                MessageBox.Show("User saved successfully.");
                this.DialogResult = DialogResult.OK;
           lblUserID.Text = _user.UserID.ToString();
              
            }
            else
            {
                MessageBox.Show("Error saving user. Please try again.");
            }
        }

        private void frmAddUpdateUser_Load(object sender, EventArgs e)
        {
            _LoadData();
            tpLoginInfo.Enabled = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
