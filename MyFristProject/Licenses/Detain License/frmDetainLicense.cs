using DVLD_BuisnessLayer;
using MyFristProject.Classes;
using MyFristProject.Global_Classess;
using MyFristProject.Licenses.Control;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyFristProject.Licenses.Detain_License
{
    public partial class frmDetainLicense : Form
    {
        private int _SelectedLicenseID;
        private int _DetainID;
        public frmDetainLicense()
        {
            InitializeComponent();
        }
        

        void LoadData()
        {

        }
        private void ctrlLicenseApplication1_Load(object sender, EventArgs e)
        {

        }
       
        private void ctrlLicenseApplication1_OnFindLicenseComplete(int obj)
        {
            _SelectedLicenseID = obj;
            lblLicenseID.Text = _SelectedLicenseID.ToString();
            llblShowLicenseApplication.Enabled = (_SelectedLicenseID != -1);

            if(_SelectedLicenseID==-1)
            {
                return;
            }

            //ToDo: make sure the license is not detained already.
            if (ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsDetained)
            {
                MessageBox.Show("Selected License i already detained, choose another one.", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtFineFees.Focus();
            btnDetain.Enabled = true;

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
           
        }

        private void frmDetainLicense_Load(object sender, EventArgs e)
        {
            lblCreatedByUser.Text = clsGlobal.CurrentUser.UserID.ToString();
            lblDetainDate.Text = DateTime.Now.ToString();
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {


            if (MessageBox.Show("Are you sure you want to detain this license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }


            _DetainID = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.Detain(Convert.ToSingle(txtFineFees.Text), clsGlobal.CurrentUser.UserID);
            if (_DetainID == -1)
            {
                MessageBox.Show("Faild to Detain License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }
            lblDetainID.Text = _DetainID.ToString();
            MessageBox.Show("License Detained Successfully with ID=" + _DetainID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

            llblShowLicenseInfo.Enabled = true;
            ctrlDriverLicenseInfoWithFilter1 .Enabled = false;
            btnDetain.Enabled = false;
            txtFineFees .Enabled = false;
        }

        private void txtFineFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFineFees.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFineFees, "Fees cannot be empty!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtFineFees, null);

            };

            if (!clsValidatoin.IsNumber(txtFineFees.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFineFees, "Invalid Number.");
            }
            else
            {
                errorProvider1.SetError(txtFineFees, null);
            };
        }
    }
}
