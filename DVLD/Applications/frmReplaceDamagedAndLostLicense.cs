using DVLD.Classes;
using DVLD_BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    public partial class frmReplaceDamagedAndLostLicense : Form
    {
        public frmReplaceDamagedAndLostLicense()
        {
            InitializeComponent();
            ctrDrivingLicenseInfo_WithFilter1.OnLicenseSelected += NewUpdatePersonDataBack;
        }
        private int _OldLicenseID;
    private int _ReplaceLicenseID;
        private clsLicense _OldLicense;

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void NewUpdatePersonDataBack( int LicenseID)
        {
            this._OldLicenseID = LicenseID;
            lblOldLicenseID.Text = _OldLicenseID.ToString();
            llShowLicenseHistory.Enabled = true;


        }
        private void rdDamagedLicense_CheckedChanged(object sender, EventArgs e)
        {
            lblHeader.Text = "Replacement for Damaged OldLicense";
            clsReplacmentForDamagedApplcation applcation = new clsReplacmentForDamagedApplcation();
            lblApplcationFees.Text = applcation.PaidFees.ToString();
            lblApplicationDate.Text = applcation.ApplicationDate.ToShortDateString();
        }

        private void rdLostLicense_CheckedChanged(object sender, EventArgs e)
        {
            lblHeader.Text = "Replacement for Lost OldLicense";
            clsReplacmentforLostLicenseApplcation applcation = new clsReplacmentforLostLicenseApplcation();
            lblApplcationFees.Text = applcation.PaidFees.ToString();
            lblApplicationDate.Text = applcation.ApplicationDate.ToShortDateString();

        }

        private void frmReplaceDamagedAndLostLicense_Load(object sender, EventArgs e)
        {
            rdDamagedLicense.Checked = true;
            lblCreatedBy.Text = clsGlobal.CurrentUser.Username;
        }
    
        private void btnReplacment_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Are you sure to Issue Replacment OldLicense?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
                if (_OldLicenseID == 0)
            {
                MessageBox.Show("Please select a license to be replaced");
                return;
            }
            if (!clsLicense.IsLicenseActive(_OldLicenseID))
            {
                MessageBox.Show("The local license is not active and cannot be Replaced");
                return;
            }
            clsLicense.enIssueReason IssueReason=rdDamagedLicense.Checked ? clsLicense.enIssueReason.DamagedReplacement : clsLicense.enIssueReason.LostReplacement;

            clsLicense ReplaceLicense = _OldLicense.Replace(IssueReason, (byte)clsGlobal.CurrentUser.UserID);


            if (ReplaceLicense!=null)
                {
                _ReplaceLicenseID = ReplaceLicense.LicenseID;
                MessageBox.Show("The Replacment OldLicense Application saved successfully of ID= " + ReplaceLicense.LicenseID.ToString());
                    llShowLicenseInfo.Enabled = true;
                    lblReplacmentLicenseID.Text = _ReplaceLicenseID.ToString();
                    lblReplacmentApplcationID.Text = ReplaceLicense.ApplicationID.ToString();
                    ctrDrivingLicenseInfo_WithFilter1.FilterEnabled = false;
                btnReplacment.Enabled = false;
                gbReplacmentFor.Enabled = false;
                }
                else
                {
                    MessageBox.Show("Error in saving the Replacment OldLicense");
                }

            
               
            
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowDriverLicenseHistory frm = new frmShowDriverLicenseHistory(clsDriver.Find(clsLicense.Find(_OldLicenseID).DriverID).PersonID);
            frm.ShowDialog();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmDriverLicenseInfo frm = new frmDriverLicenseInfo(_ReplaceLicenseID);
            frm.ShowDialog();
        }
    }
}

