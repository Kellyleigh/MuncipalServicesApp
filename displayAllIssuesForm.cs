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
    public partial class displayAllIssuesForm : Form
    {
        public displayAllIssuesForm()
        {
            InitializeComponent();

            this.FormClosing += displayAllIssuesForm_FormClosing;
        }

        //Ensures the application actually closes when the big red X is pressed.
        private void displayAllIssuesForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Environment.Exit(0);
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

        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            //Creating object of MainMenuForm
            mainMenuForm mm = new mainMenuForm();

            //Ensures resources are freed to allow the app to run better
            this.Hide();
            mm.Show();
        }
    }
}
