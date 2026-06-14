using DVLD_BuisnessLayer;
using MyFristProject.Global_Classess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyFristProject.Applications.New_Load_Driving_License_Application
{
    public partial class frmAddUpdateLocalDrivingApplicationList : Form
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode _Mode;
        int _LocalDrivingLicenseApplicationID;
        int _SelectedPersonID;
        clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
        

        public frmAddUpdateLocalDrivingApplicationList()
        {
            InitializeComponent();
            _Mode =enMode.AddNew;


        }
        public frmAddUpdateLocalDrivingApplicationList(int LocalDrivingLicenseApplicationID)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _Mode=enMode.Update;

        }

        private void ctrlPersonInfoWithFilter1_Load(object sender, EventArgs e)
        {

        }
        private void _FillLicenseClasseInComoboBox()
        {
            DataTable dtLicenseClasses = clsLicenseClasse.GetAllLicenseClasse();

            foreach (DataRow row in dtLicenseClasses.Rows)
            {

                cbLicenseClasse.Items.Add(row["ClassName"]);

            }

        }
        private void _ResetDefualtValues()
        {
            _FillLicenseClasseInComoboBox();

            if (_Mode ==enMode.AddNew)
            {
                lblTitle.Text = "New Local Driving License Application";
                this.Text = "New Local Driving License Application";
                _LocalDrivingLicenseApplication = new clsLocalDrivingLicenseApplication();
                ctrlPersonInfoWithFilter1.FilterFocus();
                tpApplicationInfo.Enabled = false;

                cbLicenseClasse.SelectedIndex = 2;
                lblApplicationDate.Text = DateTime.Now.ToString();
                lblApplicationFees.Text=clsApplicationType.Find((int)clsApplication.enApplicationType.NewDrivingLicense).ApplicationFees.ToString();
                lblCreatedBy.Text=clsGlobal.CurrentUser.UserID.ToString();
                
            }
            else
            {
                lblTitle.Text = "Update Local Driving License Application";
                this.Text = "Update Local Driving License Application";

                tpApplicationInfo.Enabled = true;
                btnSave.Enabled = true;    
            }
        }

        private void _LoadData()
        {
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicationID(_LocalDrivingLicenseApplicationID);

            if(_LocalDrivingLicenseApplication==null)
            {
                MessageBox.Show("No Application with ID = " + _LocalDrivingLicenseApplicationID, "Application Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();

                return;
            }

            ctrlPersonInfoWithFilter1.LoadPersonInfo(_LocalDrivingLicenseApplication.ApplicantPersonID);
            lblApplicationDate.Text = clsForrmat.DateToShort( _LocalDrivingLicenseApplication.ApplicationDate);
            cbLicenseClasse.SelectedIndex = cbLicenseClasse.FindString(clsLicenseClasse.Find(_LocalDrivingLicenseApplication.LicenseClassID).ClassName);
            lblApplicationFees.Text = clsApplicationType.Find(_LocalDrivingLicenseApplication.ApplicationTypeID).ApplicationFees.ToString();
            lblCreatedBy.Text = _LocalDrivingLicenseApplication.CreatedByUserID.ToString();
        }
        private void frmAddUpdateLocalDrivingApplicationList_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if (_Mode == enMode.Update)
                _LoadData();
        }
        private void btnNext_Click(object sender, EventArgs e)
        {

            if (_Mode == enMode.Update)
            {
                btnSave.Enabled = true;
                tpApplicationInfo.Enabled = true;
                tcApplicationInfo.SelectedTab = tcApplicationInfo.TabPages["tpApplicationInfo"];
                return;
            }

            if (ctrlPersonInfoWithFilter1.PersonID != null)
            {
                btnSave.Enabled = true;
                tpApplicationInfo.Enabled = true;
                tcApplicationInfo.SelectedTab = tcApplicationInfo.TabPages["tpApplicationInfo"];

            }
            else
            {
                MessageBox.Show("Please Select a Person", "Select a Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ctrlPersonInfoWithFilter1.FilterFocus();
            }

        }

        clsApplication Application;
       
     

        private void CreateApplicaton()
        {
            

           
        }
        private void tcApplicationInfo_Click(object sender, EventArgs e)
        {
            _FillLicenseClasseInComoboBox();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
           
            int LicenseClasseID = clsLicenseClasse.Find(cbLicenseClasse.Text).LicenseClassID;

            int ActiveApplicationID = clsLocalDrivingLicenseApplication.GetActiveApplicationIDForLicenseClass(ctrlPersonInfoWithFilter1.PersonID, clsApplication.enApplicationType.NewDrivingLicense, LicenseClasseID);

            if (ActiveApplicationID != -1)
            {
                MessageBox.Show("Choose another License Class, the selected Person Already have an active application for the selected class with id=" + ActiveApplicationID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbLicenseClasse.Focus();
                return;
            }

            //check if user already have issued license of the same driving  class.
            if (clsLicense.IsLicenseExistByPersonID(_SelectedPersonID, LicenseClasseID))
            {

                MessageBox.Show("Person already have a license with the same applied driving class, Choose diffrent driving class", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            
            _LocalDrivingLicenseApplication.ApplicationTypeID =(int)clsApplication.enApplicationType.NewDrivingLicense;
            _LocalDrivingLicenseApplication.ApplicationDate = Convert.ToDateTime(lblApplicationDate.Text);
            _LocalDrivingLicenseApplication.ApplicantPersonID = _SelectedPersonID;
            _LocalDrivingLicenseApplication.ApplicationStatus = clsApplication.enApplicationStatus.New;
            _LocalDrivingLicenseApplication.LastStatusDate = Convert.ToDateTime(lblApplicationDate.Text);
            _LocalDrivingLicenseApplication.PaidFees =Convert.ToSingle(lblApplicationFees.Text);
            _LocalDrivingLicenseApplication.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            _LocalDrivingLicenseApplication.ApplicationID = Application.ApplicationID;
            _LocalDrivingLicenseApplication.LicenseClassID = LicenseClasseID;

            
           
            if (_LocalDrivingLicenseApplication.Save())
            {
                MessageBox.Show("Data Saved Successfully.");
                lblLoadDrivingApplicationID.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            }
                
            else
                MessageBox.Show("Error: Data Applications Is not Saved Successfully.");

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ctrlPersonInfoWithFilter1_OnPersonSelected(int obj)
        {
            _SelectedPersonID=obj;  
        }

        private void frmAddUpdateLocalDrivingApplicationList_Activated(object sender, EventArgs e)
        {
            ctrlPersonInfoWithFilter1.FilterFocus();
        }
    }
}
