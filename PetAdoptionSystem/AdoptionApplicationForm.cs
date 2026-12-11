using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace PetAdoptionSystem
{
    public partial class AdoptionApplicationForm : Form
    {
        private Pet? selectedPet;

        public AdoptionApplicationForm()
        {
            InitializeComponent();

            txtApplicationID.ReadOnly = true;
            txtApplicationID.Text = "Auto-generated";
        }


        public AdoptionApplicationForm(Pet selectedPet) : this()
        {
            this.selectedPet = selectedPet;

            textPetID.Text = $"PET{selectedPet.PetID:D3}";
            txtPetName.Text = selectedPet.PetName;
            txtSpecies.Text = selectedPet.Species;
        }


        private void btnSubmitApplication_Click(object sender, EventArgs e)
        {
            string fullName = txtApplicantFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string reason = txtReasonToAdopt.Text.Trim();
            string applicantAddress = txtAddress.Text.Trim();


            // Check Full Name
            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Please enter your full name.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtApplicantFullName.Focus();
            }

            // Check Email
            else if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Please enter your email address.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtEmail.Focus();
            }

            // Validate Email Format
            else if (!IsValidEmail(email))
            {
                MessageBox.Show("Please enter a valid email address.",
                    "Invalid Email",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                txtEmail.Focus();
            }

            // Check Phone Number
            else if (string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Please enter your phone number.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPhone.Focus();
            }

            // Validate Phone Number
            else if (!IsValidPhone(phone))
            {
                MessageBox.Show("Please enter a valid phone number.",
                    "Invalid Phone Number",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                txtPhone.Focus();
            }

            // Check Address
            else if (string.IsNullOrWhiteSpace(applicantAddress))
            {
                MessageBox.Show("Please enter your residential address.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtAddress.Focus();
            }

            // Check Adoption Reason
            else if (string.IsNullOrWhiteSpace(reason))
            {
                MessageBox.Show("Please provide a reason for adopting this pet.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtReasonToAdopt.Focus();
            }

            // All validations passed
            else
            {
                if (selectedPet == null)
                {
                    MessageBox.Show(
                        "No pet has been selected. Please return to Browse Pets.",
                        "Pet Not Selected",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                try
                {
                    // Create Applicant object
                    Applicant applicant = new Applicant();

                    applicant.UpdateApplicantDetails(
                        fullName,
                        phone,
                        email,
                        applicantAddress
                    );

                    // Create AdoptionApplication object
                    AdoptionApplication application = new AdoptionApplication();

                    application.Pet = selectedPet;
                    application.Applicant = applicant;
                    application.ReasonForAdoption = reason;
                    application.ApplicationDate = DateTime.Now;
                    application.ApplicationStatus = "Pending";

                    // Save application to SQL Server
                    bool isSubmitted = AppData.ApplicationManager.SubmitApplication(application);

                    if (isSubmitted)
                    {
                        // Display automatically generated Application ID
                        txtApplicationID.Text = $"APP{application.ApplicationID:D3}";

                        MessageBox.Show(
                            $"Your adoption application has been submitted successfully!\n\nYour Application ID is: APP{application.ApplicationID:D3}",
                            "Application Submitted",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        btnSubmitApplication.Enabled = false;
                    }
                    else
                    {
                        MessageBox.Show(
                            "Unable to submit your application. Please check your details and try again.",
                            "Submission Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "An error occurred while submitting your application:\n" + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }


        // Email Validation
        private bool IsValidEmail(string email)
        {
            try
            {
                MailAddress address = new MailAddress(email);
                return address.Address == email;
            }
            catch
            {
                return false;
            }
        }


        // Phone Number Validation
        private bool IsValidPhone(string phone)
        {
            bool validFormat = Regex.IsMatch(phone, @"^\+?[0-9\s().-]+$");

            string digits = Regex.Replace(phone, @"\D", "");

            return validFormat && digits.Length >= 7 && digits.Length <= 15;
        }
    }
}
