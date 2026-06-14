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
using static DVLD_BuisnessLayer.clsLicense;

namespace MyFristProject.Applications.Replacement_For_Damage_License
{
    public partial class frmReplaceLostOrDamagedLicense : Form
    {
        private int _SelectedLicense;
        private int _NewLicenseID;
        public frmReplaceLostOrDamagedLicense()
        {
            InitializeComponent();
        }

        private int _GetApplicationTypeID()
        {
            if (rbDamagedLicense.Checked)
                return (int)clsApplication.enApplicationType.ReplaceDamagedDrivingLicense;
            else
                return (int)clsApplication.enApplicationType.ReplaceDamagedDrivingLicense;

        }

        private enIssueReason _GetReasonIssue()
        {
            if (rbDamagedLicense.Checked)
                return clsLicense.enIssueReason.DamagedReplacement;
            else
                return clsLicense.enIssueReason.LostReplacement;

        }
        private void rbDamagedLicense_CheckedChanged(object sender, EventArgs e)
        {

            lblTitle.Text = "Replacement for Damaged License";
            this.Text = lblTitle.Text;
            lblApplicationFees.Text = clsApplicationType.Find(_GetApplicationTypeID()).ApplicationFees.ToString();
        }

        private void rbLostLicense_CheckedChanged(object sender, EventArgs e)
        {

            lblTitle.Text = "Replacement for Lost License";
            this.Text = lblTitle.Text;
            lblApplicationFees.Text = clsApplicationType.Find(_GetApplicationTypeID()).ApplicationFees.ToString();
        }
        private void frmReplaceLostOrDamagedLicense_Load(object sender, EventArgs e)
        {
            lblApplicationDate.Text = DateTime.Now.ToString();
            lblCreatedByUser.Text=clsGlobal.CurrentUser.UserName;

            rbDamagedLicense.Checked = true;

        }

        private void lblApplicationFees_Click(object sender, EventArgs e)
        {

        }

        private void ctrlLicenseApplication1_OnFindLicenseComplete(int obj)
        {
           int SelectedLicense = obj;

            lblOldLicenseID.Text = SelectedLicense.ToString();
            llShowLicenseHistory.Enabled = (SelectedLicense != -1);

            if(SelectedLicense!= -1)
            {
                return;
            }

            if (!ctrlLicenseApplication1.SelectedLicenseInfo.IsActive)
            {
                MessageBox.Show("Selected License is not Not Active, choose an active license."
                   , "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
               
                btnIssueReplacement.Enabled = true;
                return;
            }

            btnIssueReplacement.Enabled = true;

        }

        private void btnIssueReplacement_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Issue a Replacement for the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            clsLicense NewLicense =
                 ctrlLicenseApplication1.SelectedLicenseInfo.Release(_GetReasonIssue(),clsGlobal.CurrentUser.UserID);

            if(NewLicense==null)
            {
                MessageBox.Show("Faild to Issue a replacemnet for this  License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            lblApplicationID.Text = NewLicense.ApplicationID.ToString();
            _NewLicenseID = NewLicense.LicenseID;

            lblRreplacedLicenseID.Text = NewLicense.IssueDate.ToString();
            MessageBox.Show("", "");

            ctrlLicenseApplication1.FilterEnabled = false;
            btnIssueReplacement.Enabled = false;
            gbReplacementFor.Enabled = false;
            llShowLicenseInfo.Enabled = true;
           
            
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseHistory frm = new frmLicenseHistory(ctrlLicenseApplication1.SelectedLicenseInfo.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseInfo frm = new frmLicenseInfo(_NewLicenseID);
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
