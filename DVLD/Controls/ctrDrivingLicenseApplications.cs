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
using DVLD.People;
namespace DVLD.Controls
{
    [System.ComponentModel.ToolboxItem(true)]
    public partial class ctrDrivingLicenseApplications: UserControl
    {
        public ctrDrivingLicenseApplications()
        {
            InitializeComponent();
        }
        private int _personID;
        private clsLocalDrivingLicnseApplications _LDLA;
        private int _License;

        //private enum enApplicationStatus
        //{
        //    New = 1,
        //    Cancelled = 2,
        //    Completed = 3
        //}
        //   private enApplicationStatus _ApplicationStatus;
        public void LoadApplicationsPerson(int DVLA)
        {
            byte TestPassed = 0;
            _LDLA = clsLocalDrivingLicnseApplications.Find(DVLA);
            if (_LDLA != null)
            {

                clsTest.TestsPassed(DVLA, ref TestPassed);


                _personID = _LDLA.applicationPersonID;
                lblApplyLicense.Text = clsLicenseClasses.Find(_LDLA.LicenseClassID).ClassName;
                lblPassedTests.Text = TestPassed.ToString() + "/3";
                LblDate.Text = _LDLA.ApplicationDate.ToShortDateString();
                lblStatus.Text = _LDLA.ApplicationStatus.ToString();
                lblStatus.Text = _LDLA.ApplicationStatus.ToString();
                lblFees.Text = _LDLA.PaidFees.ToString("C");
                lblStatusDate.Text = _LDLA.LastStatusDate.ToShortDateString();
                lblCreatedBy.Text = clsUser.Find(_LDLA.CreatedByUserID).Username;
                lblApplicant.Text = clsPerson.Find(_LDLA.applicationPersonID).FullName();
                lblApplicationID.Text = _LDLA.ApplicationID.ToString();
                lblType.Text = clsApplicationTypes.Find(_LDLA.ApplicationTypeID).ApplicationTypeTitle;

                clsLicense.GetLicenseIDByApplcation(_LDLA.ApplicationID, ref _License);
                if (_License != -1)
                {
                    llShowLicenseInfo.Enabled = true;
                }
                else
                {
                    llShowLicenseInfo.Enabled = false;

                }

            }
        } 

            

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmViewPersonDetails frm = new frmViewPersonDetails(_personID);
            frm.ShowDialog();

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmDriverLicenseInfo frmDriverLicenseInfo = new frmDriverLicenseInfo(_License);
            frmDriverLicenseInfo.ShowDialog();
        }
    }

    }

