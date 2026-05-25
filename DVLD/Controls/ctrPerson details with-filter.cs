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
    public partial class Person_details_WithFilter : UserControl
    {
        public Person_details_WithFilter()
        {
            InitializeComponent();
        }
        private clsPerson _person;
        public int PersonID { get; set; }
        public delegate void DataBackEventHandler(object sender, int PersonID);
        public event DataBackEventHandler DataBack;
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
        public void LoadPersonDetailsByOuterSource(int PersonID)
        {
            
                  
            txtSearch.Text = PersonID.ToString();
        gbFindPeople.Enabled = false;
            _Person_details_Load(PersonID);
           
        }
        private void _Person_details_Load(int PersonID)
        {
            this.PersonID = PersonID;
            if (PersonID != -1)
            {
                _person = clsPerson.Find(PersonID);
                if (_person != null)
                {
                    lblPersonID.Text = _person.PersonID.ToString();
                    lblName.Text =_person.FullName();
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
                    MessageBox.Show("Person not found.");
                }
            }
        }
        private void _Person_details_Load(string NationalID)
        {
            _person = clsPerson.Find(NationalID);
       
            if (_person != null)
            {
                this.PersonID = _person.PersonID;
                lblPersonID.Text = _person.PersonID.ToString();
                lblName.Text = $"{_person.FirstName} {_person.SecondName} {_person.ThirdName} {_person.LastName}";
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
                MessageBox.Show("Person not found.");
            }
        }
        private void llEditProfile_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddUpdatePerson frm = new frmAddUpdatePerson(PersonID);
            frm.ShowDialog();
            this.ParentForm?.Close();
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {

            frmAddUpdatePerson frm = new frmAddUpdatePerson(PersonID);
            frm.ShowDialog();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtSearch.Text == string.Empty)
            {
                return;
            }
            if (cbFilterBy.SelectedItem.ToString() == "PersonID")
            {
                _Person_details_Load(Convert.ToInt32(txtSearch.Text));
            }
            else
            {
                _Person_details_Load(txtSearch.Text.ToString());
            }
            if (_person != null)
            {
                DataBack?.Invoke(this, PersonID);
            }
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == (char)Keys.Enter)
            {
                btnSearch.PerformClick();
            }
            if (cbFilterBy.SelectedItem.ToString() == "PersonID")
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
            

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Person_details_WithFilter_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
        }
    }
}
