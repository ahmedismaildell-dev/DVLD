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
using MyFristProject.Properties;

namespace MyFristProject.Driver.Control
{
    public partial class ctrlDriverInfo : UserControl
    {
        private clsLicense _License;
        private int _LicenseID;

        public ctrlDriverInfo()
        {
            InitializeComponent();
        }
        public int LicenseID
        {
            get { return _LicenseID; }
        }
        public clsLicense SelectedLicenseInfo { get { return _License; } }
        private void _LoadPhoto()
        {
            if (_License.DriverInfo.PersonInfo.Gendor == 0)
                pbPersonImage.Image = Resources.Male_512;
            else
                pbPersonImage.Image= Resources.Female_512;

            string ImagePath = _License.DriverInfo.PersonInfo.ImagePath;
            if (ImagePath != "")
            {
                if (File.Exists(ImagePath))
                {
                    pbPersonImage.ImageLocation = ImagePath;
                }
                else
                {
                    MessageBox.Show("Could not find this image: = " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }
        public void LoadInfo(int LicenseID)
        {
            _License = clsLicense.FindByLicenseID(LicenseID);

            if(_License == null)
            {
                MessageBox.Show("Could not find License ID = " + _LicenseID.ToString(),
                   "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _LicenseID = -1;
                return;
            }
            
            if (_License != null)
            {
                lblClass.Text = _License.LicenseClassInfo.ClassName;
                lblName.Text = _License.DriverInfo.PersonInfo.FullName;
                lblLicenseID.Text = _License.LicenseID.ToString();
                lblIsDetained.Text = _License.IsDetained?"Yes":"No";
                lblNationalNo.Text = _License.DriverInfo.PersonInfo.NationalNo;
                lblGendor.Text = _License.DriverInfo.PersonInfo.Gendor==0?"Male":"Female";
                lblIssueDate.Text = _License.IssueDate.ToString();
                lblNotes.Text = _License.Notes;
                lblIActive.Text = _License.IsActive?"Yes":"No";
                lblDateOfBirth.Text = _License.DriverInfo.PersonInfo.DateOfBirth.ToString();
                lblDriverID.Text = _License.DriverID.ToString();
                lblExpirationDate.Text = _License.ExpirationDate.ToString();

                _LoadPhoto();

            }

        }
        private void gbPersonInformation_Enter(object sender, EventArgs e)
        {

        }

        private void ctrlDriverInfo_Load(object sender, EventArgs e)
        {

        }
    }
}
