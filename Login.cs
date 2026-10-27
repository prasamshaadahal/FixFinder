using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Security.Cryptography;

namespace FixFinder
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text;
            string password = txtPassword.Text;
            bool found = false;

                foreach (string line in File.ReadAllLines(@"C:\Users\Prasamsha\Desktop\users.csv"))
                {
                    string[] p = line.Split(',');
                    if (p[0] == email && p[1] == password)
                    {
                        found = true;
                        break;
                    }
                }

            if (found)
            {
                MessageBox.Show("Welcome back!");
            }
            else
            {
                MessageBox.Show("Wrong email or password.");
            }
        }
    }
}
