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
    public partial class frmManageUser : Form
    {
        public frmManageUser()
        {
            InitializeComponent();
        }
        private string _theSearchResult;
        private void _RefrechPeople()
        {

            dgvUser.DataSource = clsUser.GetAllUsers(cbFilterBy.Text, _theSearchResult);


        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            _theSearchResult = txtSearch.Text;
            _RefrechPeople();
        }
        private void IsActiveSelected()
        {

            if (cbIsActiveChoice.SelectedItem == null)
            {
                _theSearchResult = "ALL";  
                return;
            }
            string selected = cbIsActiveChoice.SelectedItem.ToString();
            if (selected == "Yes")
                _theSearchResult = "1";
            else if (selected == "No")
                _theSearchResult = "0";
            else _theSearchResult = "All";
        }
        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.SelectedItem.ToString() == "None")
            {
                txtSearch.Visible = false;
                cbIsActiveChoice.Visible = false;
                return;
            }
            else if (cbFilterBy.SelectedItem.ToString() == "IsActive")
            {

                txtSearch.Visible = false;
                cbIsActiveChoice.Visible = true;
                IsActiveSelected();
                _RefrechPeople();
            }
            else
            {
                cbIsActiveChoice.Visible = false;
                txtSearch.Visible = true;

                _RefrechPeople();
            }
        }

        private void btnAddNewUser_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frm = new frmAddUpdateUser(-1);
            frm.ShowDialog();

            _RefrechPeople();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowUserDeatils frm = new frmShowUserDeatils(Convert.ToInt32(dgvUser.CurrentRow.Cells[0].Value));
            frm.ShowDialog();

        }

        private void frmManageUser_Load(object sender, EventArgs e)
        {
         
            _RefrechPeople();
        }

        private void cbIsActiveChoice_SelectedIndexChanged(object sender, EventArgs e)
        {
            IsActiveSelected();
            _RefrechPeople();
        }

        private void addPerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frm = new frmAddUpdateUser(-1);
            frm.ShowDialog();

            _RefrechPeople();
        }

        private void updatePersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frm = new frmAddUpdateUser(Convert.ToInt32(dgvUser.CurrentRow.Cells[0].Value));
            frm.ShowDialog();

            _RefrechPeople();
        }

        private void deletePersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete User [" + dgvUser.CurrentRow.Cells[0].Value + "]", "Confirm Delete", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (clsUser.DeleteUser(Convert.ToInt32(dgvUser.CurrentRow.Cells[0].Value)))
                {
                    MessageBox.Show("User Deleted Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefrechPeople();
                }
                else
                {
                    MessageBox.Show("Error Deleting Person", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);



                }
            }
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {


            frmChangePassword frm = new frmChangePassword(Convert.ToInt32(dgvUser.CurrentRow.Cells[0].Value));
            frm.ShowDialog();

        }
    }
}
