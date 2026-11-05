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


//#014762
//#4ba6a9
//#e97820
namespace FixFinder
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            Registration registration = new Registration();
            registration.Show();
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
                    MessageBox.Show("Welcome back!");

                    Home home = new Home();
                    home.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Wrong email or password.");
                }
            }

        }
    }
}