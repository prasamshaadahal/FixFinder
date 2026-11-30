// <summary>
// Login.cs
//Group 2- "404"
//Authored by Prasamsha Dahal
// Last change made on 12/11/2026
// </summary>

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
            this.Resize += (s, e) => CenterLogin();
            this.Load += (s, e) => CenterLogin();
        }
        private void CenterLogin()
        {
            pnlLogin.Left = (ClientSize.Width - pnlLogin.Width) / 2;
            pnlLogin.Top = (ClientSize.Height - pnlLogin.Height) / 2;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            Registration registration = new Registration();
            registration.Show();
            this.Hide();
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            bool found = false;

            if (email == "" || password == "")
            {
                MessageBox.Show("Please enter your email and password.");
                return;
            }

            string path = Path.Combine(Application.StartupPath, "users.csv");
            if (File.Exists(path))
            {

                foreach (string line in File.ReadAllLines(path))
                {
                    string[] p = line.Split(',');
                    if (p.Length >= 2 &&
                    p[0].Trim().Equals(email, StringComparison.OrdinalIgnoreCase) &&
                    p[1].Trim() == password)
                    {
                        found = true;
                        break;
                    }
                }

                if (found)
                {
                    Home home = new Home();
                    home.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid login credentials.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
            else
            {
                MessageBox.Show("User data file not found. Please try again later.",
                    "File Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}