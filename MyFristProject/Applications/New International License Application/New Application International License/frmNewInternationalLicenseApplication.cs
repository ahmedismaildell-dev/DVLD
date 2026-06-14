using DVLD_BuisnessLayer;
using MyFristProject.Global_Classess;
using MyFristProject.Licenses;
using MyFristProject.Licenses.Control;
using MyFristProject.Licenses.International_License_Info;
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

namespace MyFristProject.Applications.New_International_License_Application
{
    public partial class frmNewInternationalLicenseApplication : Form
    {
        int _SelectedLicenseID;
        private int _InternationalLicenseID;
        public frmNewInternationalLicenseApplication()
        {
            InitializeComponent();
           
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            
        }

       

        

        private void ctrlLicenseApplication1_Load(object sender, EventArgs e)
        {
           
        }
        private void frmNewInternationalLicenseApplication_Load(object sender, EventArgs e)
        {
            lblApplicationDate.Text = DateTime.Now.ToString();
            lblIssueDate.Text = DateTime.Now.ToString();
            lblLocalLicenseID.Text = ctrlLicenseApplication1.SelectedLicenseInfo.LicenseID.ToString();
            lblExpirationDate.Text = DateTime.Now.AddYears(1).ToString();
            lblCreatedBy.Text = clsGlobal.CurrentUser.UserID.ToString();
            lblFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.NewInternationalLicense).ApplicationFees.ToString();
        }
        private void ctrlLicenseApplication1_OnFindLicenseComplete(int obj)
        {
            _SelectedLicenseID = obj;
            lblLocalLicenseID.Text=_SelectedLicenseID.ToString();
            llblShowLicenseApplication.Enabled = (_SelectedLicenseID!=-1);

            if(_SelectedLicenseID==-1)
            {
                return;
            }

          

            if (ctrlLicenseApplication1.SelectedLicenseInfo.LicenseClassInfo.LicenseClassID!=3)
            {
                MessageBox.Show("Selected License should be Class 3, select another one.", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int ActiveInternationalLicenseID = clsInternationalLicense.GetActiveInternationalLicenseIDByDriverID(ctrlLicenseApplication1.SelectedLicenseInfo.DriverID);

            if (ActiveInternationalLicenseID != -1)
            {
                MessageBox.Show("Person already have an active international license with ID = " + ActiveInternationalLicenseID.ToString(), "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssue.Enabled = false;
                _InternationalLicenseID=ActiveInternationalLicenseID;
                llblShowLicenseInfo.Enabled = true ;
                return;
            }

            btnIssue.Enabled = true;


        
        }
        private void btnIssue_Click(object sender, EventArgs e)
        {
            clsInternationalLicense InternationalLicense = new clsInternationalLicense();
            InternationalLicense.ApplicationDate = DateTime.Now;
            InternationalLicense.ApplicationStatus = clsApplication.enApplicationStatus.New;
            InternationalLicense.LastStatusDate = DateTime.Now;
            InternationalLicense.ApplicationTypeID = (int)clsApplication.enApplicationType.NewInternationalLicense;
            InternationalLicense.ApplicantPersonID = ctrlLicenseApplication1.SelectedLicenseInfo.DriverInfo.PersonID;
            InternationalLicense.PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.NewInternationalLicense).ApplicationFees;

            InternationalLicense.DriverID = ctrlLicenseApplication1.SelectedLicenseInfo.DriverID;
            InternationalLicense.IssueUsingLocalLicenseID = ctrlLicenseApplication1.SelectedLicenseInfo.LicenseID;
            InternationalLicense.IssueDate = DateTime.Now; ;
            InternationalLicense.ExpirationDate = DateTime.Now.AddYears(1);
            InternationalLicense.IsActive = true;
            InternationalLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            if (!InternationalLicense.Save())
            {
                MessageBox.Show("Faild to Issue International License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            lblILApplicationID.Text = InternationalLicense.ApplicationID.ToString();
            _InternationalLicenseID = InternationalLicense.ApplicationID;
            lblILLicenseID.Text = InternationalLicense.IssueUsingLocalLicenseID.ToString();
            MessageBox.Show("International License Issued Successfully with ID=" + InternationalLicense.InternationalLicenseID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

            llblShowLicenseInfo.Enabled = true;
            btnIssue.Enabled = false;
            ctrlLicenseApplication1.FilterEnabled = false;



        }
        private void llblShowLicenseApplication_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseHistory frm = new frmLicenseHistory(ctrlLicenseApplication1.SelectedLicenseInfo.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void llblShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmInternationalLicenseInfo frm = new frmInternationalLicenseInfo(_InternationalLicenseID);
            frm.ShowDialog();
        }

    }
}
