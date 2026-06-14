using DVLD_BuisnessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DVLD_BuisnessLayer.clsTestType;

namespace MyFristProject.Test
{
    public partial class frmShechduleTest : Form
    {
        int _LocalDrivingLicenseApplicationID;
        clsTestType.enTestType _TestTypeID;
        int _AppointmentID = -1;
        public frmShechduleTest(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestTypeID, int AppointmentID = -1)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _TestTypeID = TestTypeID;
            _AppointmentID= AppointmentID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmShechduleTest_Load(object sender, EventArgs e)
        {
            ctrlSechduleTest1.TestTypeID = _TestTypeID;
            ctrlSechduleTest1.LoadInfoint(_LocalDrivingLicenseApplicationID, _AppointmentID);
        }
    }
}
