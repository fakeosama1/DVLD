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
    public partial class ctrInternationalLicenseDrivingInfo : UserControl
    {
        public ctrInternationalLicenseDrivingInfo()
        {
            InitializeComponent();
        }
        private clsPerson _person;
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
        private int _PersonID;
        private clsInternationalLicenses _license;
        private void LoadImage()
        {
            string Path = _person.ImagePath;
            if (File.Exists(Path))
            {
                pbProfile.Image = Image.FromFile(Path);
            }
            else
            {
                if (_person.Gender == 0)
                {
                    pbProfile.Image = Resources.icons8_person_96;
                }
                else
                {
                    pbProfile.Image = Resources.icons8_person_female_skin_type_4_100;
                }


            }
        }
       public void Driver_Details_Load(int InernationalLicenseID)
        {
            _license = clsInternationalLicenses.Find(InernationalLicenseID);
            _PersonID = clsDriver.Find(_license.DriverID).PersonID;
            _Person_details_Load(_PersonID);
            if (_license != null) { 
            
            lblINLicenseID.Text = _license.InternationalLicenseID.ToString();
                lblIssueDate.Text = _license.IssueDate.ToShortDateString();
                lblExpitationDate.Text = _license.ExpirationDate.ToShortDateString();
                lblDriverID.Text = _license.DriverID.ToString();
                lblIsActive.Text = (_license.IsActive) ? "Yes" : "No";
                lblApplcationID.Text = _license.ApplicationID.ToString();
                lblLicenseID.Text = _license.IssuedUsingLocalLicenseID.ToString();





            }


        }
        private void _Person_details_Load(int PersonID)
        {
            this._PersonID = PersonID;
            if (PersonID != -1)
            {
                _person = clsPerson.Find(PersonID);
                if (_person != null)
                {

                    lblName.Text = $"{_person.FirstName} {_person.SecondName} {_person.ThirdName} {_person.LastName}";
                    lblNationalNo.Text = _person.NationalNo.ToString();

                    lblGender.Text = (_person.Gender == 0) ? "Male" : "Female";
                    lblDateOfBirth.Text = _person.DateOfBirth.ToShortDateString();
                    LoadImage();

                }
                else
                {
                    // MessageBox.Show("Person not found.");
                }
            }
        }
    }
}
