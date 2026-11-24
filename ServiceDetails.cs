//ServiceDetails.cs
//Group 2- 404
//Made by : Jeet
// Last Changed made on 12/11/2026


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
    public partial class ServiceDetails : Form
    {
        public ServiceDetails()
        {
            InitializeComponent();

            // Connect all radio buttons to the same event handler
            radioButton1.CheckedChanged += TimeRadioButton_CheckedChanged;
            radioButton2.CheckedChanged += TimeRadioButton_CheckedChanged;
            radioButton3.CheckedChanged += TimeRadioButton_CheckedChanged;
        }

        // Runs whenever any radio button is selected
        private void TimeRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton selected = sender as RadioButton;

            // Only act on the button that just became checked
            if (selected != null && selected.Checked)
            {
                listBox1.Items.Clear();               // remove the previous choice
                listBox1.Items.Add(selected.Text);    // show the new choice
            }
        }

        // "Proceed to Booking" button
        private void button1_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Count == 0)
            {
                MessageBox.Show("Please choose an available time first.",
                                "No time selected",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // Save the chosen time so JobDetails can tick it automatically
            JobData.AppointmentTime = listBox1.Items[0].ToString();

            JobDetails job = new JobDetails(this);  // "this" = ServiceDetails
            job.Show();
            this.Hide();   // hide this page (do not close it, so Back can bring it back)
        }

        private void ServiceDetails_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            JobDetails job = new JobDetails(this);
            job.Show();
            this.Hide();
        }
    }
}
