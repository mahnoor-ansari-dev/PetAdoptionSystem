using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace PetAdoptionSystem
{
    public partial class CheckApplicationStatusForm : Form
    {
        public CheckApplicationStatusForm()
        {
            InitializeComponent();

            MakePanelRounded(pnlStatusResult, 25);

            pnlStatusResult.Visible = false;
        }


        private void MakePanelRounded(Panel panel, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(panel.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(panel.Width - radius, panel.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, panel.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

            panel.Region = new Region(path);
        }

        private void btnCheckStatus_Click(object sender, EventArgs e)
        {
            // Get the entered details
            string applicationIDText = txtApplicationID.Text.Trim().ToUpper();
            string email = txtEmail.Text.Trim();

            // Check for empty fields
            if (string.IsNullOrWhiteSpace(applicationIDText) ||
                string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show(
                    "Please enter both your Application ID and email address.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Remove APP from the Application ID
            if (applicationIDText.StartsWith("APP"))
            {
                applicationIDText = applicationIDText.Substring(3);
            }

            // Validate Application ID
            if (!int.TryParse(applicationIDText, out int applicationID))
            {
                MessageBox.Show(
                    "Please enter a valid Application ID, such as APP001.",
                    "Invalid Application ID",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Retrieve the application from SQL Server
            AdoptionApplication? application =
                AppData.ApplicationManager.CheckApplicationStatus(applicationID, email);

            // Check whether an application was found
            if (application == null)
            {
                pnlStatusResult.Visible = false;

                MessageBox.Show(
                    "No application was found matching those details. Please check your Application ID and email address.",
                    "Application Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            // Display the applicant's name
            lblAppNameStatus.Text =
                $"Hey {application.Applicant.ApplicantName}!";

            // Display a message based on the application status
            if (application.ApplicationStatus == "Pending")
            {
                lblResultStatus.Text =
                    $"Your adoption application for {application.Pet.PetName} is currently under review. " +
                    "Our team is carefully reviewing your application. " +
                    "Thank you for your patience!";
            }
            else if (application.ApplicationStatus == "Approved")
            {
                lblResultStatus.Text = $"Wonderful news! Your adoption application for {application.Pet.PetName} has been approved! " +
                    "We're so happy that you're taking the next step towards giving them a loving home. " +
                    "For further procedures and information, please contact us through our Paw Haven email.";
            }
            else if (application.ApplicationStatus == "Rejected")
            {
                lblResultStatus.Text = $"Thank you for your interest in adopting {application.Pet.PetName}. " +
                    "Unfortunately, your application has not been approved. " +
                    "Please don't lose hope! We encourage you to explore our other lovely pets who are waiting for a loving home.";
            }

            // Show the result panel
            pnlStatusResult.Visible = true;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
