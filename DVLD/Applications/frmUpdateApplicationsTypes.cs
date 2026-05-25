using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_BusinessLayer;
namespace DVLD
{
    public partial class frmUpdateApplicationsTypes : Form
    {
        public frmUpdateApplicationsTypes(int ApplicationsTypesID)
        {
            InitializeComponent();
            this.ApplicationTypeID = ApplicationsTypesID;
        }
        public int ApplicationTypeID { get; set; }
        private clsApplicationTypes _ApplicationType;
        private void _Load()
        {
            lblID.Text = ApplicationTypeID.ToString();
            _ApplicationType = clsApplicationTypes.Find(ApplicationTypeID);
            if (_ApplicationType != null)
            {
                txtTitle.Text = _ApplicationType.ApplicationTypeTitle;
                txtFees.Text = _ApplicationType.ApplicationFees.ToString();
            }
            else
            {
                MessageBox.Show("Application Type not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }



        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmUpdateApplicationsTypes_Load(object sender, EventArgs e)
        {
            _Load();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                return; // Prevents saving if validation fails
            }
            _ApplicationType.ApplicationTypeTitle = txtTitle.Text.Trim();
            _ApplicationType.ApplicationFees = decimal.Parse(txtFees.Text);
            if (_ApplicationType.Save())
            {
                MessageBox.Show("Application Type updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;

            }
            else
            {
                MessageBox.Show("Failed to update Application Type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Prevents the character from being entered
            }
        }

        private void txtTitle_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtTitle.Text))
            {
                e.Cancel = true; // Prevents focus from leaving the control
                txtTitle.Focus(); // Sets focus back to the control
                errorProvider1.SetError(txtTitle, "Title is required.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtTitle, ""); // Clears the error
            }
        }

        private void txtFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFees.Text))
            {
                e.Cancel = true; // Prevents focus from leaving the control
                txtFees.Focus(); // Sets focus back to the control
                errorProvider1.SetError(txtFees, "Fees is required.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtFees, ""); // Clears the error
            }
        }
    }
}
