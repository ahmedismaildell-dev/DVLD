using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyFristProject.People
{
    public partial class ctrlPersonFilter : UserControl
    {
        public ctrlPersonFilter()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void ctrlPersonInformation1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string FilterSelect = "";

            switch (cbFind.Text)
            {
                case "National No":
                    FilterSelect = "NationalNo";
                    break;
                case "Person ID":
                    FilterSelect = "PersonID";
                    break;
            }

            if (FilterSelect.GetType() != txtFound.Text.GetType())
            {
                MessageBox.Show($"Please Enter {FilterSelect} Correct ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (FilterSelect == "PersonID")
            {
                ctrlPersonInformation1.LoadPersonInfo(Convert.ToInt32(FilterSelect));

            }
            else
            {
                ctrlPersonInformation1.LoadPersonInfo(FilterSelect);

            }

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void PersonFilter_Load(object sender, EventArgs e)
        {

        }
    }
}
