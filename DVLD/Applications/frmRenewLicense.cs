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
    public partial class frmRenewLicense : Form
    {
        public frmRenewLicense()
        {
            InitializeComponent();
            ctrDrivingLicenseInfo_WithFilter1.OnLicenseSelected += NewUpdatePersonDataBack;

        }
  
      
        private int _OldLicenseID;
        private int _NewLicenseID;
        private clsLicense OldLicense;
        private void NewUpdatePersonDataBack(int obj)
        {
            this._OldLicenseID = obj;
            lblOldLicenseID.Text = _OldLicenseID.ToString();
            llShowLicenseHistory.Enabled = true;
            OldLicense = clsLicense.Find(_OldLicenseID);
            if (!clsLicense.IsLicenseActive(_OldLicenseID))
            {
                MessageBox.Show("The local license is not active and cannot be renewed");
                btnRenew.Enabled = false;
                return;
            }
            CheckLicenseExpired();
            btnRenew.Enabled = true;
            _LoadLicense();

        }
        private void _TotalFees()
        {
            decimal appFees = 0;
            decimal fees = 0;

            decimal.TryParse(lblApplcationFees.Text, out appFees);
            decimal.TryParse(lblLicenseFees.Text, out fees);

            lblTotalFees.Text = (appFees + fees).ToString("0.00");

        }
        private void _LoadLicense()
        {
          
            lblLicenseFees.Text = OldLicense.LicenseClassIfo.LicenseClassFees.ToString();
            lblExpirationDate.Text = DateTime.Now.AddYears(OldLicense.LicenseClassIfo.DefaultValidityLength).ToShortDateString();
            lblIssueDate.Text = DateTime.Now.ToShortDateString();
            lblTotalFees.Text = (OldLicense.LicenseClassIfo.LicenseClassFees + clsApplicationTypes.Find(2).ApplicationFees).ToString();
            _TotalFees();



        }
        private void _Load()
        {
           
            lblApplicationDate.Text = DateTime.Now.ToShortDateString();
            lblIssueDate.Text = DateTime.Now.ToShortDateString();
            lblApplcationFees.Text = clsApplicationTypes.Find(2).ApplicationFees.ToString("0.00");
            lblCreatedBy.Text = clsGlobal.CurrentUser.Username;


        }
        private void CheckLicenseExpired()
        {
            if (OldLicense.IsLicenseExpired())
            {
                MessageBox.Show(
    "The local license is expired and cannot be renewed its will be expired in " + OldLicense.ExpirationDate.ToShortDateString() + ".",
    "OldLicense Expired",
    MessageBoxButtons.OK,
    MessageBoxIcon.Error
);
                btnRenew.Enabled = false;
            }
        }
        private void frmRenewLicense_Load(object sender, EventArgs e)
        {
            _Load();

        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowDriverLicenseHistory frm = new frmShowDriverLicenseHistory(OldLicense.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmDriverLicenseInfo frm = new frmDriverLicenseInfo(_NewLicenseID);
            frm.ShowDialog();
        }

        private void btnRenew_Click(object sender, EventArgs e)
        {
            if (_OldLicenseID==0)
            {
                return; 
            }
      
          
     
            clsLicense newLicense = OldLicense.RenewLicense(txtNote.Text, (short)clsGlobal.CurrentUser.UserID);
            if (newLicense!=null)
                {
                _NewLicenseID = newLicense.LicenseID;
                MessageBox.Show("The OldLicense is renewed successfully");
                    lblRLicenseID.Text = _NewLicenseID.ToString();
                    llShowLicenseInfo.Enabled = true;
                    btnRenew.Enabled = false;
                 ctrDrivingLicenseInfo_WithFilter1.FilterEnabled = false;
            }
                else
                {
                    MessageBox.Show("Error in renewing the OldLicense");
                }
            }
    
        

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

