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

namespace MyFristProject.Applications.New_International_License_Application.International_License_List_Manage
{
    public partial class frmInternationalLicenseListManage : Form
    {
        DataTable _dtInternationalLicense;
        public frmInternationalLicenseListManage()
        {
            InitializeComponent();
           
        }
    
        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilter.Text == "Is Active")
            {
                txtFilter.Visible = false;
                cbIsActive.Visible = true;
                cbIsActive.Focus();
                cbIsActive.SelectedIndex= 0;

            }
            else
            {
                txtFilter.Visible = (txtFilter.Text != "None");
                cbIsActive.Visible = false;

                if (cbFilter.Text == "None") 
                    txtFilter.Enabled = false;
                else
                    txtFilter.Enabled = true;

                txtFilter.Text = "";
                txtFilter.Focus();
            }
        }
        private void frmInternationalLicenseListManage_Load(object sender, EventArgs e)
        {
           
            cbFilter.SelectedIndex = 0;

            _dtInternationalLicense = clsInternationalLicense.GetAllInternationalLicenses();
            dgvInternationalLicenses.DataSource = _dtInternationalLicense;
            lblRecord.Text = dgvInternationalLicenses.Rows.Count.ToString();
            if (dgvInternationalLicenses.Rows.Count > 0)
            {

                dgvInternationalLicenses.Columns[0].HeaderText = "Int.License ID";
                dgvInternationalLicenses.Columns[0].Width = 160;

                dgvInternationalLicenses.Columns[1].HeaderText = "Application ID";
                dgvInternationalLicenses.Columns[1].Width = 150;

                dgvInternationalLicenses.Columns[2].HeaderText = "Driver ID";
                dgvInternationalLicenses.Columns[2].Width = 130;

                dgvInternationalLicenses.Columns[3].HeaderText = "L.License ID";
                dgvInternationalLicenses.Columns[3].Width = 130;

                dgvInternationalLicenses.Columns[4].HeaderText = "Issue Date";
                dgvInternationalLicenses.Columns[4].Width = 180;

                dgvInternationalLicenses.Columns[5].HeaderText = "Expiration Date";
                dgvInternationalLicenses.Columns[5].Width = 180;

                dgvInternationalLicenses.Columns[6].HeaderText = "Is Active";
                dgvInternationalLicenses.Columns[6].Width = 120;

            }
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string StringFilter = "";
            switch (cbFilter.Text)
            {
                case "int.License ID":
                    StringFilter = "InternationalLicenseID";
                    break;
                case "Application ID":
                    StringFilter = "ApplicationID";
                    break;
                case "L.License":
                    StringFilter = "IssuedUsingLocalLicenseID";
                    break;
                default:
                    StringFilter = "IsActive";
                    break;

            }

           

            if (txtFilter.Text == "" || StringFilter == "None")
            {
                _dtInternationalLicense.DefaultView.RowFilter = "";
                lblRecord.Text = dgvInternationalLicenses.Rows.Count.ToString();
                return;
            }

            if (cbFilter.Text != "None")
            {

                _dtInternationalLicense.DefaultView.RowFilter = string.Format("[{0}]={1}", StringFilter, txtFilter.Text);
                lblRecord.Text = dgvInternationalLicenses.Rows.Count.ToString();
               
            }
        }
        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            string StringFilter = "";
            string FilterValue = cbIsActive.Text;

            switch (cbIsActive.Text)
            {
                case "All":
                    break;
                case "True":
                    StringFilter = "1";
                    break;
                default:
                    StringFilter = "0";
                    break;

            }


            if (FilterValue == "All")
                _dtInternationalLicense.DefaultView.RowFilter = "";
            else
                _dtInternationalLicense.DefaultView.RowFilter = string.Format("[{0}]={1}", StringFilter, txtFilter.Text);

            lblRecord.Text = dgvInternationalLicenses.Rows.Count.ToString();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddPeople_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplication frm = new frmNewInternationalLicenseApplication();
            frm.ShowDialog();
            frmInternationalLicenseListManage_Load(null, null);
        }

        private void tsmShowPersonLicenseHistory_Click(object sender, EventArgs e)
        {
            clsApplication Application = clsApplication.FindBaseApplication((int)dgvInternationalLicenses.CurrentRow.Cells[1].Value);
            frmLicenseHistory frm = new frmLicenseHistory(Application.ApplicantPersonID);
            frm.ShowDialog();   
        }

        private void tsmShowDetials_Click(object sender, EventArgs e)
        {
            clsApplication Application = clsApplication.FindBaseApplication((int)dgvInternationalLicenses.CurrentRow.Cells[1].Value);
            frmPersonDetails frm = new frmPersonDetails(Application.ApplicantPersonID);
            frm.ShowDialog();
        }

        private void tsmShowLicense_Click(object sender, EventArgs e)
        {
            frmInternationalLicenseInfo frm = new frmInternationalLicenseInfo((int)dgvInternationalLicenses.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        }
    }
}
