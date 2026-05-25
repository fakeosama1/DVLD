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
    public partial class frmManageTest: Form
    {
        public frmManageTest(int LDLAID)
        {
            InitializeComponent();
           
            _LDLAID = LDLAID;
        }
        private void _TestsApplied()
        {
            dgvPersonTests.DataSource = clsTestAppointments.GetAllTestAppointment(_LDLAID, (byte)_TestType);
        }
        private clsTestType.enTestType _TestType;
      private int _LDLAID;
        private byte _PassedTest;
        private void _TestTypeChoice()
        {
            switch (_TestType)
            {
                case clsTestType.enTestType.VisionTest:
                    pbTestType.Image = Properties.Resources.eye_test;

                    break;
                case clsTestType.enTestType.WrittenTheoryTest:
                    pbTestType.Image = Properties.Resources.test_3748178;

                    break;
                case clsTestType.enTestType.PracticalStreetTest:
                    pbTestType.Image = Properties.Resources.driving_test;

                    break;
            }


        }
        private void _GetPassedTest()
        {

            clsTest.TestsPassed(_LDLAID, ref _PassedTest);
            _SelectTestType();

        }
        private void _SelectTestType()
        {
           

            this._TestType = clsTestType.GetTypeTest(_PassedTest);

        }

        private void frmManageTest_Load(object sender, EventArgs e)
        {
            _GetPassedTest();
            _TestTypeChoice();
            _TestsApplied();
            ctrDrivingLicenseApplications1.LoadApplicationsPerson(_LDLAID);

        }

        private void btnAddNewTestAppoiment_Click(object sender, EventArgs e)
        {
            if(clsTestAppointments.isTestAppointmentNotLocked(_LDLAID, (byte)_TestType))
            {
                MessageBox.Show("You cannot add new test appointment, there is an existing test appointment not locked", "Add New Test Appointment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if(clsTest.IsPassed(_LDLAID, (byte)_TestType))
            {
                MessageBox.Show("You cannot add new test appointment, you have already passed this test", "Add New Test Appointment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            frmAddEditTestAppointment frm = new frmAddEditTestAppointment(_LDLAID, -1);
            frm.ShowDialog();
            _TestsApplied();
        }

        private void updateTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppointmentID = Convert.ToInt32(dgvPersonTests.CurrentRow.Cells[0].Value);

            if (clsTestAppointments.IsTestAppointmentLocked(TestAppointmentID))
            {
                MessageBox.Show("You cannot update this test appointment, it is locked", "Update Test Appointment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            frmAddEditTestAppointment frm = new frmAddEditTestAppointment(_LDLAID, TestAppointmentID);
            frm.ShowDialog();
            _TestsApplied();
        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppointmentID = Convert.ToInt32(dgvPersonTests.CurrentRow.Cells[0].Value);
            if(clsTestAppointments.IsTestAppointmentLocked(TestAppointmentID))
            {
                MessageBox.Show("You cannot take this test, it is locked", "Take Test", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            frmTakeTest frm = new frmTakeTest(TestAppointmentID);
            frm.ShowDialog();
            _TestsApplied();



        }
    }
}
