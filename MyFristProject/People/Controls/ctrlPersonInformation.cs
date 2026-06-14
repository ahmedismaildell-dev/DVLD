using DVLD_BuisnessLayer;
using MyFristProject.Properties;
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

namespace MyFristProject.People
{
    public partial class ctrlPersonInformation : UserControl
    {
        public int _PersonID=-1;
        private clsPeople _People;

        public int PersonID 
        { 
            get { return _PersonID; } 
        }
        public clsPeople SelectedPersonInfo
        {
            get { return _People; }
        }
        public ctrlPersonInformation()
        {
            InitializeComponent();
        }

        public void LoadPersonInfo(int PersonID)
        {
            _People = clsPeople.Find(PersonID);

            if (_People == null)
            {
                ResetPersonInfo();

                MessageBox.Show("No Person with PersonID  = " + PersonID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; 
            }

            _FillPersonInfo();
        }

        public void LoadPersonInfo(string NationalNo)
        {
            _People = clsPeople.Find(NationalNo);

            if (_People == null)
            {
                ResetPersonInfo();

                MessageBox.Show("No Person with National No. = " + NationalNo.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            _FillPersonInfo();
        }

        private void _FillPersonInfo()
        {
            lblPesonID.Text = _People.PersonID.ToString();
            _PersonID = _People.PersonID;
            lblName.Text = _People.FirstName+ " "+ _People.SecondName +" "+ _People.ThirdName + " " + _People.LastName;
            lblNationalNo.Text = _People.NationalNo;
            lblGendor.Text = _People.Gendor == 0 ? "Male" : "Female";
            lblEmail.Text = _People.Email;
            lblAddress.Text = _People.Address;
            lblDataOfBirth.Text = _People.DateOfBirth.ToString();
            lblPhone.Text = _People.Phone;
            lblCountry.Text = clsCountry.Find(_People.NationalityCountryID).CountryName;

            _LoadPersonImage();

        }
        private void _LoadPersonImage()
        {
            if (_People.Gendor == 0)
            {
                pbPersonInformations.Image = Resources.Male_512;
            }
            else
            {
                pbPersonInformations.Image = Resources.Female_512;
            }

            string ImagePath = _People.ImagePath;
            if (ImagePath != "")
            {
                if (File.Exists(ImagePath))
                {
                    pbPersonInformations.ImageLocation = ImagePath;
                }
                else
                {
                    MessageBox.Show("Could not find this image: = " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }

        }
        public void ResetPersonInfo()
        {
            _PersonID = -1;
            lblPesonID.Text = "[????]";
            lblName.Text = "[????]";
            lblNationalNo.Text = "[????]";
            lblGendor.Text = "[????]";
            lblEmail.Text = "[????]";
            lblAddress.Text = "[????]";
            lblDataOfBirth.Text = "[????]";
            lblPhone.Text = "[????]";
            lblCountry.Text = "[????]";

        }
        private void gbPersonInformation_Enter(object sender, EventArgs e)
        {

        }

        private void pbPersonInformations_Click(object sender, EventArgs e)
        {

        }

        private void nlblEidt_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson(_PersonID);
            frm.ShowDialog();

            //refresh

            LoadPersonInfo(_PersonID);

        }

        private void ctrlPersonInformation_Load(object sender, EventArgs e)
        {

        }
    }
}
