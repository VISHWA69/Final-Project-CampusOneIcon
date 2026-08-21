using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Final_Project
{
    public partial class Registration : Form
    {
        public Registration()
        {
            InitializeComponent();
        }

        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\Admin\Desktop\Student.mdf;Integrated Security=True;Connect Timeout=30");

        private void link_logout_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure, Do you really want to Logout...?",
                "Exit",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Hide();
                Login objl = new Login();
                objl.Show();
            }
        }

        private void link_exit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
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

        private void btn_register_Click(object sender, EventArgs e)
        {
            try
            {
                int regNo = int.Parse(cmb_regno.Text);
                string fname = txt_fname.Text;
                string lname = txt_lname.Text;
                DateTime dob = dtp_dob.Value;
                string gender;
                if (rb_male.Checked)
                {
                    gender = "Male";
                }
                else
                {
                    gender = "Female";
                }

                string address = txt_address.Text;
                string email = txt_email.Text;
                int mPhone = int.Parse(txt_mphone.Text);
                int hPhone = int.Parse(txt_hphone.Text);

                string pName = txt_pname.Text;
                string nic = txt_nic.Text;
                int cNo = int.Parse(txt_cno.Text);

                string query_register = "INSERT INTO Registration(regNo,firstName,lastName,dateOfBirth,gender,address,email,mobilePhone,homePhone,parentName,nic,contactNo) VALUES ("+regNo+",'"+fname+"','"+lname+"', '"+dob.ToString("yyyy-MM-dd")+"' ,'"+gender+"','"+address+"','"+email+"',"+mPhone+","+hPhone+",'"+pName+"','"+nic+"',"+cNo+")";

                SqlCommand cmnd = new SqlCommand(query_register, con);
                con.Open();
                cmnd.ExecuteNonQuery();
                MessageBox.Show("Record Added Successfully", "Register Student", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            catch (Exception ex)
            {
                MessageBox.Show("Error While Registering"+ex,"ERROR!",MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }

            finally
            {
                con.Close();
            }

        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            try
            {
                int regNo = int.Parse(cmb_regno.Text);
                string fname = txt_fname.Text;
                string lname = txt_lname.Text;
                DateTime dob = dtp_dob.Value;
                string gender;
                if (rb_male.Checked)
                {
                    gender = "Male";
                }
                else
                {
                    gender = "Female";
                }

                string address = txt_address.Text;
                string email = txt_email.Text;
                int mPhone = int.Parse(txt_mphone.Text);
                int hPhone = int.Parse(txt_hphone.Text);

                string pName = txt_pname.Text;
                string nic = txt_nic.Text;
                int cNo = int.Parse(txt_cno.Text);

                string query_update = "UPDATE Registration SET firstName='" + fname + "', lastName='" + lname + "', dateOfBirth='" + dob.ToString("yyyy-MM-dd") + "', gender='" + gender + "', address='" + address + "', email='" + email + "', mobilePhone=" + mPhone + ", homePhone=" + hPhone + ", parentName='" + pName + "', nic='" + nic + "', contactNo=" + cNo + " WHERE regNo=" + regNo + "";

                SqlCommand cmnd = new SqlCommand(query_update, con);
                con.Open();
                cmnd.ExecuteNonQuery();
                MessageBox.Show("Record Updated Successfully", "Update Student", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            catch (Exception ex)
            {
                MessageBox.Show("Error While Updating" + ex, "ERROR!", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }

            finally
            {
                con.Close();
            }
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            this.Hide();
            Registration objr = new Registration();
            objr.Show();
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure, Do you really want to Delete this Record...?",
                "Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int regNo = int.Parse(cmb_regno.Text);

                    con.Open();
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "DELETE FROM Registration WHERE regNo=" + regNo + "";
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record Deleted Successfully", "Delete Student", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                catch (Exception ex)
                {
                    MessageBox.Show("Error While Deleting" + ex, "ERROR!", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
                finally
                {
                    con.Close();
                }
            }
        }

        private void cmb_regno_SelectedIndexChanged(object sender, EventArgs e)
        {
            int regNo = int.Parse(cmb_regno.Text);
            string query_select = "SELECT * FROM Registration WHERE regNo=" + regNo + "";

            txt_fname.Clear();
            txt_lname.Clear();
            dtp_dob.Value = DateTime.Now;
            rb_male.Checked = false;
            rb_female.Checked = false;
            txt_address.Clear();
            txt_email.Clear();
            txt_mphone.Clear();
            txt_hphone.Clear();
            txt_pname.Clear();
            txt_nic.Clear();
            txt_cno.Clear();

            con.Open();

            SqlCommand cmnd = new SqlCommand(query_select, con);
            SqlDataReader r = cmnd.ExecuteReader();
            while (r.Read())
            {
                txt_fname.Text = r[1].ToString();
                txt_lname.Text = r[2].ToString();
                dtp_dob.Value = Convert.ToDateTime(r[3]);
                string gender = r[4].ToString();
                if (gender == "Male")
                {
                    rb_male.Checked = true;
                }
                else
                {
                    rb_female.Checked = true;
                }
                txt_address.Text = r[5].ToString();
                txt_email.Text = r[6].ToString();
                txt_mphone.Text = Convert.ToInt32(r[7]).ToString();
                txt_hphone.Text = Convert.ToInt32(r[8]).ToString();
                txt_pname.Text = r[9].ToString();
                txt_nic.Text = r[10].ToString();
                txt_cno.Text = Convert.ToInt32(r[11]).ToString();
            }

            con.Close();  
          
        }
    }
}


