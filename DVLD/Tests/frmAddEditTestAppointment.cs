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
    public partial class frmAddEditTestAppointment: Form
    {
        public int LDLAID { get; set; }
        public int TestAppointment { get; set; }
        public frmAddEditTestAppointment(int LDLAID,int TestAppointment)
        {
            InitializeComponent();
            this.LDLAID = LDLAID;
            this.TestAppointment = TestAppointment;
        }

        private void frmAddEditTestAppointment_Load(object sender, EventArgs e)
        {
            ctrPersonTestSchedule1.ThePersonTest(LDLAID, TestAppointment);
        }
    }
}
