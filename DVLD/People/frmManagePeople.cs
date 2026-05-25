using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_BusinessLayer;
namespace DVLD.People
{
    public partial class frmManagePeople : Form
    {
        public frmManagePeople()
        {
            InitializeComponent();
        }
        private void _RefrechPeople()
        {
            dgvPeople.DataSource = clsPerson.GetAllPeople(cbFilterBy.Text, txtSearch.Text);

        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.SelectedItem.ToString() == "None")
            {
                txtSearch.Visible = false;
                return;
            }
            else
            {
                txtSearch.Visible = true;
                _RefrechPeople();
            }


        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            _RefrechPeople();
        }



        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson frm = new frmAddUpdatePerson(-1);
            frm.ShowDialog();

            _RefrechPeople();

        }

        private void ManagePeople_Load(object sender, EventArgs e)
        {
            _RefrechPeople();
        }

        private void cmsPeople_Opening(object sender, CancelEventArgs e)
        {

        }

        private void addPerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson frm = new frmAddUpdatePerson(-1);
            frm.ShowDialog();

            _RefrechPeople();
        }

        private void deletePersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete Person [" + dgvPeople.CurrentRow.Cells[0].Value + "]", "Confirm Delete", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (clsPerson.DeletePeople(Convert.ToInt32(dgvPeople.CurrentRow.Cells[0].Value)))
                {
                    MessageBox.Show("Person Deleted Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefrechPeople();
                }
                else
                {
                    MessageBox.Show("Error Deleting Person", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);



                }
            }
        }

        private void updatePersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson frm = new frmAddUpdatePerson(Convert.ToInt32(dgvPeople.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
            _RefrechPeople();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmViewPersonDetails frm = new frmViewPersonDetails(Convert.ToInt32(dgvPeople.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
            _RefrechPeople();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
