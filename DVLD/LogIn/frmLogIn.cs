using DVLD.Global_Classes;
using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Users
{
    public partial class frmLogIn : Form
    {
        public frmLogIn()
        {
            InitializeComponent();
        }
        int Counter = 0;
        private async void btnLogIn_Click(object sender, EventArgs e)
        {
            //Task task1=
            
            Task<clsUser> User_NotCompleted= Task.Run(() =>clsUser.FindByUsernameAndPassword(tbUserName.Text.Trim(), tbPassword.Text));
            //clsUser User = clsUser.FindByUsernameAndPassword(tbUserName.Text.Trim(), tbPassword.Text);
            lblLoading.Visible = true;
            timer1.Enabled = true;
            clsUser User=await User_NotCompleted;
            if (User != null)
            {
                if (!User.isActive)
                {
                    tbUserName.Focus();
                    MessageBox.Show("This user is not active, contant with your admin!");
                    return;
                }
                if (chkRememberMe.Checked)
                {
                    clsGlobal.RememberUsernameAndPassword(tbUserName.Text.Trim(),tbPassword.Text);
                }
                else
                {
                    clsGlobal.RememberUsernameAndPassword("", "");
                }
                clsGlobal.CurrentUser = User;
                this.Hide();
                frmMain frmmain = new frmMain(this);
                timer1.Enabled = false;
                frmmain.ShowDialog();
                //this.Close();
            }
            else
            {
                tbUserName.Focus();
                MessageBox.Show("Invalid Username/Password", "Wrong Credintials");
            }
            lblLoading.Visible = false;
            timer1.Enabled = false;
        }
        private void frmLogIn_Load(object sender, EventArgs e)
        {
            string UserName = "",Password="";
            if(clsGlobal.GetStoredCredential(ref UserName,ref Password)) {
                tbUserName.Text = UserName;
                tbPassword.Text = Password;
                chkRememberMe.Checked = true;
            }
            else
                chkRememberMe.Checked = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Counter++;
            switch (Counter%4)
            {
                case 0:
                    lblLoading.Text = "Loading";
                    break;
                case 1:
                    lblLoading.Text = "Loading.";
                    break;
                case 2:
                    lblLoading.Text = "Loading..";
                    break;
                case 3:
                    lblLoading.Text = "Loading...";
                    break;
                default:
                    lblLoading.Text = "Loading";
                    break;
            }
        }
    }
}
