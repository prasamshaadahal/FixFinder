using System;
using System.Windows.Forms;

namespace FixFinder
{
    public partial class JobDetails : Form
    {
        private Form previousForm;       // remembers the page we came from
        private bool goingBack = false;  // true when Back is pressed
        private bool navigatingForward = false; // true when Continue is pressed

        // The form that opens this page is passed in here
        public JobDetails(Form previous)
        {
            InitializeComponent();
            previousForm = previous;

            // Connect the events (so you do not need to double-click the buttons)
            this.Load += JobDetails_Load;
            this.FormClosed += JobDetails_FormClosed;
            btn_Back.Click += btnBack_Click;
            btn_ContinueToBooking.Click += btnContinue_Click;
        }

       /* public JobDetails()
        {
        }*/

        // When the page opens, fill the controls with any saved data
        private void JobDetails_Load(object sender, EventArgs e)
        {
            txtAddress.Text = JobData.ServiceAddress;
            SetSelected(JobData.AppointmentTime, rbTime1, rbTime2, rbTime3);
        }

        // BACK button: save what was typed, then go to ServiceDetails
        private void btnBack_Click(object sender, EventArgs e)
        {
            SaveData();
            goingBack = true;
            previousForm.Show();   // show ServiceDetails again
            this.Close();          // close this page
        }

        // CONTINUE button: check the two fields, save, then go to the next page
        private void btnContinue_Click(object sender, EventArgs e)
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

            // For now, show a summary so you can test it.
            MessageBox.Show("Address: " + JobData.ServiceAddress +
                            "\nTime: " + JobData.AppointmentTime,
                            "Saved");


            if (string.IsNullOrEmpty(JobData.BookingId))
            {
                Random rnd = new Random();
                JobData.BookingId = "FF-" + rnd.Next(100000, 999999);
            }

            navigatingForward = true;
            Rash_Confirmation confirmationForm = new Rash_Confirmation(previousForm);
            confirmationForm.Show();
            this.Close();

            // Later, open your booking page like this:
            // BookingForm booking = new BookingForm();
            // booking.Show();
            // this.Hide();
        }

        // Copies the address and time into the JobData class
        private void SaveData()
        {
            JobData.ServiceAddress = txtAddress.Text.Trim();
            JobData.AppointmentTime = GetSelected(rbTime1, rbTime2, rbTime3);
        }

        // Returns the text of the radio button that is ticked ("" if none)
        private string GetSelected(params RadioButton[] buttons)
        {
            foreach (RadioButton rb in buttons)
            {
                if (rb.Checked) return rb.Text;
            }
            return "";
        }

        // Ticks the radio button whose text matches the saved value
        private void SetSelected(string value, params RadioButton[] buttons)
        {
            foreach (RadioButton rb in buttons)
            {
                rb.Checked = (rb.Text == value);
            }
        }

        // If the user closes the window with the X, close the whole app.
        // (When Back is pressed we do not want that.)
        private void JobDetails_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!goingBack && !navigatingForward)
            {
                Application.Exit();
            }
        }

       
    }
}