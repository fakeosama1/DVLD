using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_BusinessLayer;
namespace DVLD.People
{
    public partial class frmAddUpdatePerson: Form
    {
        public int  PersonID {
            set;
            get;
            }

        public frmAddUpdatePerson(int PersonID)
        {
            InitializeComponent();
            this.PersonID = PersonID;
            if(PersonID != -1)
            {
                txtPersonID.Text = PersonID.ToString();
            }
            newUpdatePerson1.DataBack += NewUpdatePersonDataBack;
        }
        private void Main_Load(object sender, EventArgs e)
        {
            newUpdatePerson1.thePersonID(PersonID);
        }
        private void NewUpdatePersonDataBack(object sender,int PersonID)
        { 
            this.PersonID = PersonID;
            txtPersonID.Text = PersonID.ToString();
        }

        private void newUpdatePerson1_Load(object sender, EventArgs e)
        {

        }
    }
}
