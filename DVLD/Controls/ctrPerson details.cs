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
using DVLD.People;
namespace DVLD.Controls
{
    public partial class Person_details : UserControl
    {
        public Person_details()
        {
            InitializeComponent();
        }
        private clsPerson _person;
        public int PersonID { get; set; }
        private void LoadImage()
        {
            string Path = _person.ImagePath;
            if (_person.Gender == 0)
            {
                pbProfile.Image = Resources.icons8_person_96;
            }
            else
            {
                pbProfile.Image = Resources.icons8_person_female_skin_type_4_100;
            }
            if (Path == "")
            {
                return;
            }
            if (File.Exists(Path))
            {
                pbProfile.ImageLocation = Path;
            }
            else
            {
                MessageBox.Show("Image file not found.");


            }
        }
        public void Person_details_Load(int PersonID)
        {
            this.PersonID = PersonID;
            if (PersonID != -1)
            {
                _person = clsPerson.Find(PersonID);
                if (_person != null)
                {
                    lblPersonID.Text = _person.PersonID.ToString();
                    lblName.Text = _person.FullName();
                    lblNationalNo.Text = _person.NationalNo.ToString();
                    lblCountry.Text = clsCountry.Find(_person.CountryID).CountryName;
                    lblAddress.Text = _person.Address;
                    lblPhone.Text = _person.Phone;
                    lblEmail.Text = _person.Email;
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

        private void llEditProfile_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddUpdatePerson frm = new frmAddUpdatePerson(PersonID);
            frm.ShowDialog();

            Person_details_Load(PersonID);
        }


    }
}
