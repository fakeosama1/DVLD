using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_BusinessLayer;

namespace DVLD.Controls
{
    public partial class ctrUserDetails: UserControl
    {
        public ctrUserDetails()
        {
            InitializeComponent();
        }
        private clsUser _User;
        public void TheUserDetails(int UserID)
        {
            if (UserID != -1)
            {
                _User = clsUser.Find(UserID);
                lblUserID.Text = _User.UserID.ToString();
                lblUsername.Text = _User.Username;
                lblIsActive.Text = (_User.IsActive == 1) ? "Yes" : "No";
            }

        }
    }
}
