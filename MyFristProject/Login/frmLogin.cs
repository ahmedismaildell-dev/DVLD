using DVLD_BuisnessLayer;
using MyFristProject.Global_Classess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyFristProject.Login
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        void LoginToSystem()
        {
            clsUser user=clsUser.FindByUsernameAndPassword(txtUserName.Text.Trim(),txtPassword.Text.Trim());

            if(user!=null)
            {
                if (chkRememberMe.Checked)
                {
                    //store username and password
                    clsGlobal.RememberUsernameAndPassword(txtUserName.Text.Trim(), txtPassword.Text.Trim());

                }
                else
                {
                    //store empty username and password
                    clsGlobal.RememberUsernameAndPassword("", "");

                }

                //incase the user is not active
                if (!user.isActive)
                {

                    txtUserName.Focus();
                    MessageBox.Show("Your accound is not Active, Contact Admin.", "In Active Account", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                MessageBox.Show("User Not Found ,Please Enter another User", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsGlobal.CurrentUser=user;
            this.Hide();
            frmMain frm = new frmMain(this);
            frm.Show();



        }
        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
        //    if (string.IsNullOrWhiteSpace(txtPassword.Text))
        //    {
        //        e.Cancel = true;
        //        txtUserName.Focus();
        //        errorProvider1.SetError(txtPassword, "Password should have a value!");
        //    }
        //    else
        //    {
        //        e.Cancel = false;
        //        errorProvider1.SetError(txtPassword, "");
        //    }
        //}

        //private void txtPassword_Validating(object sender, CancelEventArgs e)
        //{
            //if (string.IsNullOrWhiteSpace(txtUserName.Text))
            //{
            //    e.Cancel = true;
            //    txtUserName.Focus();
            //    errorProvider1.SetError(txtUserName, "UserName should have a value!");
            //}
            //else
            //{
            //    e.Cancel = false;
            //    errorProvider1.SetError(txtUserName, "");
            //}
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            LoginToSystem();
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            string UserName = "", Password = "";

            if (clsGlobal.GetStoredCredential(ref UserName, ref Password))
            {
                txtUserName.Text = UserName;
                txtPassword.Text = Password;
                chkRememberMe.Checked = true;
            }
            else
                chkRememberMe.Checked = false;

        }
    }
}
