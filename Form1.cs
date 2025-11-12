using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace week3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            string user = txtusername.Text;
            string pass = txtpassword.Text;

            if (user=="admin" && pass=="1234")
            {
                MessageBox.Show("user " + user + " welcome to your account", "login successful");
                errorProvider1.Clear();
            }
            else
            {
                if (user != "admin")
                    errorProvider1.SetError(txtusername,"invalid username");
                if (pass != "1234")
                    errorProvider1.SetError(txtpassword, "invalid password");
            }
        }
    }
}
