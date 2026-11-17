//Home.cs
//Group 2- 404
//Made by : Rashmika 
//Last Changed made on 12/11/2026

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FixFinder
{
    public partial class Home : Form
    {
        private class ProviderInfo
        {
            public string Name { get; set; }
            public string Category { get; set; }
            public string Suburb { get; set; }
            public Control CardPanel { get; set; } // Reference to the container (like FlowLayoutPanel)
        }

        private List<ProviderInfo> staticProviders = new List<ProviderInfo>();

        public Home()
        {
            InitializeComponent();
        }


        private void Home_Load(object sender, EventArgs e)
        {
            lblName.Text = "Auckland Quick Plumbers";
            label12.Text = "Plumbing • Auckland Central";
            label13.Text = "$85/hr";
            label14.Text = "Available Today";
            pictureBox2.Image = Properties.Resources.Plumber;

            staticProviders = new List<ProviderInfo>
            {
                new ProviderInfo { Name = "Auckland Quick Plumbers", Category = "Plumbing", Suburb = "Auckland Central", CardPanel = panel3 },
                new ProviderInfo { Name = "GreenThumb Gardening", Category = "Gardening", Suburb = "Manukau", CardPanel = panel4 },
                new ProviderInfo { Name = "ColorCoat Painting", Category = "Painting", Suburb = "North Shore", CardPanel = panel5 }
            };

            // Populate the Category and Suburb ComboBoxes
            PopulateDropdowns();
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {
            label18.Text = "GreenThumb Gardening";
            label17.Text = "Gardening • Manukau";
            label16.Text = "$60/hr";
            label15.Text = "Available Tomorrow";
            pictureBox3.Image = Properties.Resources.Gardning;
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

            label22.Text = "ColorCoat Painting";
            label21.Text = "Painting • North Shore";
            label20.Text = "$75/hr";
            label19.Text = "Available This Week";
            pictureBox4.Image = Properties.Resources.Painting;
        }
        private void PopulateDropdowns()
        {
            // Populate Service Category
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("All Categories");
            cmbCategory.Items.Add("Plumbing");
            cmbCategory.Items.Add("Gardening");
            cmbCategory.Items.Add("Painting");
            cmbCategory.SelectedIndex = 0;

            // Populate Suburb
            cmbSuburb.Items.Clear();
            cmbSuburb.Items.Add("All Suburbs");
            cmbSuburb.Items.Add("Auckland Central");
            cmbSuburb.Items.Add("Manukau");
            cmbSuburb.Items.Add("North Shore");
            cmbSuburb.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string selectedCategory = cmbCategory.SelectedItem?.ToString() ?? "All Categories";
            string selectedSuburb = cmbSuburb.SelectedItem?.ToString() ?? "All Suburbs";

            // Filter the 3 hardcoded cards based on dropdown selections
            foreach (var provider in staticProviders)
            {
                bool matchCategory = (selectedCategory == "All Categories" || provider.Category == selectedCategory);
                bool matchSuburb = (selectedSuburb == "All Suburbs" || provider.Suburb == selectedSuburb);

                if (matchCategory && matchSuburb)
                {
                    provider.CardPanel.Visible = true;
                }
                else
                {
                    provider.CardPanel.Visible = false;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ServiceDetails serviceDetails = new ServiceDetails();
            serviceDetails.Show();
            this.Hide();
        }
    }
}
