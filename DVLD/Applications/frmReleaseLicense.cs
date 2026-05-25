using DVLD.Classes;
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
    public partial class frmReleaseLicense : Form
    {
        public frmReleaseLicense(int? LicenseID)
        {
            InitializeComponent();
            if (LicenseID == null)
            {
                _Mode = enMode.Manual;
                ctrDrivingLicenseInfo_WithFilter1.OnLicenseSelected += NewUpdatePersonDataBack;
            }
            else
            {
                LoadDetainInfo();
                _Mode = enMode.OutSoruce;
                _LicenseID = LicenseID.Value;
                lblLicenseID.Text = _LicenseID.ToString();
                ctrDrivingLicenseInfo_WithFilter1.LoadLicense(LicenseID.Value);
                ctrDrivingLicenseInfo_WithFilter1.FilterEnabled = false;
                LoadDetainInfo();

            }
        }
        private clsDetainedReleaseLicense _ReleaseLicense;
        private clsReleaseLicenseApplications _ReleaseApplication;
        private int _LicenseID;
        public enum enMode
        {
            Manual = 1, OutSoruce = 2
        }
        private enMode _Mode;
        private void _TotalFees()
        {
            decimal appFees = 0;
            decimal fees = 0;

            decimal.TryParse(lblApplicationFines.Text, out appFees);
            decimal.TryParse(lblFineFees.Text, out fees);

            lblTotalFees.Text = (appFees + fees).ToString("0.00");

        }
        private void LoadDetainInfo()
        {
            _ReleaseLicense = clsDetainedReleaseLicense.Find(_LicenseID);
            _ReleaseApplication = new clsReleaseLicenseApplications();
            if (_ReleaseLicense != null)
            {
                lblDetainDate.Text = _ReleaseLicense.DetainedDate.ToShortDateString();
                lblCreatedBy.Text = clsUser.Find(_ReleaseLicense.DetainedByUserID).Username;
                lblFineFees.Text = _ReleaseLicense.PaidFines.ToString();
                btnRelease.Enabled = true;
                lblDetainID.Text = _ReleaseLicense.DetainedID.ToString();
                lblApplicationFines.Text = _ReleaseApplication.PaidFees.ToString();
                _TotalFees();
            }
            else
            {
                MessageBox.Show("This License is not detained");
                btnRelease.Enabled = false;
            }


        }
        private void NewUpdatePersonDataBack( int LicenseID)
        {
            this._LicenseID = LicenseID;
            lblLicenseID.Text = _LicenseID.ToString();
            llShowLicenseHistory.Enabled = true;
            if (!clsLicense.isLicenseDetained(_LicenseID))
            {
                btnRelease.Enabled = false;
                MessageBox.Show("This License is not detained");
                return;
            }
           
            
                LoadDetainInfo();
                btnRelease.Enabled = true;
            



        }
        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmDriverLicenseInfo frm = new frmDriverLicenseInfo(_LicenseID);
            frm.ShowDialog();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowDriverLicenseHistory frm = new frmShowDriverLicenseHistory(clsDriver.Find(clsLicense.Find(_LicenseID).DriverID).PersonID);
            frm.ShowDialog();
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {

        }

        private void btnRelease_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to Release License?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            _ReleaseApplication = new clsReleaseLicenseApplications();
            _ReleaseApplication.applicationPersonID = clsDriver.Find(clsLicense.Find(_LicenseID).DriverID).PersonID;
            if (!_ReleaseApplication.Save())
            {
                MessageBox.Show("Error in saving the Release Application");
                return;
            }
            lblReleaseApplicationID.Text = _ReleaseApplication.ApplicationID.ToString();
            _ReleaseLicense.RelaseApplicationsID = _ReleaseApplication.ApplicationID;
            _ReleaseLicense.ReleasedByUserID = (short)clsGlobal.CurrentUser.UserID;
            _ReleaseLicense.ReleasedDate = DateTime.Now;
            if (_ReleaseLicense.Save())
            {

                MessageBox.Show("The OldLicense released successfully");
                btnRelease.Enabled = false;
                ctrDrivingLicenseInfo_WithFilter1.LoadLicense(_LicenseID);
                ctrDrivingLicenseInfo_WithFilter1.FilterEnabled = false;
                llShowLicenseInfo.Enabled = true;
            }
            else
            {
                MessageBox.Show("Error in releasing the license");

            }
        }
    }
}
