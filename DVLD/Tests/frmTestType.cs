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
    public partial class frmTestType: Form
    {
        public frmTestType()
        {
            InitializeComponent();
        }
        private void _RefreshPages()
        {
          dgvTestTypes.DataSource =clsTestType.GetAllTestType();


        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmTestType_Load(object sender, EventArgs e)
        {
            _RefreshPages();
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUpdateAddTestType frm = new frmUpdateAddTestType(Convert.ToInt32(dgvTestTypes.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
            _RefreshPages();

        }
    }
}
