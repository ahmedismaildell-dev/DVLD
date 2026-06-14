using DVLD_BuisnessLayer;
using MyFristProject.User.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace MyFristProject.User
{
    public partial class frmMangeUser : Form
    {
        public frmMangeUser()
        {
            InitializeComponent();
        }

        private DataTable _dtAllUser;
      
        private void frmMangeUser_Load(object sender, EventArgs e)
        {
            _dtAllUser = clsUser.GetAllUser();
            dgvUsers.DataSource = _dtAllUser;
            cbFilterBy.SelectedIndex = 0;
            lblRecord.Text = dgvUsers.Rows.Count.ToString();
            if (dgvUsers.Rows.Count>0)
            {
                dgvUsers.Columns[0].HeaderText = "User ID";
                dgvUsers.Columns[0].Width = 110;

                dgvUsers.Columns[1].HeaderText = "Person ID";
                dgvUsers.Columns[1].Width = 120;

                dgvUsers.Columns[2].HeaderText = "Full Name";
                dgvUsers.Columns[2].Width = 350;

                dgvUsers.Columns[3].HeaderText = "UserName";
                dgvUsers.Columns[3].Width = 120;

                dgvUsers.Columns[4].HeaderText = "Is Active";
                dgvUsers.Columns[4].Width = 120;
            }
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if( cbFilterBy.Text== "IsActive")
            {
                txtFilter.Visible = false;
                cbIsActive.Visible = true;
                cbIsActive.Focus();
                cbIsActive.SelectedIndex = 0;
                return;
            }
            else
            {
                txtFilter.Visible = (cbFilterBy.Text != "None");
                cbIsActive.Visible = false;

                if (cbFilterBy.Text == "None")
                {
                    txtFilter.Visible=false;
                }

                txtFilter.Text = "";
                txtFilter.Focus();


            }
           
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
    
            string FilterColumn = "";
            //Map Selected Filter to real Column name 
            switch (cbFilterBy.Text)
            {
                case "UserID":
                    FilterColumn = "UserID";
                    break;
                case "UserName":
                    FilterColumn = "UserName";
                    break;

                case "Password":
                    FilterColumn = "Password";
                    break;

                case "PersonID":
                    FilterColumn = "PersonID";
                    break;
             
                default:
                    FilterColumn = "None";
                    break;

            }

            //Reset the filters in case nothing selected or filter value conains nothing.
            if(txtFilter.Text.Trim() ==""||cbFilterBy.Text.Trim()=="None")
            {
                _dtAllUser.DefaultView.RowFilter = "";
                lblRecord.Text=dgvUsers.Rows.Count.ToString();
                return;
            }

            if(cbFilterBy.Text.Trim()!= "UserName" && cbFilterBy.Text.Trim() != "Password")
            {
                _dtAllUser.DefaultView.RowFilter = string.Format("[{0}]={1}", FilterColumn,txtFilter.Text.Trim());
                
            }
            else
            {
                _dtAllUser.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilter.Text.Trim());

            }

            lblRecord.Text = dgvUsers.Rows.Count.ToString();
        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            //Map Selected Filter to real Column name 

            switch (cbIsActive.Text.Trim())
            {
                case "All":
                    break;
                case "True":
                    FilterColumn = "1";
                    break;
                case "False":
                    FilterColumn = "0";
                    break;
            }

            if (cbIsActive.Text.Trim() == "All")
            {
                _dtAllUser.DefaultView.RowFilter = "";

            }
            else
            {
                _dtAllUser.DefaultView.RowFilter = string.Format("[{0}]={1}", cbFilterBy.Text, FilterColumn);
               
            }

            lblRecord.Text = dgvUsers.Rows.Count.ToString();
           

        }
        private void btnAddPeople_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frmAddUpdateUser = new frmAddUpdateUser();
            frmAddUpdateUser.ShowDialog();
            frmMangeUser_Load(null, null);
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmUserInfo frm = new frmUserInfo((int)dgvUsers.CurrentRow.Cells[0].Value, (int)dgvUsers.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
            frmMangeUser_Load(null, null);

        }
        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frmAddUpdateUser = new frmAddUpdateUser();
            frmAddUpdateUser.ShowDialog();
            frmMangeUser_Load(null, null);

        }
        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frmAddUpdateUser = new frmAddUpdateUser((int)dgvUsers.CurrentRow.Cells[0].Value);
            frmAddUpdateUser.ShowDialog();
            frmMangeUser_Load(null, null);

        }
        private void ChangePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frmChangePassword = new frmChangePassword((int)dgvUsers.CurrentRow.Cells[0].Value);
            frmChangePassword.ShowDialog();
        }
        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int UserID = (int)dgvUsers.CurrentRow.Cells[0].Value;
            if (clsUser.DeleteUser(UserID))
            {
                MessageBox.Show("User has been deleted successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                frmMangeUser_Load(null, null);
            }

            else
                MessageBox.Show("User is not delted due to data connected to it.", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }
        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "Person ID" || cbFilterBy.Text == "User ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }


       
    }
}
