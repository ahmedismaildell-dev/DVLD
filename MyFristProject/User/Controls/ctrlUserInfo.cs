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

namespace MyFristProject.User.Controls
{
    public partial class ctrlUserInfo : UserControl
    {
        public ctrlUserInfo()
        {
            InitializeComponent();
        }

        clsUser _User;
        private int _UserID;
        public clsUser GetUserClass()
        {
            _User = clsUser.FindByUserID(_UserID);
            

            return _User;
        }

        public void LoadUserInfo(int UserID)
        {
            _User = clsUser.FindByUserID(UserID);
            if (_User == null)
            {
                MessageBox.Show("User is Not Contain Contact","Message",MessageBoxButtons.OK, MessageBoxIcon.Information);
                _ResetPersonInfo();
                return;
            }
            _FillUserInfo();

        }

        private void _FillUserInfo()
        {
            ctrlPersonInformation1.LoadPersonInfo(_User.PersonID);
            lbUserID.Text = _User.UserID.ToString();
            lbUserName.Text = _User.UserName;
            lbIsActive.Text = (_User.isActive) ? "Yes" : "No";

        }
        private void _ResetPersonInfo()
        {
            ctrlPersonInformation1.ResetPersonInfo();
            lbUserID.Text = "[???]";
            lbUserName.Text = "[???]";
            lbIsActive.Text = "[???]";
        }

        private void ctrlUserInfo_Load(object sender, EventArgs e)
        {
           
        }

        private void ctrlPersonInformation1_Load(object sender, EventArgs e)
        {

        }
    }
}
