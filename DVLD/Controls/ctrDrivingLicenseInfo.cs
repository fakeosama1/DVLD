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
namespace DVLD.Controls
{
    public partial class ctrDrivingLicenseInfo: UserControl
    {
        public ctrDrivingLicenseInfo()
        {
            InitializeComponent();
        }
     



        private clsLicense _License;
        private void LoadImage()
        {
            string Path = _License.DriverInfo.PersonInfo.ImagePath;
            if (File.Exists(Path))
            {
                pbProfile.Image = Image.FromFile(Path);
            }
            else
            {
                if (_License.DriverInfo.PersonInfo.Gender == 0)
                {
                    pbProfile.Image = Resources.icons8_person_96;
                }
                else
                {
                    pbProfile.Image = Resources.icons8_person_female_skin_type_4_100;
                }


            }
        }
        public int LicenseID
        {
            get { return _License.LicenseID; }
        }
        public clsLicense SelectedLicenseInfo
        { get { return _License; } }
        public void Driver_Details_Load(int LicenseID)
        {
            _License = clsLicense.Find(LicenseID);
          
            _Person_details_Load(_License.DriverInfo.PersonID);
            lblClass.Text = clsLicenseClasses.Find(_License.LicenseClass).ClassName;
            lblIssueDate.Text = _License.IssueDate.ToShortDateString();
            lblIssueReason.Text = (_License.IssueReason).ToString();
            lblExpitationDate.Text = _License.ExpirationDate.ToShortDateString();
            lblIsActive.Text = (_License.IsActive) ? "Active" : "Not Active";
            lblDriverID.Text = _License.DriverID.ToString();
            lblNote.Text = _License.Notes;
           lblLicenseID.Text = _License.LicenseID.ToString();
            if(clsLicense.isLicenseDetained(_License.LicenseID))
            {
                lblIsDetained.Text = "Detained";
            }
            else
            {
                lblIsDetained.Text = "Not Detained";
            }



        }
        private void _Person_details_Load(int PersonID)
        {
      
            if (PersonID != -1)
            {
               
                
              
                   
                    lblName.Text = _License.DriverInfo.PersonInfo.FullName();
                    lblNationalNo.Text = _License.DriverInfo.PersonInfo.NationalNo.ToString();
                   
                    lblGender.Text = (_License.DriverInfo.PersonInfo.Gender == 0) ? "Male" : "Female";
                    lblDateOfBirth.Text = _License.DriverInfo.PersonInfo.DateOfBirth.ToShortDateString();
                    LoadImage();

               
            }
        }
    }
}
