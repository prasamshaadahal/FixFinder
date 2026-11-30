using System;
using System.IO;
using System.Windows.Forms;

namespace FixFinder
{
    public partial class ServiceEnquiry : Form
    {
        public ServiceEnquiry()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string number = txtNumber.Text.Trim();
            string description = txtDesc.Text.Trim();

            // Check empty fields
            if (name == "" || number == "" || description == "")
            {
                MessageBox.Show("Please fill in all fields.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate name
            foreach (char c in name)
            {
                if (!char.IsLetter(c) && c != ' ' && c != '-' && c != '\'')
                {
                    MessageBox.Show("Please enter a valid name.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // Validate phone number
            string phoneDigits = number.Replace(" ", "");

            if (phoneDigits.StartsWith("+"))
            {
                phoneDigits = phoneDigits.Substring(1);
            }

            if (phoneDigits.Length < 7 || phoneDigits.Length > 15)
            {
                MessageBox.Show("Please enter a valid phone number.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (char c in phoneDigits)
            {
                if (!char.IsDigit(c))
                {
                    MessageBox.Show("Phone number must contain only digits.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // Save enquiry to CSV
            string filePath = Path.Combine(
                Application.StartupPath, "ServiceEnquiry.csv");

            if (!File.Exists(filePath))
            {
                File.AppendAllText(filePath,
                    "Name,Phone Number,Description" + Environment.NewLine);
            }

            // Replace characters that could affect CSV formatting
            name = name.Replace(",", ";");
            description = description.Replace(",", ";")
                                     .Replace("\r", " ")
                                     .Replace("\n", " ");

            string line = name + "," + number + "," + description;

            File.AppendAllText(filePath, line + Environment.NewLine);

            MessageBox.Show("Your enquiry has been submitted successfully.",
                "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

            ServiceDetails serviceDetails = new ServiceDetails();
            serviceDetails.Show();
            this.Hide();

        }

        // Clear all fields
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtNumber.Clear();
            txtDesc.Clear();
        }
    }
}