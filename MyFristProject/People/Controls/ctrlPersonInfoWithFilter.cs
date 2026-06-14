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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MyFristProject.People.Controls
{
    public partial class ctrlPersonInfoWithFilter : UserControl
    {
        // Define a custom event handler delegate with parameters
        public event Action<int> OnPersonSelected;
        // Create a protected method to raise the event with a parameter
        protected virtual void PersonSelected(int PersonID)
        {
            Action<int> handler = OnPersonSelected;
            if (handler != null)
            {
                handler(PersonID); // Raise the event with the parameter
            }
        }
        private bool _ShowAddPerson = true;
        public bool ShowAddPerson
        {
            get
            {
                return _ShowAddPerson;
            }
            set
            {
                _ShowAddPerson = value;
                btnAddPerson.Visible = _ShowAddPerson;
            }
        }
        private bool _FilterEnable = true;
        public bool FilterEnable
        {
            get
            {
                return _FilterEnable;
            }
            set
            {
                _FilterEnable = value;
                groupBox1.Enabled= _FilterEnable;
            }
        }
        public ctrlPersonInfoWithFilter()
        {
            InitializeComponent();
        }
        private int _PersonID=-1;
        public int PersonID
        {
            get
            {
                return ctrlPersonInformation1.PersonID;
            }

        }

        public clsPeople SelectedPersonInfo
        {
            get
            {
                return ctrlPersonInformation1.SelectedPersonInfo;
            }

        }
        private string FilterSelect = "";
        public void LoadPersonInfo(int PersonID)
        {

            cbFindBy.SelectedIndex = 0;
            txtSelectPerson.Text = PersonID.ToString();
           groupBox1.Enabled=false ;

            FindNow();

        }
        private void FindNow()
        {
            switch (cbFindBy.Text)
            {
                case "Person ID":
                    ctrlPersonInformation1.LoadPersonInfo(int.Parse(txtSelectPerson.Text));

                    break;

                case "National No":
                    ctrlPersonInformation1.LoadPersonInfo(txtSelectPerson.Text);
                    break;

                default:
                    break;
            }

            if (OnPersonSelected != null && FilterEnable)
                // Raise the event with a parameter
                OnPersonSelected(ctrlPersonInformation1.PersonID);
        }

        private void ctrlPersonInfoWithFilter_Load(object sender, EventArgs e)
        {
            cbFindBy.SelectedIndex = 0;
            txtSelectPerson.Focus();
        }
        

        private void btnSearchPerson_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            FindNow();

        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frmAdd = new frmAddEditPerson();
            frmAdd.DataBack += Form2_DataBack;
            frmAdd.ShowDialog();

            
        }
        private void Form2_DataBack(object sender, int PersonID)
        {
            // Handle the data received from Form2
            txtSelectPerson.Text = PersonID.ToString();
            ctrlPersonInformation1.LoadPersonInfo(PersonID);
            _PersonID = PersonID;


        }
        private void cbFindBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSelectPerson.Text = "";
        }

        private void ctrlPersonInformation1_Load(object sender, EventArgs e)
        {
            
        }

        private void txtSelectPerson_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtSelectPerson.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtSelectPerson, "This field is required!");
            }
            else
            {
                //e.Cancel = false;
                errorProvider1.SetError(txtSelectPerson, null);
            }
        }
        public void FilterFocus()
        {
            txtSelectPerson.Focus();
        }
        private void txtSelectPerson_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Check if the pressed key is Enter (character code 13)
            if (e.KeyChar == (char)13)
            {

                btnSearchPerson.PerformClick();
            }

            //this will allow only digits if person id is selected
            if (cbFindBy.Text == "Person ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}
