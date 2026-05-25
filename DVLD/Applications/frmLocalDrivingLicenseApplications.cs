using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_BusinessLayer;
namespace DVLD
{
    public partial class frmLocalDrivingLicenseApplications : Form
    {

        public frmLocalDrivingLicenseApplications()
        {
            InitializeComponent();
        }

        private string _SelectedField;
        private byte _PassedTest;
        private clsTestType.enTestType _TestType;
        private DataTable dt;
        private void _RefrechLocalDrivingLicenseApplications()
        {
             dt = clsLocalDrivingLicnseApplications.GetAllLocalDrivingLicenseApplication();
            bsFilter.DataSource = dt;
            dgvLocalDrivingLicenseApplications.DataSource = bsFilter;
            if (dgvLocalDrivingLicenseApplications.Rows.Count > 0)
            {

                dgvLocalDrivingLicenseApplications.Columns[0].HeaderText = "L.D.L.AppID";
                dgvLocalDrivingLicenseApplications.Columns[0].Width = 120;

                dgvLocalDrivingLicenseApplications.Columns[1].HeaderText = "Driving Class";
                dgvLocalDrivingLicenseApplications.Columns[1].Width = 300;

                dgvLocalDrivingLicenseApplications.Columns[2].HeaderText = "National No.";
                dgvLocalDrivingLicenseApplications.Columns[2].Width = 150;

                dgvLocalDrivingLicenseApplications.Columns[3].HeaderText = "Full Name";
                dgvLocalDrivingLicenseApplications.Columns[3].Width = 350;

                dgvLocalDrivingLicenseApplications.Columns[4].HeaderText = "Application Date";
                dgvLocalDrivingLicenseApplications.Columns[4].Width = 170;

                dgvLocalDrivingLicenseApplications.Columns[5].HeaderText = "Passed Tests";
                dgvLocalDrivingLicenseApplications.Columns[5].Width = 150;
            }
            lblRecord.Text = "#Records: " + bsFilter.Count.ToString();
        }
        private void _GetPassedTest()
        {
            int LDLAID = Convert.ToInt32(dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            clsTest.TestsPassed(LDLAID, ref _PassedTest);
            _SelectTestType();

        }
        private void _SelectTestType()
        {

            this._TestType = clsTestType.GetTypeTest(_PassedTest);

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmLocalDrivingLicenseApplications_Load(object sender, EventArgs e)
        {
            _RefrechLocalDrivingLicenseApplications();
        }
        private void _TestTypeChoice()
        {
            switch (_TestType)
            {
                case clsTestType.enTestType.VisionTest:
                    sechduleVisionTestToolStripMenuItem.Enabled = true;
                    sechduleWrittenTestToolStripMenuItem.Enabled = false;
                    sechduleStreetTestToolStripMenuItem.Enabled = false;

                    break;
                case clsTestType.enTestType.WrittenTheoryTest:
                    sechduleVisionTestToolStripMenuItem.Enabled = false;
                    sechduleWrittenTestToolStripMenuItem.Enabled = true;
                    sechduleStreetTestToolStripMenuItem.Enabled = false;

                    break;
                case clsTestType.enTestType.PracticalStreetTest:
                    sechduleVisionTestToolStripMenuItem.Enabled = false;
                    sechduleWrittenTestToolStripMenuItem.Enabled = false;
                    sechduleStreetTestToolStripMenuItem.Enabled = true;

                    break;
                case clsTestType.enTestType.AllTestPassed:
                    sechduleTestsToolStripMenuItem.Enabled = false;
                    issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = true;
                    
                    break;
            }


        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.SelectedItem.ToString() == "None")
            {
                txtSearch.Visible = false;
                return;
            }
            else if (cbFilterBy.SelectedItem.ToString() == "L.D.L AppID")
            {
                txtSearch.Visible = true;
                cbStatusChoice.Visible = false;
                _SelectedField = "LocalDrivingLicenseApplicationID";


            }
            else if (cbFilterBy.SelectedItem.ToString() == "Status")
            {
                txtSearch.Visible = false;
                cbStatusChoice.Visible = true;
                _SelectedField = "Status";

            }
            else
            {
                txtSearch.Visible = true;
                cbStatusChoice.Visible = false;
                _SelectedField = cbFilterBy.SelectedItem.ToString();
            }
        }

        private void cbIsStatusChoice_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbStatusChoice.SelectedItem == null)
            {
                bsFilter.RemoveFilter();
                lblRecord.Text = bsFilter.Count.ToString();
                return;
            }
            string selected = cbStatusChoice.SelectedItem.ToString();
            bsFilter.Filter = string.Format("[{0}] = '{1}'", _SelectedField, selected);


            lblRecord.Text = "#Records: " + bsFilter.Count.ToString();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

            string Filter = string.Empty;
            var columnType = dgvLocalDrivingLicenseApplications.Columns[_SelectedField].ValueType;
            if (columnType == typeof(string))
            {
                Filter = string.Format("[{0}] LIKE '%{1}%'", _SelectedField, txtSearch.Text);
            }
            else if (columnType == typeof(int))
            {
                if (int.TryParse(txtSearch.Text, out int num))
                {

                    Filter = string.Format("[{0}] = {1}", _SelectedField, num);
                }
                else
                {
                    bsFilter.RemoveFilter();
                }
            }
            else
            {
                Filter = string.Format("Convert([{0}], 'System.String') LIKE '%{1}%'", _SelectedField, txtSearch.Text);
            }

            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                bsFilter.Filter = Filter;
            }

            lblRecord.Text = "#Records: " + bsFilter.Count.ToString();

        }

        private void CheckTextBoxSearchDigit(object sender, KeyPressEventArgs e)
        {
            if (_SelectedField == "LocalDrivingLicenseApplicationID")
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
            else if (_SelectedField == "NationalNo")
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && !char.IsLetter(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
            else
            {
                if (char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }



        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            CheckTextBoxSearchDigit(sender, e);
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDriverInfoApplcation frm = new frmDriverInfoApplcation(Convert.ToInt32(dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
            frmLocalDrivingLicenseApplications_Load(null, null);


        }


        private void cmsCancelApplication_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to cancel Application [" + dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value + "]", "Confirm Cancel", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                int ApplcationID = clsLocalDrivingLicnseApplications.Find(Convert.ToInt32(dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value)).ApplicationID;
                clsApplication.CancelApplication(Convert.ToInt32(ApplcationID));
                _RefrechLocalDrivingLicenseApplications();
            }

        }

        private void deleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete Application [" + dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value + "]", "Confirm Delete", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                int DLDAID = Convert.ToInt32(dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
                if (clsTest.IsTestExistByLDLA(DLDAID)) {

                    clsTest.DeleteTestByLocalDrivingLicenseApplicationID(DLDAID);
                }
                if (clsTestAppointments.IsTestAppointmentExistByLDLA(DLDAID))
                {
                    clsTestAppointments.DeleteTestAppointment(DLDAID);
                }

                  

                clsLocalDrivingLicnseApplications.Delete(DLDAID);
                clsApplication.DeleteApplication(clsLocalDrivingLicnseApplications.Find(Convert.ToInt32(DLDAID)).ApplicationID);
              
                _RefrechLocalDrivingLicenseApplications();
            }
        }

        private void btnAddNewApplication_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication frm = new frmAddUpdateLocalDrivingLicenseApplication(-1);
            frm.ShowDialog();
            _RefrechLocalDrivingLicenseApplications();


        }

        private void addPerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvLocalDrivingLicenseApplications.CurrentRow.Cells[6].Value.ToString() != "New")
            {
                MessageBox.Show("You cant edit this one.");
                return;
            }
            frmAddUpdateLocalDrivingLicenseApplication frm = new frmAddUpdateLocalDrivingLicenseApplication(Convert.ToInt32(dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
            _RefrechLocalDrivingLicenseApplications();
        }

        private void cmsLocalApplications_Opening(object sender, CancelEventArgs e)
        {
          
            int LDLAID = Convert.ToInt32(dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            _GetPassedTest();
            _SelectTestType();
            _TestTypeChoice();
            if (clsLicense.IsLicenseExist(clsLocalDrivingLicnseApplications.Find(LDLAID).ApplicationID))
            {
                issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = false;
                showLicenseToolStripMenuItem.Enabled = true;
            }
            if (dgvLocalDrivingLicenseApplications.CurrentRow.Cells[6].Value.ToString() == "Completed")
            {
                addPerToolStripMenuItem.Enabled = false;
                cmsCancelApplication.Enabled = false;
                deleteApplicationToolStripMenuItem.Enabled = false;
                sechduleTestsToolStripMenuItem.Enabled = false;
                issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = false;
                showLicenseToolStripMenuItem.Enabled = true;
            }
        }

        private void issueDrivingLicenseFirstTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LDLAID = Convert.ToInt32(dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            frmLicesnseIssue frm = new frmLicesnseIssue(LDLAID);
            frm.ShowDialog();
            _RefrechLocalDrivingLicenseApplications();
        }

        private void sechduleVisionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageTest frm = new frmManageTest(Convert.ToInt32(dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
            _RefrechLocalDrivingLicenseApplications();

        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int LicenseID = 0;
            int ApplicationID = clsLocalDrivingLicnseApplications.Find(Convert.ToInt32(dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value)).ApplicationID;
            clsLicense.GetLicenseIDByApplcation(ApplicationID, ref LicenseID);
            frmDriverLicenseInfo frm = new frmDriverLicenseInfo(LicenseID);
            frm.ShowDialog();



        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ApplicationID = clsLocalDrivingLicnseApplications.Find(Convert.ToInt32(dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value)).ApplicationID;
            int PersonID = clsApplication.Find(ApplicationID).applicationPersonID;
            frmShowDriverLicenseHistory frm = new frmShowDriverLicenseHistory(PersonID);
            frm.ShowDialog();


        }
    }
}


