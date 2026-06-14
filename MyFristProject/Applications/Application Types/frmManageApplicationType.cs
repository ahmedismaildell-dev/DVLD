using DVLD_BuisnessLayer;
using MyFristProject.Applications.Application_Types;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyFristProject.Applications
{
    public partial class frmManageApplicationType : Form
    {
        public frmManageApplicationType()
        {
            InitializeComponent();
        }

        private void ManageApli_Click(object sender, EventArgs e)
        {

        }

        DataTable _dtGetAllApplicationType;
       
        private void frmManageApplicationType_Load(object sender, EventArgs e)
        {
            _dtGetAllApplicationType = clsApplicationType.GetAllApplicationType();

            dgvApplicationTypeDetials.DataSource = _dtGetAllApplicationType;

            lblRecord.Text = dgvApplicationTypeDetials.Rows.Count.ToString();

            if(dgvApplicationTypeDetials.Rows.Count>0)
            {
                dgvApplicationTypeDetials.Columns[0].HeaderText = "ID";
                dgvApplicationTypeDetials.Columns[0].Width = 110;

                dgvApplicationTypeDetials.Columns[1].HeaderText = "Title";
                dgvApplicationTypeDetials.Columns[1].Width = 400;

                dgvApplicationTypeDetials.Columns[2].HeaderText = "Fees";
                dgvApplicationTypeDetials.Columns[2].Width = 110;

            }


        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditApplicationType frm = new frmEditApplicationType((int)dgvApplicationTypeDetials.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            frmManageApplicationType_Load(null, null);
        }
    }
}
