using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_BusinessLayer;
using System.IO;
using DVLD.Properties;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace DVLD.Controls
{
    public partial class ctrDrivingLicenseInfo_WithFilter : UserControl
    {
        public ctrDrivingLicenseInfo_WithFilter()
        {
            InitializeComponent();
        }
        // Define a custom event handler delegate with parameters
        public event Action<int> OnLicenseSelected;
        // Create a protected method to raise the event with a parameter
        protected virtual void LicenseSelected(int LicenseID)
        {
            Action<int> handler = OnLicenseSelected;
            if (handler != null)
            {
                handler(LicenseID); // Raise the event with the parameter
            }
        }


        private bool _FilterEnabled = true;

        public bool FilterEnabled
        {
            get
            {
                return _FilterEnabled;
            }
            set
            {
                _FilterEnabled = value;
                gbFindLicense.Enabled = _FilterEnabled;
            }
        }
        private int _LicenseID;
        public int LicenseID
        {
            get { return ctrDrivingLicenseInfo1.LicenseID; }
        }
        public clsLicense SelectedLicenseInfo
        { get { return ctrDrivingLicenseInfo1.SelectedLicenseInfo; } }
        public void LoadLicense(int LicenseID) { 
        
            txtSearch.Text = LicenseID.ToString();
         
            ctrDrivingLicenseInfo1.Driver_Details_Load(LicenseID);
            _LicenseID = ctrDrivingLicenseInfo1.LicenseID;
            if (OnLicenseSelected != null && FilterEnabled)
                // Raise the event with a parameter
                OnLicenseSelected(_LicenseID);


        }
     

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Please correct the errors and try again.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _LicenseID = int.Parse(txtSearch.Text);
            LoadLicense(_LicenseID);


        }
        //public void DisableSearchFilter() { 
        //gbFindLicense.Enabled = false;


        //}

        private void ctrDrivingLicenseInfo_WithFilter_Load(object sender, EventArgs e)
        {

        }

        private void txtSearch_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtSearch.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtSearch, "This field is required!");
            }
            else
            {
                //e.Cancel = false;
                errorProvider1.SetError(txtSearch, null);
            }
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);


            // Check if the pressed key is Enter (character code 13)
            if (e.KeyChar == (char)13)
            {

                btnSearch.PerformClick();
            }
        }
    }
}

//