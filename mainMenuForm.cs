using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MuncipalServicesApp_ST10088764_PROG7312
{
    public partial class mainMenuForm : Form
    {
        public mainMenuForm()
        {
            InitializeComponent();

            this.FormClosing += mainMenuForm_FormClosing;
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            reportIssueForm ri = new reportIssueForm();

            this.Hide();
            ri.Show();
        }

        private void btnEvents_Click(object sender, EventArgs e)
        {
            eventsAndAnnouncementsForm ea = new eventsAndAnnouncementsForm();

            this.Hide();
            ea.Show();
        }

        private void btnStatus_Click(object sender, EventArgs e)
        {
            ServiceRequestStatusForm srs = new ServiceRequestStatusForm();

            this.Hide();
            srs.Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            //Allows the user the option to not exit if they pressed the button by mistake
            if (MessageBox.Show("Are you sure you want to exit the app?", "Munciple Services App", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Environment.Exit(0);
            }
            else
            {
                this.Show();
            }
        }

        //Ensures the application actually closes when the big red X is pressed.
        private void mainMenuForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
