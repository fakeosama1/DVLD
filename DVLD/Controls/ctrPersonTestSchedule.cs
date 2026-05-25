using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using DVLD_BusinessLayer;
using DVLD.Classes;
namespace DVLD.Controls
{
    public partial class ctrPersonTestSchedule : UserControl
    {
        public ctrPersonTestSchedule()
        {
            InitializeComponent();
        }
        public enum enMode { AddNew = 1, Update = 2 };
        private enMode _Mode;
        private int _PersonID;
        public enum enApplcationType { NewApplication = 1, RetakeTestApplication = 7 };
        private enApplcationType ApplicationType { get; set; }
        private clsTestType.enTestType _TestType;
        private byte _PassedTest;
        public int TestappointmentID { get; set; }
        public int LocalDrivingLicenseApplicationID { get; set; }
        public byte Trial { get; set; }
        private clsLocalDrivingLicnseApplications _LDLA;
        private clsTestAppointments _TestAppoint;
        private clsRetakeTestApplication _RetakeApp;
        private void ctrPersonTestSchedule_Load(object sender, EventArgs e)
        {
            dtpDateOfTest.MinDate = DateTime.Today;
            dtpDateOfTest.Value = DateTime.Today;

        }
        private void _ChoosePicture()
        {
            switch (_TestType)
            {
                case clsTestType.enTestType.VisionTest:
                    pbTestType.Image = Properties.Resources.eye_test;
                    gbTestType.Text = "Vision Test";
                    break;
                case clsTestType.enTestType.WrittenTheoryTest:
                    pbTestType.Image = Properties.Resources.test_3748178;
                    gbTestType.Text = "Written Theory Test";
                    break;
                case clsTestType.enTestType.PracticalStreetTest:
                    pbTestType.Image = Properties.Resources.driving_test;
                    gbTestType.Text = "Practical Street Test";
                    break;
            }


        }
        public void ThePersonTest(int LDLAID, int TestAppoinmentID)
        {
            
            this.LocalDrivingLicenseApplicationID = LDLAID;
            _LDLA=clsLocalDrivingLicnseApplications.Find(LocalDrivingLicenseApplicationID);
            this.TestappointmentID = TestAppoinmentID;
            _PersonID = clsApplication.Find(_LDLA.ApplicationID).applicationPersonID;
            _Mode = (this.TestappointmentID == -1) ? enMode.AddNew : enMode.Update;
            _GetPassedTest();
            _SelectTestType();
            this.Trial = clsTestAppointments.GetTestTrials(LocalDrivingLicenseApplicationID, (byte)_TestType);
           
            _LocalDrivingLicenseApplicationLoad();
            _IsItRetake();
            _Load();
        }
        private void _LocalDrivingLicenseApplicationLoad()
        {
            _RetakeApp = new clsRetakeTestApplication();
            lblFees.Text = clsTestType.Find((int)_TestType).TestTypeFees.ToString("0.00");
            lblClassName.Text = _LDLA.LicenseClass.ClassName;
            lblDLAppID.Text = LocalDrivingLicenseApplicationID.ToString();
            lblName.Text = _LDLA.ApplicantPerson.FullName();
            lblTrial.Text = Trial.ToString();



        }
        private void _IsItRetake()
        {

            if (_LDLA.DoesAttendTestType((byte)_TestType))
            {
                ApplicationType = enApplcationType.RetakeTestApplication;
                gbRetakeTest.Enabled = true;
                lblRAppFees.Text = _RetakeApp.PaidFees.ToString("0.00");

            }
            else
            {
                ApplicationType = enApplcationType.NewApplication;
                gbRetakeTest.Enabled = false;
            }
            decimal appFees = 0;
            decimal fees = 0;

            decimal.TryParse(lblRAppFees.Text, out appFees);
            decimal.TryParse(lblFees.Text, out fees);

            lblTotalFees.Text = (appFees + fees).ToString("0.00");
        }
        private void _GetPassedTest()
        {

            clsTest.TestsPassed(LocalDrivingLicenseApplicationID, ref _PassedTest);
            _ChoosePicture();

        }
        private void _SelectTestType()
        {

            this._TestType = clsTestType.GetTypeTest(_PassedTest);

        }

        private void _Load()
        {
            if (_Mode == enMode.AddNew)
            {
                _TestAppoint = new clsTestAppointments();
                return;
            }
            _TestAppoint = clsTestAppointments.Find(TestappointmentID);
            if(_TestAppoint.IsLocked== true)
            {
                btnSave.Enabled = false;
                gbTestType.Enabled = false;
                lblUserMessage.Visible = true;
                lblUserMessage.Text= "This Test Appointment is locked and cannot be updated";
            }
            if(_TestAppoint == null)
            {
                MessageBox.Show("The Test Appointment is not found");
                btnSave.Enabled = false;
                return;
            }
            dtpDateOfTest.Value = _TestAppoint.AppointmentDate;
            if (DateTime.Compare(DateTime.Now, _TestAppoint.AppointmentDate) < 0)
            {
                dtpDateOfTest.MinDate = DateTime.Now;
            }
            else dtpDateOfTest.MinDate = _TestAppoint.AppointmentDate;

            lblRTestAppID.Text = (_TestAppoint.ReatkeTestApplicationID) == -1 ? "Not Applicable" : _TestAppoint.ReatkeTestApplicationID.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_Mode == enMode.Update)
            {
                _TestAppoint.AppointmentDate = dtpDateOfTest.Value;
                if (_TestAppoint.Save())
                {
                    MessageBox.Show("The Test Appointment is updated successfully");
                }
                else
                {
                    MessageBox.Show("Error in updating the Test Appointment");
                }
                return;
            }
           
            _TestAppoint.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _TestAppoint.AppointmentDate = dtpDateOfTest.Value;
            _TestAppoint.PaidFees = Convert.ToDecimal(lblFees.Text);

       
            _TestAppoint.TestType = (clsTestAppointments.enTestType)_TestType;
            _TestAppoint.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            _TestAppoint.IsLocked = false;
            if (ApplicationType == enApplcationType.RetakeTestApplication&& _Mode==enMode.AddNew)
            {
                _RetakeApp.applicationPersonID = _PersonID;
                if (_RetakeApp.Save())
                {

                    _TestAppoint.ReatkeTestApplicationID = _RetakeApp.ApplicationID;
                }
                else
                {
                    MessageBox.Show("Error in saving the Retake Test Application");
                    return;

                }




            }
            else
            {
                _TestAppoint.ReatkeTestApplicationID = -1;
            }
           if (_TestAppoint.Save())
            {
                MessageBox.Show("The Test Appointment is saved successfully");

            }
            else
            {
                MessageBox.Show("Error in saving the Test Appointment");
            }
        }

      
    }
}

