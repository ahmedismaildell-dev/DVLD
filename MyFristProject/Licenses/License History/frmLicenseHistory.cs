using DVLD_BuisnessLayer;
using MyFristProject.Licenses.License_History.Control;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyFristProject.Licenses.License_History
{
    public partial class frmLicenseHistory : Form
    {
        int _LocalDrivingLicenseApplicationID;
        int _PersonID;
        clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
       
        enum enAppType { LocalApplicationType=1,InternationalApplicationType=6}

        public frmLicenseHistory()
        {
            InitializeComponent();
            
        }
        public frmLicenseHistory(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;
        }

       
        private void frmLicenseHistory_Load(object sender, EventArgs e)
        {
           if(_PersonID!=-1)
            {
                ctrlPersonInfoWithFilter1.LoadPersonInfo(_PersonID);
                ctrlPersonInfoWithFilter1.FilterEnable = false;

            }
            else
            {
                ctrlPersonInfoWithFilter1.FilterEnable=true;
                ctrlPersonInfoWithFilter1.FilterFocus();
            }

        }

      
        private void ctrlPersonInfoWithFilter1_OnPersonSelected(int obj)
        {
            _PersonID = obj;

            if (_PersonID == -1)
            {
                ctrlDriverLicense1.Clear();
            }
            else
                ctrlDriverLicense1.LoadInfoByPersonID(_PersonID);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
