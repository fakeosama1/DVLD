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
    public partial class frmInternationalLicenseApplication: Form
    {
        public frmInternationalLicenseApplication()
        {
            InitializeComponent();
         
            ctrDrivingLicenseInfo_WithFilter1.OnLicenseSelected += NewUpdatePersonDataBack;

        }
        private int _LicenseID;
        private clsInternationalLicenseApplication _ILApplcation;
        private clsInternationalLicenses _InternationalLicenses;
        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void NewUpdatePersonDataBack(int LicenseID)
        {
            this._LicenseID = LicenseID;
            lblILLicenseID.Text = _LicenseID.ToString();
            llShowLicenseHistory.Enabled = true;
            _Load();


        }
        private void _Load()
        {
            _ILApplcation = new clsInternationalLicenseApplication();
            _InternationalLicenses = new clsInternationalLicenses();
            lblApplicationDate.Text = _ILApplcation.ApplicationDate.ToShortDateString();
            lblIssueDate.Text = DateTime.Now.ToShortDateString();
            lblExpirationDate.Text = DateTime.Now.AddYears(1).ToShortDateString();
            lblFees.Text= _ILApplcation.PaidFees.ToString();
            lblCreatedBy.Text = clsGlobal.CurrentUser.Username;


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmInternationalLicenseApplication_Load(object sender, EventArgs e)
        {
       //     ctrDrivingLicenseInfo_WithFilter1.LoadLicense(_OldLicenseID);
           

        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowDriverLicenseHistory frm = new frmShowDriverLicenseHistory(clsDriver.Find(clsLicense.Find(_LicenseID).DriverID).PersonID);
            frm.ShowDialog();

        }
        private bool CheckLicenseValidity() {

            if (_LicenseID == 0)
            {
                MessageBox.Show("Please select a Local Driving License first");
                return false;
            }
            if (!clsLicense.IsLicenseActive(_LicenseID))
            {
                MessageBox.Show("The Local OldLicense is not Active, Cannot issue International OldLicense");
                return false;
            }
            if (clsLicense.IsLicenseExpired(_LicenseID))
            {
                MessageBox.Show("The Local License is Expired, Cannot issue International OldLicense");
                return false;
            }
            if (clsLicense.IsLicenseNotClass3(_LicenseID))
            {
                MessageBox.Show("The Local License is not Class Class 3 - Ordinary driving license, Cannot issue International OldLicense");
                return false;
            }
            //if (clsInternationalLicenses.IsInternationalLicenseExist(_LicenseID))
            //{
            //    MessageBox.Show("The International License is already issued for this Local OldLicense, Cannot issue another International OldLicense");
            //    return false;
            //}
            return true;

        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!CheckLicenseValidity())
            {
                return;
            }

            int PersonID = clsDriver.Find(clsLicense.Find(_LicenseID).DriverID).PersonID;
            _ILApplcation.applicationPersonID = PersonID;
            if (_ILApplcation.Save())
            {
                _InternationalLicenses.IsActive = true;
                _InternationalLicenses.ApplicationID = _ILApplcation.ApplicationID;
                _InternationalLicenses.DriverID = clsLicense.Find(_LicenseID).DriverID;
                _InternationalLicenses.IssuedUsingLocalLicenseID = _LicenseID;
                _InternationalLicenses.IssueDate = DateTime.Now;
                _InternationalLicenses.ExpirationDate = DateTime.Now.AddYears(1);
                _InternationalLicenses.CreatedByUserID = (short)clsGlobal.CurrentUser.UserID;
                if(MessageBox.Show("Are you sure to Issue International OldLicense?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) { 
                    if (_InternationalLicenses.Save())
                {
                    MessageBox.Show("The International OldLicense Application saved successfully of ID= "+_InternationalLicenses.InternationalLicenseID.ToString());
                        ctrDrivingLicenseInfo_WithFilter1.FilterEnabled = false;
                        llShowLicenseInfo.Enabled = true;
                    }
                else
                {
                    MessageBox.Show("Error in saving the International OldLicense");
                }

                }


            }
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmInternationalLicenseDrivingInfo frm = new frmInternationalLicenseDrivingInfo(_InternationalLicenses.InternationalLicenseID);
            frm.ShowDialog();
        }
    }
}
