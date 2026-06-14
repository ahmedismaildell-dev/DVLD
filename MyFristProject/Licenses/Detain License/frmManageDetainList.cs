using DVLD_BuisnessLayer;
using MyFristProject.Applications.Release_Detain_Driving_Licenses;
using MyFristProject.Licenses.License_History;
using MyFristProject.People;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace MyFristProject.Licenses.Detain_License
{
    public partial class frmManageDetainList : Form
    {
        DataTable _dtDetainList;
        clsLicense _License;

        public frmManageDetainList()
        {
            InitializeComponent();
            
        }

        private void frmManageDetainList_Load(object sender, EventArgs e)
        {
            cbFilter.SelectedIndex = 0;
            cbIsRelease.SelectedIndex = 0;

            _dtDetainList = clsDetainedLicense.GetAllDetainedLicense();
            dgvDetainedLicenses.DataSource = _dtDetainList;
            if (dgvDetainedLicenses.Rows.Count > 0)
            {
                dgvDetainedLicenses.Columns[0].HeaderText = "D.ID";
                dgvDetainedLicenses.Columns[0].Width = 90;

                dgvDetainedLicenses.Columns[1].HeaderText = "L.ID";
                dgvDetainedLicenses.Columns[1].Width = 90;

                dgvDetainedLicenses.Columns[2].HeaderText = "D.Date";
                dgvDetainedLicenses.Columns[2].Width = 160;

                dgvDetainedLicenses.Columns[3].HeaderText = "Is Released";
                dgvDetainedLicenses.Columns[3].Width = 110;

                dgvDetainedLicenses.Columns[4].HeaderText = "Fine Fees";
                dgvDetainedLicenses.Columns[4].Width = 110;

                dgvDetainedLicenses.Columns[5].HeaderText = "Release Date";
                dgvDetainedLicenses.Columns[5].Width = 160;

                dgvDetainedLicenses.Columns[6].HeaderText = "N.No.";
                dgvDetainedLicenses.Columns[6].Width = 90;

                dgvDetainedLicenses.Columns[7].HeaderText = "Full Name";
                dgvDetainedLicenses.Columns[7].Width = 330;

                dgvDetainedLicenses.Columns[8].HeaderText = "Rlease App.ID";
                dgvDetainedLicenses.Columns[8].Width = 150;

            }

        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbFilter.Text == "Is Released")
            {
                txtFilter.Visible = false;
                cbIsRelease.Visible = true;
                cbIsRelease.Focus();
                cbIsRelease.SelectedIndex = 0;
            }
            else
            {
                txtFilter.Visible = (cbFilter.Text != "None");
                cbIsRelease.Visible = false;

                if(cbFilter.Text =="None")
                {
                    txtFilter.Enabled = false;
                }
                else
                    txtFilter.Enabled = true;


                txtFilter.Text = "";
                txtFilter.Focus();

            }
          
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string StringFilter = "";
            switch (cbFilter.Text)
            {

                case "D.ID":
                    StringFilter = "DetainID";
                    break;
                case "L.ID":
                    StringFilter = "LicenseID";
                    break;
                case "Is Released":
                    StringFilter = "IsReleased";
                    break;
                case "N.No":
                    StringFilter = "NationalNo";
                    break;
                case "Full Name":
                    StringFilter = "FullName";
                    break;
                case "Release App.ID":
                    StringFilter = "ReleaseApplicationID";
                    break;
                default:
                    StringFilter = "None";
                    break;

            }

            if ((txtFilter.Text == ""|| StringFilter=="None"))
            {
                _dtDetainList.DefaultView.RowFilter = "";
                lblRecord.Text = dgvDetainedLicenses.Rows.Count.ToString();
                return;
            }

          
            if (cbFilter.Text != "N.No" && cbFilter.Text != "Full Name")
                _dtDetainList.DefaultView.RowFilter = string.Format("[{0}]={1}", StringFilter, txtFilter.Text.Trim());
            else
                _dtDetainList.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", StringFilter, txtFilter.Text.Trim());

            lblRecord.Text = dgvDetainedLicenses.Rows.Count.ToString();

        }


        private void cbIsRelease_SelectedIndexChanged(object sender, EventArgs e)
        {
            string StringFilter = "";

            switch (cbFilter.Text)
            {
                case "All":
                    break;
                case "Yes":
                    StringFilter = "1";
                    break;
                case "No":
                    StringFilter = "0";
                    break;
                

            }

            if (cbIsRelease.Text == "All")
                _dtDetainList.DefaultView.RowFilter = "";
            else
                _dtDetainList.DefaultView.RowFilter = string.Format("[{0}]={1}", StringFilter, false);

            lblRecord.Text = dgvDetainedLicenses.Rows.Count.ToString();
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            frmDetainLicense frm = new frmDetainLicense();
            frm.ShowDialog();
           
        }
        private void button2_Click(object sender, EventArgs e)
        {
            frmReleaseDetainDrivingLicense frm = new frmReleaseDetainDrivingLicense();
            frm.ShowDialog();
        }
        private void tsmReleaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = clsLicense.FindByLicenseID((int)dgvDetainedLicenses.CurrentRow.Cells[1].Value).LicenseID;

            frmReleaseDetainDrivingLicense frm = new frmReleaseDetainDrivingLicense(LicenseID);
            frm.ShowDialog();
            

        }

        private void tsmShowDetials_Click(object sender, EventArgs e)
        {
            int PersonID = clsLicense.FindByLicenseID((int)dgvDetainedLicenses.CurrentRow.Cells[1].Value).DriverInfo.PersonID;

            frmPersonDetails frm =new frmPersonDetails(PersonID);
            frm.ShowDialog();
            frmManageDetainList_Load(null, null);

        }

        private void tsmShowLicense_Click(object sender, EventArgs e)
        {
           
            frmLicenseInfo frm =new frmLicenseInfo((int)dgvDetainedLicenses.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
            frmManageDetainList_Load(null, null);

        }

        private void tsmShowPersonLicenseHistory_Click(object sender, EventArgs e)
        {
            int PersonID = clsLicense.FindByLicenseID((int)dgvDetainedLicenses.CurrentRow.Cells[1].Value).DriverInfo.PersonID;

            frmLicenseHistory frm = new frmLicenseHistory(PersonID);
            frm.ShowDialog();

            frmManageDetainList_Load(null, null);
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            tsmReleaseDetainedLicenseToolStripMenuItem.Enabled = !(bool)dgvDetainedLicenses.CurrentRow.Cells[3].Value;
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilter.Text == "Detain ID" || cbFilter.Text == "Release Application ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}
