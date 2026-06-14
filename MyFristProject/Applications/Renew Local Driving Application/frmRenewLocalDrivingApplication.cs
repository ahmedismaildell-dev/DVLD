using DVLD_BuisnessLayer;
using MyFristProject.Global_Classess;
using MyFristProject.Licenses;
using MyFristProject.Licenses.License_History;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace MyFristProject.Applications.Renew_LocalDriving_Application
{
    public partial class frmRenewLocalDrivingApplication : Form
    {
        public frmRenewLocalDrivingApplication()
        {
            InitializeComponent();
        }
        private int _NewLicenseID;
        clsLicense _License;
        enum enApplicationType { RenewLicenseApplication = 2 }
        enum ApplicationStatus { New = 1, Completed = 3 }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void frmRenewLocalDrivingApplication_Load(object sender, EventArgs e)
        {
            ctrlLicenseApplication1.txtLicenseIDFocus();

            lblApplicationDate.Text = clsForrmat.DateToShort(DateTime.Now);
            lblIssueDate.Text = lblApplicationDate.Text;

            lblExpirationDate.Text = "???";
            lblApplicationFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.RenewDrivingLicense).ApplicationFees.ToString();
            lblCreatedBy.Text = clsGlobal.CurrentUser.UserName;
        }
        private void ctrlLicenseApplication1_OnFindLicenseComplete(int obj)
        {
            int SelectedLicenseID = obj;


            lblOldLicenseID.Text = SelectedLicenseID.ToString();

            llblShowLicenseApplication.Enabled = (SelectedLicenseID != -1);

            if (SelectedLicenseID == -1)

            {
                return;
            }
            
                lblLicenseFees.Text = _License.PaidFees.ToString();
                lblApplicationFees.Text = clsApplicationType.Find((int)enApplicationType.RenewLicenseApplication).ApplicationFees.ToString();
                lblExpirationDate.Text = _License.ExpirationDate.ToString();
                lblCreatedBy.Text = clsGlobal.CurrentUser.UserID.ToString();
              lblTotalFees.Text = (Convert.ToSingle(lblApplicationFees.Text) + Convert.ToSingle(lblLicenseFees.Text)).ToString();

            //check the license is not Expired.
            if (!ctrlLicenseApplication1.SelectedLicenseInfo.IsLicenseExpired())
            {
                MessageBox.Show("Selected License is not yet expiared, it will expire on: " + clsForrmat.DateToShort(ctrlLicenseApplication1.SelectedLicenseInfo.ExpirationDate)
                    , "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenewLicense.Enabled = false;
                return;
            }

            //check the license is not Expired.
            if (!ctrlLicenseApplication1.SelectedLicenseInfo.IsActive)
            {
                MessageBox.Show("Selected License is not Not Active, choose an active license."
                    , "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenewLicense.Enabled = false;
                return;
            }
            llblShowLicenseApplication.Enabled = true;
            
        }        
        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Renew the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            clsLicense NewLicense =
             ctrlLicenseApplication1.SelectedLicenseInfo.RenewLicense(txtNotes.Text, clsGlobal.CurrentUser.UserID);

            if (NewLicense == null)
            {
                MessageBox.Show("Faild to Renew the License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            lblILApplicationID.Text = NewLicense.ApplicationID.ToString();
            _NewLicenseID = NewLicense.LicenseID;
            lblRenewLicenseID.Text = NewLicense.LicenseID.ToString();

            MessageBox.Show("Licensed Renewed Successfully with ID=" + _NewLicenseID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ctrlLicenseApplication1.FilterEnabled = false;
            btnRenewLicense.Enabled = false;
            llblShowLicenseInfo.Enabled = true;
        }

        private void llblShowLicenseApplication_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseHistory frm = new frmLicenseHistory(ctrlLicenseApplication1.SelectedLicenseInfo.DriverInfo.PersonID);
            frm.ShowDialog();   
        }

        private void llblShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseInfo frm = new frmLicenseInfo(_NewLicenseID);
            frm.ShowDialog();
        }

        

        private void ctrlLicenseApplication1_Load(object sender, EventArgs e)
        {

        }
    }
       
    }
