using DVLD_BuisnessLayer;
using MyFristProject.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using static DVLD_BuisnessLayer.clsPeople;
using MyFristProject.Classes;

namespace MyFristProject.People
{
    public partial class frmAddEditPerson : Form
    {
        enum enGender { Male = 0, Female = 1 };
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode Mode;

        private int _PersonID;
        clsPeople _People;

        public delegate void DataBackEventHandler(object sender, int PersonID);

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;
      

        public frmAddEditPerson()
        {
            InitializeComponent();
            Mode = enMode.AddNew;
            
        }

        public frmAddEditPerson(int PersonID)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _PersonID = PersonID;
        }

        private void _FillCountriesInComoboBox()
        {
            DataTable dtCountries = clsCountry.GetAllCountry();

            foreach (DataRow row in dtCountries.Rows)
            {

                cbCountry.Items.Add(row["CountryName"]);

            }

        }
        private void _ResetDefualtValues()
        {
            _FillCountriesInComoboBox();

            if (Mode == enMode.AddNew)
            {
                lblMode.Text = "Add New Person";
                _People = new clsPeople();
            }
            else
            {
                lblMode.Text = "Update Person";

            }

            if (rbMale.Checked)
                pbPerson.Image = Resources.Male_512;
            else
                pbPerson.Image = Resources.Female_512;

            dtpDateOfBirth.MaxDate=DateTime.Now.AddYears(-18);

            dtpDateOfBirth.Value = dtpDateOfBirth.MaxDate;

            dtpDateOfBirth.MinDate=DateTime.Now.AddYears(-100);

            llRemoveImage.Visible=(pbPerson.ImageLocation!=null);

            cbCountry.SelectedIndex=cbCountry.FindString("Jorden");

            txtFristName.Text = "";
            txtSecondName.Text = "";
            txtThirdName.Text = "";
            txtLastName.Text = "";
            txtNationalNo.Text = "";
            rbMale.Checked = true;
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";

        }





        private void _LoadData()
        {
            
            _People = clsPeople.Find(_PersonID);

            if (_People == null)
            {
                MessageBox.Show("This form will be closed because No Person with ID = " + _PersonID);
                this.Close();

                return;
            }

            lblPersonID.Text = _PersonID.ToString();
            txtNationalNo.Text = _People.NationalNo;
            txtFristName.Text = _People.FirstName;
            txtSecondName.Text = _People.SecondName;
            txtThirdName.Text = _People.ThirdName;
            txtLastName.Text = _People.LastName;
            txtEmail.Text = _People.Email;
            txtPhone.Text = _People.Phone;
            txtAddress.Text = _People.Address;
            dtpDateOfBirth.Value = _People.DateOfBirth;

            if (_People.Gendor==(int)enGender.Male)
                rbMale.Checked = true;  
            else
                rbFemale.Checked = true;


            if (_People.ImagePath != "")
            {
                pbPerson.ImageLocation = _People.ImagePath;
            }

            llRemoveImage.Visible = (_People.ImagePath != "");

            //this will select the country in the combobox.
            cbCountry.SelectedIndex = cbCountry.FindString(clsCountry.Find(_People.NationalityCountryID).CountryName);
        }
       
        private void frmAddEditPerson_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if(Mode==enMode.Update)
                _LoadData();

        }

        private void llSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Process the selected file
                string selectedFilePath = openFileDialog1.FileName;
                //MessageBox.Show("Selected Image is:" + selectedFilePath);

                pbPerson.Load(selectedFilePath);
                llRemoveImage.Visible = true;
                // ...
            }
          
        }

        private void llRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbPerson.ImageLocation = null;

            if (rbMale.Checked)
                pbPerson.Image = Resources.Male_512;
            else
                pbPerson.Image = Resources.Female_512;

            llRemoveImage.Visible = false;
        }

       
        private void button1_Click(object sender, EventArgs e)
        {

            // Trigger the event to send data back to Form1
            DataBack?.Invoke(this, _People.PersonID);
            this.Close();
        }

        private bool _HandlePersonImage()
        {
            if(_People.ImagePath!=pbPerson.ImageLocation)
            {
                if(_People.ImagePath!="")
                {
                    try
                    {
                        File.Delete(_People.ImagePath);
                    }
                    catch (IOException)
                    {
                        // We could not delete the file.
                        //log it later   
                    }
                }

                if(pbPerson.ImageLocation!=null)
                {
                    string sourcefile=pbPerson.ImageLocation.ToString();
                    if(clsUtil.CopyImageToProjectImagesFolder(sourcefile))
                    {
                        _People.ImagePath=sourcefile;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
            return true;


        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
            if(!_HandlePersonImage())
                return;

            int CountryID = clsCountry.Find(cbCountry.Text).CountryID;

            _People.FirstName = txtFristName.Text;
            _People.SecondName = txtSecondName.Text;
            _People.ThirdName = txtThirdName.Text;
            _People.LastName = txtLastName.Text;
            _People.NationalNo = txtNationalNo.Text;
            _People.Email = txtEmail.Text;
            _People.Phone = txtPhone.Text;
            _People.NationalityCountryID = CountryID;
            _People.Address = txtAddress.Text;

            _People.DateOfBirth = dtpDateOfBirth.Value;
            if (rbMale.Checked)
                _People.Gendor = (int)enGender.Male;
            else
                _People.Gendor = (int)enGender.Female;
            _People.ImagePath = pbPerson.Location.ToString();

          
            if (pbPerson.ImageLocation != null)
                _People.ImagePath = pbPerson.ImageLocation;
            else
                _People.ImagePath = "";

            if (_People.Save())
                MessageBox.Show("Data Saved Successfully.");
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.");

            Mode = enMode.Update;
            lblMode.Text = "Edit Person ID = " + _People.PersonID;
            lblPersonID.Text = _People.PersonID.ToString();

       
        }

        private void gbPersonInformation_Enter(object sender, EventArgs e)
        {

        }

        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            if (rbMale.Checked)
                pbPerson.Image = Resources.Male_512;
            else
                pbPerson.Image = Resources.Female_512;

            llRemoveImage.Visible = false;
        }

        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (rbMale.Checked)
                pbPerson.Image = Resources.Male_512;
            else
                pbPerson.Image = Resources.Female_512;

            llRemoveImage.Visible = false;
        }

        private void ValidateEmptyTextBox(object sender, CancelEventArgs e)
        {
            TextBox Temp=(TextBox)sender;
            if (string.IsNullOrEmpty(Temp.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(Temp, "This field is required!");
            }
            else
            {
                //e.Cancel = false;
                errorProvider1.SetError(Temp, null);
            }
        }

        private void txtNationalNo_TextChanged(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNationalNo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "This field is required!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtNationalNo, null);
            }

            if (txtNationalNo.Text.Trim() != _People.NationalNo&&clsPeople.isPeopleExist(txtNationalNo.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "This National No is Found, Please Enter another Enter its!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtNationalNo, null);
            }


        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if (txtEmail.Text.Trim() == "")
                return;
            if (!clsValidatoin.ValidateEmail(txtEmail.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "Invalid Email Address Format!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtNationalNo, null);
            }

        }

        private void lblMode_Click(object sender, EventArgs e)
        {

        }
    }
}
