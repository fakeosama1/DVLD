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
using DVLD.People;
namespace DVLD
{
    public partial class frmMangeInternationalLicense: Form
    {
        public frmMangeInternationalLicense()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void _RefreshInternationalLicense()
        {
            dgvInternationalLicense.DataSource = clsInternationalLicenses.GetAllInternationalLicenses();
        }
        private void btnAddNewApplication_Click(object sender, EventArgs e)
        {
            frmInternationalLicenseApplication frm = new frmInternationalLicenseApplication();
            frm.ShowDialog();
            _RefreshInternationalLicense();


        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int InternationalLicenseID = Convert.ToInt32(dgvInternationalLicense.CurrentRow.Cells[0].Value);
            int PersonID = clsDriver.Find(clsInternationalLicenses.Find(InternationalLicenseID).DriverID).PersonID;
            frmViewPersonDetails frm = new frmViewPersonDetails(PersonID);
            frm.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int InternationalLicenseID = Convert.ToInt32(dgvInternationalLicense.CurrentRow.Cells[0].Value);
            int PersonID = clsDriver.Find(clsInternationalLicenses.Find(InternationalLicenseID).DriverID).PersonID;
            frmShowDriverLicenseHistory frm = new frmShowDriverLicenseHistory(PersonID);
            frm.ShowDialog();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int InternationalLicenseID = Convert.ToInt32(dgvInternationalLicense.CurrentRow.Cells[0].Value);
            frmInternationalLicenseDrivingInfo frm = new frmInternationalLicenseDrivingInfo(InternationalLicenseID);
            frm.ShowDialog();

        }

        private void frmMangeInternationalLicense_Load(object sender, EventArgs e)
        {
            _RefreshInternationalLicense();
        }
    }
}
