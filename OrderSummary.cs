using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FixFinder
{
    public partial class OrderSummary : Form
    {
        public OrderSummary()
        {
            InitializeComponent();
            this.Load += OrderSummary_Load;
        }

        // Display information and calculate payment
        private void OrderSummary_Load(object sender, EventArgs e)
        {
            // Display address and time from previous page
            lblSuburb.Text = JobData.ServiceAddress;
            lblTime.Text = JobData.AppointmentTime;

            // Display service cost
            lblServiceCost.Text = "$" + PaymentData.ServiceCost;

            // Calculate GST
            PaymentData.GST = PaymentData.ServiceCost * 0.15m;

            // Calculate total
            PaymentData.Total =
                PaymentData.ServiceCost + PaymentData.GST;

            // Display GST and total
            lblGst.Text = "$" + PaymentData.GST.ToString("0.00");

            lblTotal.Text = "$" + PaymentData.Total.ToString("0.00");
        }

        // Confirm payment button
        private void btnConfirmPay_Click(object sender, EventArgs e)
        {
            string cardNumber = txtCardNumber.Text.Replace(" ", "");
            string cvc = txtCVC.Text;

            if (txtCardHolderName.Text == "")
            {
                MessageBox.Show("Enter cardholder name.");
            }
            else if (cardNumber.Length != 16 ||
                     !cardNumber.All(char.IsDigit))
            {
                MessageBox.Show("Enter 16 digit card number.");
            }
            else if (txtExpiry.Text.Length != 5 ||
                     txtExpiry.Text[2] != '/')
            {
                MessageBox.Show("Enter expiry as MM/YY.");
            }
            else if (cvc.Length != 3 ||
                     !cvc.All(char.IsDigit))
            {
                MessageBox.Show("Enter 3 digit CVC.");
            }
            else
            {
                MessageBox.Show("Mock payment completed!");
            }
            Rash_Confirmation confirmation = new Rash_Confirmation();
            confirmation.Show();
            this.Hide();
        }
    }
}