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
    public partial class frmAddUpdateLocalDrivingLicenseApplication : Form
    {
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;
   
        private clsLocalDrivingLicnseApplications _LDLA;
        public int LocalLicenseApplicationID { get; set; }
        public int PersonID { get; set; }
        public frmAddUpdateLocalDrivingLicenseApplication(int LocalLicenseApplicationID)
        {
            InitializeComponent();
            this.LocalLicenseApplicationID = LocalLicenseApplicationID;
            person_details_WithFilter1.DataBack += NewUpdatePersonDataBack;


            if (LocalLicenseApplicationID == -1)
            {
                _Mode = enMode.AddNew;

            }
            else
            {
                _Mode = enMode.Update;
            }
        }
        private void _FillClassLicense()
        {
            DataTable dataTable = clsLicenseClasses.GetAllLicenseClasses();
            cbLicenseClass.DataSource = dataTable;
            cbLicenseClass.DisplayMember = "ClassName";
            cbLicenseClass.ValueMember = "LicenseClassID";



        }
        private void lblUserID_Click(object sender, EventArgs e)
        {

        }
        private void NewUpdatePersonDataBack(object sender, int PersonID)
        {
            this.PersonID = PersonID;

        }
        private void _LoadData()
        {
            if (_Mode == enMode.AddNew)
            {
                this.Text = "Add New Local Driving OldLicense Application";
                LblApplicationDate.Text = DateTime.Now.ToShortDateString();
                lblFees.Text = clsApplicationTypes.Find(1).ApplicationFees.ToString();
                lblCreatedBy.Text = clsGlobal.CurrentUser.Username;

           
                _LDLA = new clsLocalDrivingLicnseApplications();
                return;
            }
            this.Text = "Update Local Driving OldLicense Application";
            _LDLA = clsLocalDrivingLicnseApplications.Find(LocalLicenseApplicationID);
            if (_LDLA == null)
            {
                MessageBox.Show("The Local Driving OldLicense Application is not found");

                return;
            }
           
            lblApplcationID.Text = _LDLA.ApplicationID.ToString();
            lblFees.Text = _LDLA.PaidFees.ToString();
            cbLicenseClass.SelectedValue = _LDLA.LicenseClassID;
            LblApplicationDate.Text = _LDLA.ApplicationDate.ToShortDateString();
            this.PersonID = _LDLA.applicationPersonID;
            person_details_WithFilter1.LoadPersonDetailsByOuterSource(this.PersonID);







        }

        private void btnNext_Click(object sender, EventArgs e)
        {

            if (_Mode == enMode.Update)
            {
                btnSave.Enabled = true;
                tpLoginInfo.Enabled = true;
                tcAddUpdateLDLA.SelectedTab = tcAddUpdateLDLA.TabPages["tpLoginInfo"];
                return;
            }
            if (PersonID == -1)
            {
                MessageBox.Show("Please Choice a person");
            }
            if (!clsPerson.IsExist(PersonID))
            {
                MessageBox.Show("The Person is not found");
            }

            else
            {
                btnSave.Enabled = true;
                tpLoginInfo.Enabled = true;
          
                tcAddUpdateLDLA.SelectedTab = tpLoginInfo;
            }
        }

        private void frmAddUpdateLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            tpLoginInfo.Enabled = false;
            _FillClassLicense();
            _LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)

        {
            _LDLA.LicenseClassID = (int)cbLicenseClass.SelectedValue;
         

            _LDLA.applicationPersonID = PersonID;

            _LDLA.ApplicationDate = DateTime.Now;
            _LDLA.PaidFees = clsApplicationTypes.Find(1).ApplicationFees;
            _LDLA.ApplicationTypeID = 1; // Local Driving OldLicense Application
            _LDLA.ApplicationStatus = clsApplication.enApplicationStatus.New;
            _LDLA.LastStatusDate = DateTime.Now;
            _LDLA.CreatedByUserID = clsGlobal.CurrentUser.UserID; // To be changed
            if(clsLocalDrivingLicnseApplications.IsLicenseClassExistByPerson(_LDLA.applicationPersonID, _LDLA.LicenseClassID))
            {
                MessageBox.Show("The OldLicense Class already exist for this application", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbLicenseClass.Focus();
                return;
            }
            if (_LDLA.Save())
            {
                lblApplcationID.Text = _LDLA.LocalDrivingLicenseApplicationID.ToString();
                //change form mode to update.
                _Mode = enMode.Update;
                lblMode.Text = "Update Local Driving OldLicense Application";

                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }
    }
    }




