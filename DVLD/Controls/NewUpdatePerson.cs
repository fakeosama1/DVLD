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
using System.Text.RegularExpressions;

using DVLD.Properties;
using System.IO;
using System.Diagnostics.Contracts;
using DVLD.Classes;
namespace DVLD.Controls
{
    public partial class NewUpdatePerson : UserControl
    {
        public NewUpdatePerson()
        {
            InitializeComponent();
        }
    //    private string _Imagepath;
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;
       private clsPerson _Person;
        public int PersonID { set; get; }
        public delegate void DataBackEventHandler(object sender, int PersonID);
        public event DataBackEventHandler DataBack;

        public void thePersonID(int PersonID)
        {
            this.PersonID = PersonID;
            _Mode = (PersonID == -1) ? enMode.AddNew : enMode.Update;
            _Load();
        }
        private void LoadImage()
        {
            string Path = _Person.ImagePath;
            if (File.Exists(Path))
            {
                pbProfile.Image = Image.FromFile(Path);
                llRemoveImage.Visible = true;
            }
           


            }
        
        private void _FillCountryComboBox()
        {

            DataTable dt = clsCountry.GetAllCountries();
            cbCountry.DataSource = dt;
            cbCountry.DisplayMember = "CountryName";
            cbCountry.ValueMember = "CountryID";
        }
        private void _Load()
        {
            _FillCountryComboBox();
            if (_Mode == enMode.AddNew)
            {
                _Person = new clsPerson();
                return;
            }
            _Person = clsPerson.Find(PersonID);
            if (_Person == null)
            {

                MessageBox.Show(this, "Person not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            txtFirstName.Text = _Person.FirstName;
            txtSecondName.Text = _Person.SecondName;
            txtThirdName.Text = _Person.ThirdName;
            txtLastName.Text = _Person.LastName;
            txtEmail.Text = _Person.Email;
            txtPhone.Text = _Person.Phone;
            txtNationalNo.Text = _Person.NationalNo;
            txtAddress.Text = _Person.Address;
            LoadImage();
            dtpDateOfBirth.Value = _Person.DateOfBirth;
            if (_Person.Gender == 0)
            {
                rdoMale.Checked=true;

            }
            else
            {
                rdoFemale.Checked = true;
            }
            cbCountry.SelectedValue = _Person.CountryID;

        }
        private void txt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true; // Prevents the character from being entered
            }

        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Prevents the character from being entered
            }
        }

        private void txtFirst_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFirstName.Text))
            {
                e.Cancel = true; // Prevents focus from leaving the control
                txtFirstName.Focus(); // Sets focus back to the control
                errorProvider1.SetError(txtFirstName, "First name is required.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtFirstName, ""); // Clears the error
            }
        }

        private void txtSecond_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtSecondName.Text))
            {
                e.Cancel = true; // Prevents focus from leaving the control
                txtSecondName.Focus(); // Sets focus back to the control
                errorProvider1.SetError(txtSecondName, "Second name is required.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtSecondName, ""); // Clears the error
            }
        }

        private void txtLast_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtLastName.Text))
            {
                e.Cancel = true;
                txtLastName.Focus(); // Sets focus back to the control
                errorProvider1.SetError(txtLastName, "Last name is required.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtLastName, ""); // Clears the error
            }
        }

        private void txtAddress_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtAddress.Text))
            {
                e.Cancel = true; // Prevents focus from leaving the control
                txtAddress.Focus(); // Sets focus back to the control
                errorProvider1.SetError(txtAddress, "Address is required.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtAddress, ""); // Clears the error
            }
        }
        private bool _IsValidExampleEmail(string email)
        {
            string pattern = @"^[a-zA-Z0-9._%+-]+@example\.com$";
            return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
        }
        private void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNationalNo.Text) || clsPerson.FindNationalNo(txtNationalNo.Text))
            {
                e.Cancel = true; // Prevents focus from leaving the control
                txtNationalNo.Focus(); // Sets focus back to the control
                errorProvider1.SetError(txtNationalNo, "National number is required.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtNationalNo, ""); // Clears the error
            }
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if (_IsValidExampleEmail(txtEmail.Text))
            {
                e.Cancel = true;
                txtEmail.Focus();
                errorProvider1.SetError(txtEmail, "The format is wrong");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtEmail, "");
            }
        }

        private void lblRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbProfile.Image = Resources.icons8_person_question_96;
           
            llRemoveImage.Visible = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.ParentForm?.Close();
        }

        private void llSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Process the selected file
                string selectedFilePath = openFileDialog1.FileName;
                pbProfile.Load(selectedFilePath);
                llRemoveImage.Visible = true;
                // ...
            }

        }
        private bool _HandleImage()
        {

            if (_Person.ImagePath != pbProfile.ImageLocation)
            {
                if (_Person.ImagePath != null)
                {
                    try
                    {
                        File.Delete(_Person.ImagePath);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting old image: " + ex.Message);
                        return false;
                    }
                }

            }
            if (pbProfile.ImageLocation != null)
            {
                string SourceImageFile = pbProfile.ImageLocation.ToString();
                if (clsUtil.CopyImageToProjectImagesFolder(ref SourceImageFile))
                {
                    pbProfile.ImageLocation = SourceImageFile;
                    return true;
                }
                else
                {
                    MessageBox.Show("Error Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

            }
            return true;
        }
     
        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!this.ValidateChildren())
            {
                MessageBox.Show("Please fill in all required fields correctly.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!_HandleImage())
                return;

            _Person.FirstName = txtFirstName.Text.Trim();
            _Person.SecondName = txtSecondName.Text.Trim();
            _Person.ThirdName = txtThirdName.Text.Trim();
            _Person.LastName = txtLastName.Text.Trim();
            _Person.NationalNo = txtNationalNo.Text.Trim();
            _Person.Address = txtAddress.Text.Trim();
            _Person.Email = txtEmail.Text.Trim();
            _Person.Phone = txtPhone.Text.Trim();
            _Person.DateOfBirth = dtpDateOfBirth.Value;
            _Person.CountryID = Convert.ToInt32(cbCountry.SelectedValue);
            _Person.Gender = rdoMale.Checked ? (byte)0 : (byte)1;
            if (!string.IsNullOrEmpty(pbProfile.ImageLocation))
            {
                _Person.ImagePath = pbProfile.ImageLocation;
            }
            else
            {
                _Person.ImagePath = string.Empty;
            }
            if (_Person.Save())
            {
                MessageBox.Show("Data Saved Successfully.");
                _Mode = enMode.Update;
                PersonID = _Person.PersonID; // Update PersonID after saving
                DataBack?.Invoke(this, PersonID); // Send the updated PersonID back
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.");
          
        }

        private void NewUpdatePerson_Load(object sender, EventArgs e)
        {
            dtpDateOfBirth.MaxDate = DateTime.Today.AddYears(-18); // Set max date to 18 years ago
            DateTime minDate = DateTime.Today.AddYears(-100); // Set min date to 100 years ago
            dtpDateOfBirth.Value = dtpDateOfBirth.MaxDate;
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void cbCountry_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
