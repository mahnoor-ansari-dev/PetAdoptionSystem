using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PetAdoptionSystem
{
    public partial class ViewApplicationDetailsForm : Form
    {
        public ViewApplicationDetailsForm()
        {
            InitializeComponent();
        }

        public ViewApplicationDetailsForm(AdoptionApplication application)
    : this()
        {
            // Application Information
            lblAppIDValue.Text = $"APP{application.ApplicationID:D3}";
            lblAppDateValue.Text = application.ApplicationDate.ToString("dd/MM/yyyy");
            lblAppStatusValue.Text = application.ApplicationStatus;

            // Applicant Information
            lblApplicantNameValue.Text = application.Applicant.ApplicantName;
            lblApplicantEmailValue.Text = application.Applicant.Email;
            lblApplicantPhoneValue.Text = application.Applicant.ContactNumber;
            lblApplicantAddressValue.Text = application.Applicant.Address;
            lblApplicantReasonValue.Text = application.ReasonForAdoption;

            // Pet Information
            lblPetIDValue.Text = $"PET{application.Pet.PetID:D3}";
            lblPetNameValue.Text = application.Pet.PetName;
            lblSpeciesValue.Text = application.Pet.Species;
            lblBreedValue.Text = application.Pet.Breed;
            lblAgeValue.Text = application.Pet.Age.ToString();
            lblGenderValue.Text = application.Pet.Gender;
            lblPersonalityValue.Text = application.Pet.Personality;
            lblPetName.Text = application.Pet.PetName;

            // Pet Image
            picPet.Image = application.Pet.PetImage;
            picPet.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void btnBacktoManageApplications_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
