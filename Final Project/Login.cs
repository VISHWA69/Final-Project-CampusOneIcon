using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Final_Project
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            txt_uname.Focus();
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            string uname = txt_uname.Text;
            string pwd = txt_pwd.Text;
            if (uname == "Admin" && pwd == "Campusone@123")
            {
                MessageBox.Show(
                    "Successfully Logged In!",
                    "Login Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
                Registration objr = new Registration();
                objr.Show();
            }
            else
            {
                MessageBox.Show(
                    "Invalid Login credentials, please check Username and Password and try again",
                    "Invalid Login Details",
                    MessageBoxButtons.OK,MessageBoxIcon.Stop);
            }
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login objl = new Login();
            objl.Show();
            txt_uname.Focus();
        }

        private void btn_exit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure, Do you really want to Exit...?",
                "Exit",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void txt_uname_TextChanged(object sender, EventArgs e)
        {

        }

    }
}
