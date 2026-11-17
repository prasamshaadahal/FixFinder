using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace FixFinder
{
    public partial class Registration : Form
    {
        public Registration()
        {
            InitializeComponent();

        }

        private void Registration_Load(object sender, EventArgs e)
        {
            string[] suburbs = new string[]
           {
                "Albany", "Avondale", "Beachlands", "Birkenhead", "Blockhouse Bay",//Hard Coded the Suburbs section intially.
                "Botany Downs", "Browns Bay", "Chatswood", "Clendon", "Conifer Grove",
                "Devonport", "Dannemora", "East Tamaki", "Ellerslie", "Epsom",
                "Flat Bush", "Glen Eden", "Glen Innes", "Glenfield", "Greenlane",
                "Grey Lynn", "Henderson", "Hillsborough", "Howick", "Kingsland",
                "Kumeu", "Mangere", "Manukau", "Massey", "Mission Bay",
                "Mt Albert", "Mt Eden", "Mt Roskill", "Mt Wellington", "New Lynn",
                "Newmarket", "Newton", "Northcote", "Onehunga", "Orakei",
                "Orewa", "Otahuhu", "Pakuranga", "Panmure", "Papakura",
                "Papatoetoe", "Parnell", "Penrose", "Ponsonby", "Pukekohe",
                "Remuera", "Royal Oak", "Sandringham", "St Heliers", "St Johns",
                "Stanmore Bay", "Te Atatu Peninsula", "Takanini", "Takapuna", "Titirangi", "Torbay",
                "Waiheke Island", "Waitakere", "Westmere", "Westgate", "Wiri",
                "Auckland CBD"
           };
            cmboSuburb.Items.AddRange(suburbs);

            string[] trades = new string[]
            {
                "Plumbing", "Electrical", "Gardening", "Painting", "Handyman", //Hard Coded the trades section intially.
                "Carpentry", "Cleaning", "Roofing", "Tiling", "Locksmith",
                "Heating & Air Conditioning", "Pest Control"
            };
            Trade.Items.AddRange(trades);

            Customer.Checked = false;
            ServiceProvider.Checked = false;
            UpdateTradeBox();
        }

        private void Customer_CheckedChanged(object sender, EventArgs e)
        {
            if (Customer.Checked)
            {
                ServiceProvider.Checked = false;   // un-tick the other one
            }
            UpdateTradeBox();
        }

        private void ServiceProvider_CheckedChanged(object sender, EventArgs e)
        {
            if (ServiceProvider.Checked)
            {
                Customer.Checked = false;   // un-tick the other one
            }
            UpdateTradeBox();
        }

        private void UpdateTradeBox()
        {
            if (ServiceProvider.Checked)
            {
                Trade.Enabled = true;        // can be used
            }
            else
            {
                Trade.Enabled = false;       // greyed out, cannot be clicked
                Trade.SelectedIndex = -1;    // clear anything chosen before
            }
        }

        private void btnCreateAcc_Click(object sender, EventArgs e)
        { 
             if (!Customer.Checked && !ServiceProvider.Checked)
            {
                ShowError("Please choose if you are a Customer or a Service Provider.", Customer);
                return;
            }

            // ----- Full name -----
            string fullName = txtName.Text.Trim();
            if (fullName.Length< 2)
            {
                ShowError("Please enter your full name.", txtName);
                return;
            }

            // name must not contain numbers

            foreach (char c in fullName)
            {
                if (char.IsDigit(c))
                {
                    ShowError("Your name cannot contain numbers.", txtName);
                    return;
                }
            }

            // ----- Email -----
            string email = txtEmail.Text.Trim();
            if (!IsValidEmail(email))
            {
                ShowError("Please enter a valid email address (example: name@gmail.com).", txtEmail);
                return;
            }

            // ----- Phone -----
            string phone = txtPhone.Text.Trim();
            if (!IsValidPhone(phone))
            {
                ShowError("Please enter a valid phone number (8 to 12 digits, numbers only).", txtPhone);
                return;
            }

            // ----- Suburb -----
            if (cmboSuburb.SelectedIndex == -1)
            {
                ShowError("Please choose your suburb.", cmboSuburb);
                return;
            }

            // ----- Password -----
            string password = txtPassword.Text;
            if (password.Length < 8)
            {
                ShowError("Password must be at least 8 characters long.", txtPassword);
                return;
            }

            // ----- Confirm password -----
            if (txtConfirmPass.Text != password)
            {
                ShowError("The passwords do not match.", txtConfirmPass);
                return;
            }

            // ----- Main trade (only if Service Provider) -----
            string role = "Customer";
            string trade = "";
            if (ServiceProvider.Checked)
            {
                role = "Service Provider";
                if (Trade.SelectedIndex == -1)
                {
                    ShowError("Please choose your main trade.", Trade);
                    return;
                }
                trade = Trade.SelectedItem.ToString();
            }

            // ----- Everything is OK: save the account -----
            SaveAccount(role, fullName, email, phone, cmboSuburb.SelectedItem.ToString(), trade, password);

            MessageBox.Show("Account created successfully!\nWelcome to FixFinder, " + fullName + ".",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearForm();
        }

        private void ShowError(string message, Control boxToFocus)
        {
            MessageBox.Show(message, "Please check", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            boxToFocus.Focus();
        }


        // Checks that the email looks correct
        private bool IsValidEmail(string email)
        {
            if (email == "") return false;
            try
            {
                MailAddress address = new MailAddress(email);
                // must match exactly and have a dot after the @ (like gmail.com)
                return address.Address == email && email.Substring(email.IndexOf('@')).Contains(".");
            }
            catch
            {
                return false;
            }
        }

        // Checks the phone number (spaces, + and - are allowed, rest must be digits)
        private bool IsValidPhone(string phone)
        {
            string digits = "";
            foreach (char c in phone)
            {
                if (char.IsDigit(c))
                {
                    digits += c;
                }
                else if (c != ' ' && c != '+' && c != '-')
                {
                    return false;   // letters or other symbols are not allowed
                }
            }
            return digits.Length >= 8 && digits.Length <= 12;
        }

        private void SaveAccount(string role, string name, string email, string phone, string suburb, string trade, string password)
        {
            string filePath = Path.Combine(Application.StartupPath, "users.csv");

            // If the file does not exist yet, write the column names first
            if (!File.Exists(filePath))
            {
                File.AppendAllText(filePath, "Email,Password" + Environment.NewLine);
            }

            // Commas would break the columns, so replace them
            email = email.Replace(",", " ");
            password = password.Replace(",", ";");

            // Save ONLY the email and password
            string line = email + "," + password;
            File.AppendAllText(filePath, line + Environment.NewLine);
        }

        private void ClearForm()
        {
            Customer.Checked = false;
            ServiceProvider.Checked = false;
            txtName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtPassword.Clear();
            txtConfirmPass.Clear();
            cmboSuburb.SelectedIndex = -1;
            Trade.SelectedIndex = -1;
            UpdateTradeBox();
        }


        // Login button at the top (the Login page is not built yet)
        private void btnLogin_Click(object sender, EventArgs e)
        {
            MessageBox.Show("The Login page will be connected here.", "FixFinder");
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
