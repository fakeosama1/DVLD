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
using DVLD.Classes;

namespace DVLD.Controls
{
    public partial class ctrTakeTest: UserControl
    {
        public ctrTakeTest()
        {
            InitializeComponent();
        }
        private clsTestType.enTestType _TestType;
        private byte _PassedTest;
        public int TestappointmentID { get; set; }
        public int LocalDrivingLicenseApplicationID { get; set; }
        public byte Trial { get; set; }
        private clsLocalDrivingLicnseApplications _LDLA;
      //  private clsTestAppointments _TestAppoint;
        private clsTest _TestResult;
        private int _PersonID;
        public void ThePersonTest( int TestAppoinmentID)
        {
            this.TestappointmentID = TestAppoinmentID;
            this.LocalDrivingLicenseApplicationID = clsTestAppointments.Find(TestappointmentID).LocalDrivingLicenseApplicationID;
            _LDLA = clsLocalDrivingLicnseApplications.Find(LocalDrivingLicenseApplicationID);
           
            _PersonID = clsApplication.Find(_LDLA.ApplicationID).applicationPersonID;
     
            _GetPassedTest();
            _SelectTestType();
            this.Trial = clsTestAppointments.GetTestTrials(LocalDrivingLicenseApplicationID, (byte)_TestType);
            _ChoosePicture();
            _LocalDrivingLicenseApplicationLoad();
           
        }
        private void _LocalDrivingLicenseApplicationLoad()
        {
       
            lblFees.Text = clsTestType.Find((int)_TestType).TestTypeFees.ToString("0.00");
            lblClassName.Text = clsLicenseClasses.Find(_LDLA.LicenseClassID).ClassName;
            lblDLAppID.Text = LocalDrivingLicenseApplicationID.ToString();
            lblName.Text = clsPerson.Find(_PersonID).FullName();
            lblTrial.Text = Trial.ToString();



        }
        private void _GetPassedTest()
        {

            clsTest.TestsPassed(LocalDrivingLicenseApplicationID, ref _PassedTest);

        }
        private void _SelectTestType()
        {

            this._TestType = clsTestType.GetTypeTest(_PassedTest);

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

        private void btnSave_Click(object sender, EventArgs e)
        {
            _TestResult = new clsTest();
            _TestResult.TestAppointmentID = TestappointmentID;
            _TestResult.TestResult = (byte)(rdoPass.Checked ? 1 : 0);
            _TestResult.Notes = txtNote.Text;
            _TestResult.CreatedByUserID =clsGlobal.CurrentUser.UserID;
            if(MessageBox.Show("Are you sure you want to save the Test Result?", "Confirm Save", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            if (_TestResult.Save())
            {
                MessageBox.Show("The Test Result is saved successfully");
                btnSave.Enabled = false;
                lblTakeTest.Text = _TestResult.TestID.ToString();
                clsTestAppointments.LockTestAppointment(TestappointmentID);

            }
            else
            {
                MessageBox.Show("Error in saving the Test Result");
            }


        }
    }
}
