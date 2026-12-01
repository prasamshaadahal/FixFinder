using System;
using System.Windows.Forms;

namespace FixFinder
{
    public partial class JobDetails : Form
    {
        private Form previousForm;
        private bool goingBack = false;
        private bool navigatingForward = false;

        public JobDetails()
        {
            InitializeComponent();

        }

        private void JobDetails_Load(object sender, EventArgs e)
        {
            txtAddress.Text = JobData.ServiceAddress;
            SetSelected(JobData.AppointmentTime, rbTime1, rbTime2, rbTime3);
        }


        private void btnContinueToBooking_Click(object sender, EventArgs e)
        {
            if (txtAddress.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the service address.",
                                "Missing information",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (GetSelected(rbTime1, rbTime2, rbTime3) == "")
            {
                MessageBox.Show("Please choose an available time.",
                                "Missing information",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveData();

            if (string.IsNullOrEmpty(JobData.BookingId))
            {
                Random rnd = new Random();
                JobData.BookingId = "FF-" + rnd.Next(100000, 999999);
            }

            OrderSummary orderSummary = new OrderSummary();
            orderSummary.Show();
            this.Hide();
        }

        private void SaveData()
        {
            JobData.ServiceAddress = txtAddress.Text.Trim();
            JobData.AppointmentTime = GetSelected(rbTime1, rbTime2, rbTime3);
        }

        private string GetSelected(params RadioButton[] buttons)
        {
            foreach (RadioButton rb in buttons)
            {
                if (rb.Checked) return rb.Text;
            }
            return "";
        }

        private void SetSelected(string value, params RadioButton[] buttons)
        {
            foreach (RadioButton rb in buttons)
            {
                rb.Checked = (rb.Text == value);
            }
        }

        private void JobDetails_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!goingBack && !navigatingForward)
            {
                Application.Exit();
            }
        }

        // Empty stub: the Designer still references this, so deleting it causes a compile error
        private void btnBack_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }
    }
}