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
    public partial class frmShowDriverLicenseHistory: Form
    {
        public frmShowDriverLicenseHistory(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;
        }
        private int _PersonID;
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmShowDriverLicenseHistory_Load(object sender, EventArgs e)
        {
            ctrPersonLicenseHistorycs1._LoadDriverHistory(_PersonID);
            person_details_WithFilter1.LoadPersonDetailsByOuterSource(_PersonID);

        }
    }
}
