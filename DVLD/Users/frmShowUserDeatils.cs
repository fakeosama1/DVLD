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

namespace DVLD.Users
{
    public partial class frmShowUserDeatils: Form
    {
       
        private int _UserID;
        public frmShowUserDeatils(int UserID)
        {
            InitializeComponent();
         
            _UserID = UserID;
        }

        private void frmShowUserDeatils_Load(object sender, EventArgs e)
        {
            ctrUserDetails1.TheUserDetails(_UserID);
            person_details1.Person_details_Load(clsUser.Find(_UserID).PersonID);

        }
    }
}
