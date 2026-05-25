using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.People
{
    public partial class frmViewPersonDetails: Form
    {
        public int PersonID
        {
            set;
            get;
        }
        public frmViewPersonDetails(int personID)
        {
            InitializeComponent();
            PersonID = personID;
        }

        private void ViewDetails_Load(object sender, EventArgs e)
        {
            person_details2.Person_details_Load(PersonID);

        }
    }
}
