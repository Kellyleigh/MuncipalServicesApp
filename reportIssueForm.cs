using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MuncipalServicesApp_ST10088764_PROG7312
{
    public partial class reportIssueForm : Form
    {

        //Declare all variables needed for list and file upload
        private string location = "";
        private string category = "";
        private string description = "";
        private string media = "";
        public String[] FilenameName;
        string fileToCopy = "filelocation\\file_name.txt";
        static String server = Environment.UserName;
        string newLocation = "C:\\Users\\" + server + "\\Downloads\\Uploads\\file_name.txt";
        static string folderLocation = "C:\\Users\\" + server + "\\Downloads\\Uploads\\";
        bool exists = System.IO.Directory.Exists(folderLocation);

        // Create a new List<Issues>
        List<Issues> issues = new List<Issues>();

        public reportIssueForm()
        {
            InitializeComponent();

            this.FormClosing += reportIssueForm_FormClosing;

            // Display the ProgressBar control.
            pbReportIssue.Visible = true;
            // Set Minimum to 0.
            pbReportIssue.Minimum = 0;
            // Set Maximum to 100.
            pbReportIssue.Maximum = 100;
            // Set the initial value of the ProgressBar.
            pbReportIssue.Value = 1;
        }

        private void btnChooseFile_Click(object sender, EventArgs e)
        {
            //Error handling
            try
            {
                DialogResult result = openFileDialog1.ShowDialog();

                //If the file is selected and ok is pressed, the filename will replace the label to show the user the file they have chosen
                if (result == DialogResult.OK)
                {
                    lblFileChosen.Text = openFileDialog1.FileName;

                    //Ensures that the progress bar will go fill up to 92% when the user clicks on the choose file button
                    pbReportIssue.Value = 92;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            //Error handling
            try
            {
                //Ensures that the progress bar will go fill up to 95% when the user has clicked on the upload button
                pbReportIssue.Value = 95;
                FilenameName = openFileDialog1.FileName.Split('\\');

                if (!exists)
                {
                    System.IO.Directory.CreateDirectory(folderLocation);
                    File.Copy(openFileDialog1.FileName, folderLocation + FilenameName[FilenameName.Length - 1]);
                    MessageBox.Show("File Uploaded");
                }
                else
                {
                    File.Copy(openFileDialog1.FileName, folderLocation + FilenameName[FilenameName.Length - 1]);
                    MessageBox.Show("File Uploaded");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            //Creating object of DisplayAllIssuesForm
            displayAllIssuesForm dai = new displayAllIssuesForm();

            //Error handling
            try
            {
                //Ensures that the user has to input all of the information that is required to report an issue
                if (tbLocation.Text != null && cbCategory.SelectedItem != null && rtbDescription.Text != null)
                {
                    //Saving information so it is no longer 'floating'
                    location = tbLocation.Text;
                    category = cbCategory.SelectedItem.ToString();
                    description = rtbDescription.Text;
                    media = lblFileChosen.Text;


                    // Create a new Issues object with the required properties
                    Issues issue = new Issues
                    {
                        Location = location,
                        Category = category,
                        Description = description,
                        Media = media
                    };

                    // Add the new issue to the list
                    issues.Add(issue);


                    // Add the issue object to the ListBox
                    foreach (var i in issues)
                    {
                        dai.rtbIssues.Text = i.ToString();
                    }

                    pbReportIssue.Value = 100;
                    MessageBox.Show("Issue has been reported successfully!");

                    this.Hide();
                    dai.Show();
                }
                else
                {
                    MessageBox.Show("Please fill in all of the details to report an issue.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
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
        private void reportIssueForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Environment.Exit(0);
        }

        private void tbLocation_TextChanged(object sender, EventArgs e)
        {
            //Ensures that the progress bar will go fill up to 30% when the user types input into the location textbox
            pbReportIssue.Value = 30;
        }

        private void cbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Ensures that the progress bar will go fill up to 60% when the user selectes a specific category from the combobox
            pbReportIssue.Value = 60;
        }

        private void rtbDescription_TextChanged(object sender, EventArgs e)
        {
            //Ensures that the progress bar will go fill up to 90% when the user types input into the description richtextbox
            pbReportIssue.Value = 90;
        }

        private void lblFileChosen_Click(object sender, EventArgs e)
        {
            //Error handling
            try
            {
                //Allows the user to open the file to ensure they are attaching the correct file.
                Process.Start(openFileDialog1.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
