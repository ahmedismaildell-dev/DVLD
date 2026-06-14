using DVLD_BuisnessLayer;
using MyFristProject.People;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyFristProject
{
    public partial class frmManagePeople : Form
    {
        public frmManagePeople()
        {
            InitializeComponent();
        }
        private static DataTable _dtAllPeople = clsPeople.GetAllPeople();
        private DataTable _dtPeople= _dtAllPeople.DefaultView.ToTable(false, "PersonID", "NationalNo",
                                                       "FirstName", "SecondName", "ThirdName", "LastName",
                                                       "GendorCaption", "DateOfBirth", "CountryName",
                                                       "Phone", "Email");
        public void _RefreshPersonsList()
        {
            _dtAllPeople = clsPeople.GetAllPeople();
            _dtPeople = _dtAllPeople.DefaultView.ToTable(false, "PersonID", "NationalNo",
                                                       "FirstName", "SecondName", "ThirdName", "LastName",
                                                       "GendorCaption", "DateOfBirth", "CountryName",
                                                       "Phone", "Email");
            dgvPersonDetials.DataSource = _dtPeople;
            lblRecord.Text = dgvPersonDetials.Rows.Count.ToString();
           
        }
        
        
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmManagePeople_Load(object sender, EventArgs e)
        {
            dgvPersonDetials.DataSource = _dtPeople;
            cbFilter.SelectedIndex = 0;
            lblRecord.Text = dgvPersonDetials.Rows.Count.ToString();
            if (dgvPersonDetials.Rows.Count > 0)
            {

                dgvPersonDetials.Columns[0].HeaderText = "Person ID";
                dgvPersonDetials.Columns[0].Width = 110;

                dgvPersonDetials.Columns[1].HeaderText = "National No.";
                dgvPersonDetials.Columns[1].Width = 120;


                dgvPersonDetials.Columns[2].HeaderText = "First Name";
                dgvPersonDetials.Columns[2].Width = 120;

                dgvPersonDetials.Columns[3].HeaderText = "Second Name";
                dgvPersonDetials.Columns[3].Width = 140;


                dgvPersonDetials.Columns[4].HeaderText = "Third Name";
                dgvPersonDetials.Columns[4].Width = 120;

                dgvPersonDetials.Columns[5].HeaderText = "Last Name";
                dgvPersonDetials.Columns[5].Width = 120;

                dgvPersonDetials.Columns[6].HeaderText = "Gendor";
                dgvPersonDetials.Columns[6].Width = 120;

                dgvPersonDetials.Columns[7].HeaderText = "Date Of Birth";
                dgvPersonDetials.Columns[7].Width = 140;

                dgvPersonDetials.Columns[8].HeaderText = "Nationality";
                dgvPersonDetials.Columns[8].Width = 120;


                dgvPersonDetials.Columns[9].HeaderText = "Phone";
                dgvPersonDetials.Columns[9].Width = 120;


                dgvPersonDetials.Columns[10].HeaderText = "Email";
                dgvPersonDetials.Columns[10].Width = 170;
            }
        }

        private void dgvPersonDetials_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           

        }
        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Visible = (cbFilter.Text != "None");
            if(txtFilter.Visible)
            {
                txtFilter.Text = "";
                txtFilter.Focus();
            }
        }
        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            //Map Selected Filter to real Column name 
            switch (cbFilter.Text)
            {
                case "Person ID":
                    FilterColumn = "PersonID";
                    break;

                case "National No.":
                    FilterColumn = "NationalNo";
                    break;

                case "First Name":
                    FilterColumn = "FirstName";
                    break;

                case "Second Name":
                    FilterColumn = "SecondName";
                    break;

                case "Third Name":
                    FilterColumn = "ThirdName";
                    break;

                case "Last Name":
                    FilterColumn = "LastName";
                    break;

                case "Nationality":
                    FilterColumn = "CountryName";
                    break;

                case "Gendor":
                    FilterColumn = "GendorCaption";
                    break;

                case "Phone":
                    FilterColumn = "Phone";
                    break;

                case "Email":
                    FilterColumn = "Email";
                    break;

                default:
                    FilterColumn = "None";
                    break;

            }
            if(txtFilter.Text==""|| FilterColumn== "None")
            {
                _dtPeople.DefaultView.RowFilter = "";
                dgvPersonDetials.DataSource = _dtPeople;
                lblRecord.Text = dgvPersonDetials.Rows.Count.ToString();
                return;
            }
            if(FilterColumn== "PersonID")
            {
                _dtPeople.DefaultView.RowFilter = string.Format("{0}={1}", FilterColumn,txtFilter.Text.Trim());
                dgvPersonDetials.DataSource = _dtPeople;
            }
            else
            {
                _dtPeople.DefaultView.RowFilter = string.Format("{0} LIKE '{1}%'", FilterColumn, txtFilter.Text.Trim());
                dgvPersonDetials.DataSource = _dtPeople;
            }
            lblRecord.Text = dgvPersonDetials.Rows.Count.ToString();

        }
        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
           frmPersonDetails frm = new frmPersonDetails((int)dgvPersonDetials.CurrentRow.Cells[0].Value);
          frm.ShowDialog();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm= new frmAddEditPerson();
            frm.ShowDialog();
            _RefreshPersonsList();
        }

        private void btnAddPeople_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson();
            frm.ShowDialog();
            _RefreshPersonsList();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson((int)dgvPersonDetials.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshPersonsList();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(clsPeople.DeletePeople((int)dgvPersonDetials.CurrentRow.Cells[0].Value))
                MessageBox.Show("Delete Person SuccessFully " ,"Delete Person",MessageBoxButtons.OK,MessageBoxIcon.Information);
            else
                MessageBox.Show("Not Delete Person  ", "Delete Person", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _RefreshPersonsList();

        }

        

        
    }
}
