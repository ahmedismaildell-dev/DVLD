using DVLD_BuisnessLayer;
using MyFristProject.Global_Classess;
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

namespace MyFristProject.Applications.Release_Detain_Driving_Licenses
{
    public partial class frmReleaseDetainDrivingLicense : Form
    {

        private int _SelectedLicenseID;
        private int _RelaseID;

        public frmReleaseDetainDrivingLicense()
        {
            InitializeComponent();
        }
        public frmReleaseDetainDrivingLicense(int LicenseID)
        {
            InitializeComponent();
            
            ctrlLicenseApplication1.LoadLicenseInfo(LicenseID);
        }
        public enum enApplicationType { NewLocalDrivingLicenseService = 1, RenewDrivingLicenseService = 2, ReplacementforLostDrivingLicense = 3, ReplacementforaDamagedDrivingLicense = 4, ReleaseDetainedDrivingLicsense = 5, NewInternationalLicense = 6, RetakeTest = 7 };

        int _UserID;
        int _LicenseID;
        
        private void ctrlLicenseApplication1_OnFindLicenseComplete(int obj)
        {
            _SelectedLicenseID = obj;
            lblLicenseID.Text = _SelectedLicenseID.ToString();
            llblShowLicenseApplication.Enabled = (_SelectedLicenseID != -1);

            if(_SelectedLicenseID==-1)
            {
                return;
            }

            if (!ctrlLicenseApplication1.SelectedLicenseInfo.IsDetained)
            {
                MessageBox.Show("Selected License i already not detained, choose another one.", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblApplicationFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense).ApplicationFees.ToString();
            lblDetainID.Text= ctrlLicenseApplication1.SelectedLicenseInfo.DetainedInfo.DetainID.ToString();

            lblDetainDate.Text = ctrlLicenseApplication1.SelectedLicenseInfo.DetainedInfo.DetainDate.ToString();
            lblFineFees.Text = ctrlLicenseApplication1.SelectedLicenseInfo.DetainedInfo.FineFees.ToString();

            lblTotalFees.Text = (Convert.ToSingle(lblApplicationFees.Text) + Convert.ToSingle(lblFineFees.Text)).ToString();
            lblLicenseID.Text = ctrlLicenseApplication1.SelectedLicenseInfo.LicenseID.ToString();
            lblCreatedByUser.Text = ctrlLicenseApplication1.SelectedLicenseInfo.DetainedInfo.CreatedByUserInfo.UserName;
            btnIssue.Enabled = true;
        }
       
        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            int ApplicationID = 0;

            bool IsReleased = ctrlLicenseApplication1.SelectedLicenseInfo.ReleaseDetainedLicense(clsGlobal.CurrentUser.UserID,ref ApplicationID);

            if (!IsReleased)
            {
                MessageBox.Show("Faild to to release the Detain License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblApplicationID.Text = ApplicationID.ToString();

            MessageBox.Show("Detained License released Successfully ", "Detained License Released", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnIssue.Enabled = false;
            ctrlLicenseApplication1.FilterEnabled = false;
            llblShowLicenseInfo.Enabled = true;
        }

        private void frmReleaseDetainDrivingLicense_Load(object sender, EventArgs e)
        {
            
        }
    }
}
