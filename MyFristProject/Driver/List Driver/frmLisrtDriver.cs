using DVLD_BuisnessLayer;
using MyFristProject.Licenses.International_License_Info;
using MyFristProject.Licenses.License_History;
using MyFristProject.People;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyFristProject.Driver.List_Driver
{
    public partial class frmLisrtDriver : Form
    {
        public frmLisrtDriver()
        {
            InitializeComponent();
        }
        DataTable _dtDriver;
        private void _ImplementFilter()
        {
            string FilterString = "";

            switch(cbFilter.Text)
            {
                case "Driver ID":
                    FilterString= "DriverID";
                    break;
                case "Person ID":
                    FilterString = "PersonID";
                    break;
                case "National No":
                    FilterString = "NationalNo";
                    break;
                case "Full Name":
                    FilterString = "FullName";
                    break;
               
                case "Active License":
                    FilterString = "ActiveLicense";
                    break;

            }
            if (txtFilter.Text == "")
            {
                _dtDriver.DefaultView.RowFilter = "";
                lblRecord.Text = dgvDrivernDetials.Rows.Count.ToString();
                return;
            }

            if (cbFilter.Text == "National No"|| cbFilter.Text == "Full Name")
                _dtDriver.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%' ", FilterString, txtFilter.Text.Trim());
            
            else
                _dtDriver.DefaultView.RowFilter = string.Format("[{0}]={1}", FilterString, txtFilter.Text.Trim());
            
            lblRecord.Text = dgvDrivernDetials.Rows.Count.ToString();


        }

        private void _ImplementFilterIsActive()
        {
            string FilterString = "IsActive";

          
            if (cbIsActive.Text == "All")
            {
                _dtDriver.DefaultView.RowFilter = "";
                lblRecord.Text = dgvDrivernDetials.Rows.Count.ToString();
                return;
            }

            if (cbIsActive.Text == "True" )
                _dtDriver.DefaultView.RowFilter = string.Format("[{0}]={1} ",FilterString,cbIsActive.Text.Trim() );

            else
                _dtDriver.DefaultView.RowFilter = string.Format("[{0}]={1}", FilterString, cbIsActive.Text.Trim());

            lblRecord.Text = dgvDrivernDetials.Rows.Count.ToString();


        }


        private void frmLisrtDriver_Load(object sender, EventArgs e)
        {
            cbIsActive.Visible = false;
            cbFilter.SelectedIndex = 0;
            _dtDriver =clsDriver.GetAllDrivers();
            dgvDrivernDetials.DataSource = _dtDriver;
            lblRecord.Text= dgvDrivernDetials.Rows.Count.ToString();
            if(dgvDrivernDetials.Rows.Count>0)
            {

                dgvDrivernDetials.Columns[0].HeaderText = "Driver ID";
                dgvDrivernDetials.Columns[0].Width = 110;

                dgvDrivernDetials.Columns[1].HeaderText = "Person ID";
                dgvDrivernDetials.Columns[1].Width = 110;

                dgvDrivernDetials.Columns[2].HeaderText = "National No";
                dgvDrivernDetials.Columns[2].Width = 180;

                dgvDrivernDetials.Columns[3].HeaderText = "Full Name";
                dgvDrivernDetials.Columns[3].Width = 320;

                dgvDrivernDetials.Columns[4].HeaderText = "Date";
                dgvDrivernDetials.Columns[4].Width = 200;

                dgvDrivernDetials.Columns[5].HeaderText = "Active License";
                dgvDrivernDetials.Columns[5].Width = 110;

                
            }
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            _ImplementFilter();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilter.SelectedIndex == 0)
            {
                txtFilter.Visible = false;
                cbIsActive.Visible = false;
                return;

            }

            if (cbFilter.SelectedIndex == 5)
            {
                cbIsActive.Visible = true;
                txtFilter.Visible = false;
                return;
            }

            if (cbFilter.SelectedIndex != 0|| cbFilter.SelectedIndex == 5)
            {
                txtFilter.Visible = true;
                cbIsActive.Visible = false;
                return;

            }

            
        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            _ImplementFilterIsActive();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvDrivernDetials.CurrentRow.Cells[1].Value;

            frmPersonDetails frm = new frmPersonDetails(PersonID);
            frm.ShowDialog();
        }

        private void toolStripSeparator1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Not implemented yet.");
        }

            private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvDrivernDetials.CurrentRow.Cells[1].Value;

            frmLicenseHistory frm = new frmLicenseHistory(PersonID);
            frm.ShowDialog();
        }
    }
}
