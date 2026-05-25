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
    public partial class frmUpdateAddTestType: Form
    {
        public frmUpdateAddTestType(int TestTypeID)
        {
            InitializeComponent();
            this.TestTypeID = TestTypeID;
        }
        private clsTestType _TestType;

        public int TestTypeID { get; set; }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _Load()
        {

            lblID.Text = TestTypeID.ToString();
            _TestType = clsTestType.Find(TestTypeID);
            if (_TestType != null)
            {
                txtTitle.Text = _TestType.TestTypeTitle;
                txtDescription.Text = _TestType.TestTypeDescription;
                txtFees.Text = _TestType.TestTypeFees.ToString();
            }
            else
            {
                MessageBox.Show("Test Type not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void txtDescription_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                e.Cancel = true;
                txtDescription.Focus(); // Set focus back to the control
                errorProvider1.SetError(txtDescription, "Description cannot be empty.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtDescription, "");
            }

        }

        private void txtFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFees.Text))
            {
                e.Cancel = true;
                txtFees.Focus(); // Set focus back to the control
                errorProvider1.SetError(txtFees, "Description cannot be empty.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtFees, "");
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
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                e.Cancel = true;
                txtTitle.Focus(); // Set focus back to the control
                errorProvider1.SetError(txtTitle, "Description cannot be empty.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtTitle, "");
            }
        }

        private void frmUpdateAddTestType_Load(object sender, EventArgs e)
        {
            _Load();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                return; // Prevents saving if validation fails
            }
            _TestType.TestTypeTitle = txtTitle.Text.Trim();
            _TestType.TestTypeDescription = txtDescription.Text.Trim();
            _TestType.TestTypeFees = decimal.Parse(txtFees.Text);
            if (_TestType.Save())
            {
                MessageBox.Show("Test Type updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("Failed to update Test Type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
