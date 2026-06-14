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

namespace MyFristProject.Applications.Test_Type
{
    public partial class frmManageTestType : Form
    {
        public frmManageTestType()
        {
            InitializeComponent();
        }

        private void dgvApplicationTypeDetials_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ManageApli_Click(object sender, EventArgs e)
        {

        }
        DataTable _dtGetAllTestType;
        private void frmManageTestType_Load(object sender, EventArgs e)
        {
            _dtGetAllTestType = clsTestType.GetAllTestType();

            dgvTestTypeDetials.DataSource = _dtGetAllTestType;

            lblRecord.Text = dgvTestTypeDetials.Rows.Count.ToString();
            if(dgvTestTypeDetials.Rows.Count>0)
            {
                dgvTestTypeDetials.Columns[0].HeaderText = "ID";
                dgvTestTypeDetials.Columns[0].Width = 110;

                dgvTestTypeDetials.Columns[1].HeaderText = "Title";
                dgvTestTypeDetials.Columns[1].Width = 200;

                dgvTestTypeDetials.Columns[2].HeaderText = "Description";
                dgvTestTypeDetials.Columns[2].Width = 300;

                dgvTestTypeDetials.Columns[3].HeaderText = "Fees";
                dgvTestTypeDetials.Columns[3].Width = 110;
            }
          
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditTestType frm = new frmEditTestType((clsTestType.enTestType)dgvTestTypeDetials.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            frmManageTestType_Load(null, null);

        }
    }
}
