using MyFristProject.Applications;
using MyFristProject.Applications.Local_Driving_License_Application;
using MyFristProject.Applications.New_International_License_Application;
using MyFristProject.Applications.New_International_License_Application.International_License_List_Manage;
using MyFristProject.Applications.New_Load_Driving_License_Application;
using MyFristProject.Applications.Release_Detain_Driving_Licenses;
using MyFristProject.Applications.Renew_LocalDriving_Application;
using MyFristProject.Applications.Replacement_For_Damage_License;
using MyFristProject.Applications.Test_Type;
using MyFristProject.Driver.List_Driver;
using MyFristProject.Licenses.Detain_License;
using MyFristProject.Login;
using MyFristProject.User;
using MyFristProject.User.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyFristProject
{
    public partial class frmMain : Form
    {
        private int _UserID;
        private int _PersonID;
        frmLogin _frmLogin;

        public frmMain(frmLogin frm)
        {
            InitializeComponent();
            _frmLogin=frm;  


        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManagePeople frm = new frmManagePeople();
            frm.ShowDialog();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void lgoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void curentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUserInfo frm = new frmUserInfo(_UserID,_PersonID);
            frm.ShowDialog();
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            frmMangeUser frm = new frmMangeUser();
            frm.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frm =new frmChangePassword(_UserID);
            frm.ShowDialog();   
        }

        private void drivingLicenToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void manageApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void mangeApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageApplicationType frm = new frmManageApplicationType();
            frm.ShowDialog();
        }

        private void applicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageTestType frm = new frmManageTestType();    
            frm.ShowDialog();   
        }

        private void repleasmentForLostOrDamageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageDetainList frm = new frmManageDetainList();
            frm.ShowDialog();
        }

        private void localLicensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            frmAddUpdateLocalDrivingApplicationList frm = new frmAddUpdateLocalDrivingApplicationList(_UserID);
            frm.ShowDialog();   
        }

        private void localDrivingLicenseApplicationListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLocalDrivingLicenseApplicationList frm =new frmLocalDrivingLicenseApplicationList(); 
            frm.ShowDialog();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmLisrtDriver frm = new frmLisrtDriver();
            frm.ShowDialog();   
        }

        private void internationalLicensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplication frm = new frmNewInternationalLicenseApplication();
            frm.ShowDialog();
        }

        private void internationalDrivingLicenseApplicationListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmInternationalLicenseListManage frm=new frmInternationalLicenseListManage();
            frm.ShowDialog();
        }

        private void renweDrivingLicensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRenewLocalDrivingApplication frm =new frmRenewLocalDrivingApplication();
            frm.ShowDialog();   
        }

        private void releaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetainDrivingLicense frm = new frmReleaseDetainDrivingLicense(_UserID);
            frm.ShowDialog();   
        }

        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDetainLicense frm = new frmDetainLicense();
            frm.ShowDialog();   
        }

        private void releaseLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetainDrivingLicense frm =new frmReleaseDetainDrivingLicense(this._UserID);
            frm.ShowDialog();
        }

        private void tsmManageDetainedList_Click(object sender, EventArgs e)
        {
            frmManageDetainList frm =new frmManageDetainList();
            frm.ShowDialog();
        }

        private void relatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLocalDrivingLicenseApplicationList frm=new frmLocalDrivingLicenseApplicationList();
            frm.ShowDialog();
        }
    }
}
