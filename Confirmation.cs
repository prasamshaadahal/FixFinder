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
    public partial class Rash_Confirmation : Form  
    {
        private Form homeForm;
        private bool returningHome = false;

        public Rash_Confirmation(Form home)
        {
            InitializeComponent();
            homeForm = home;

            this.Load += Rash_Confirmation_Load;
            this.FormClosed += Rash_Confirmation_FormClosed;
            btnBack.Click += btnBack_Click; // Update button Name if different

        }



        private void btnBack_Click(object sender, EventArgs e)
        {
            returningHome = true;

            if (homeForm != null && !homeForm.IsDisposed)
            {
                homeForm.Show();
            }

            this.Close();

        }

        private void Rash_Confirmation_Load(object sender, EventArgs e)
        {
            label8.Text = JobData.BookingId;
            label9.Text = JobData.ProviderName;
            label10.Text = JobData.AppointmentTime;
            label11.Text = JobData.ServiceAddress;

        }

        private void Rash_Confirmation_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!returningHome)
            {
                Application.Exit();
            }
        }
    }
}
