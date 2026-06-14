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
using System.IO;


namespace MyFristProject.Licenses
{
    public partial class frmLicenseInfo : Form
    {
        private int _LicenseID;
        public frmLicenseInfo(int LicenseID)
        {
            InitializeComponent();
            _LicenseID = LicenseID;
        }
        
        private void frmLicenseInfo_Load(object sender, EventArgs e)
        {
            ctrlDriverInfo1.LoadInfo(_LicenseID);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void gbPersonInformation_Enter(object sender, EventArgs e)
        {

        }
    }
}
