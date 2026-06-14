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
using static System.Net.Mime.MediaTypeNames;

namespace MyFristProject.Licenses.Control
{
    public partial class ctrlLicenseApplication : UserControl
    {
        public ctrlLicenseApplication()
        {
            InitializeComponent();
        }
        public event Action<int> OnFindLicenseComplete;
        // Create a protected method to raise the event with a parameter
        protected virtual void FindLicenseComplete(int LicenseID)
        {
            Action<int> handler = OnFindLicenseComplete;
            if (handler != null)
            {
                handler(LicenseID); // Raise the event with the parameter
            }
        }
        public clsLicense SelectedLicenseInfo { get { return ctrlDriverInfo1.SelectedLicenseInfo; } }

        private int _LicenseID;

        public int LicenseID
        {
            get
            {
                return _LicenseID;
            }
        }
        

        private bool _FilterEnabled = true;

        public bool FilterEnabled
        {
            get
            {
                return _FilterEnabled;
            }
            set
            {
                _FilterEnabled = value;
                gbFilter.Enabled = _FilterEnabled;

            }
        }
        public void txtLicenseIDFocus()
        {
            txtLicenseID.Focus();   
        }
        public void LoadLicenseInfo(int LicenseID)
        {
          
            txtLicenseID.Text=LicenseID.ToString();
            ctrlDriverInfo1.LoadInfo(LicenseID);
            _LicenseID = ctrlDriverInfo1.LicenseID; 
      
            if(OnFindLicenseComplete!=null&& FilterEnabled)
            {
                OnFindLicenseComplete(LicenseID);
            }

            
        }
        private void ctrlLicenseApplication_Load(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtLicenseID.Focus();
                return;

            }
            _LicenseID = int.Parse(txtLicenseID.Text);
            LoadLicenseInfo(_LicenseID);
        }

        private void txtLicenseID_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);


            // Check if the pressed key is Enter (character code 13)
            if (e.KeyChar == (char)13)
            {

               btnFind.PerformClick();
            }
        }

        private void txtLicenseID_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtLicenseID.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtLicenseID, "This field is required!");
            }
            else
            {
                //e.Cancel = false;
                errorProvider1.SetError(txtLicenseID, null);
            }
        }
    }
}
