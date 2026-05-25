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
    public partial class frmApplicationTypes: Form
    {
        public frmApplicationTypes()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void _RefrechApplicationTypes()
        {
            dgvApplicationsTypes.DataSource = DVLD_BusinessLayer.clsApplicationTypes.GetAllApplicationTypes();
        }
        private void frmApplicationTypes_Load(object sender, EventArgs e)
        {
            _RefrechApplicationTypes();
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUpdateApplicationsTypes frm = new frmUpdateApplicationsTypes(Convert.ToInt32(dgvApplicationsTypes.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
            _RefrechApplicationTypes();
        }
    }
}
