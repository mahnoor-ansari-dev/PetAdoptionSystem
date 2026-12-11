using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PetAdoptionSystem
{
    public partial class ViewPetDetailsForm : Form
    {
        public ViewPetDetailsForm()
        {
            InitializeComponent();
        }

        public ViewPetDetailsForm(Pet pet) : this()
        {
            lblPetIDValue.Text = $"PET{pet.PetID:D3}";
            lblPetNameValue.Text = pet.PetName;
            lblSpeciesValue.Text = pet.Species;
            lblBreedValue.Text = pet.Breed;
            lblAgeValue.Text = pet.Age.ToString();
            lblGenderValue.Text = pet.Gender;
            lblPersonalityValue.Text = pet.Personality;
            lblAdoptionStatusValue.Text = pet.AdoptionStatus;

            lblPetName.Text = $"Meet {pet.PetName}!";

            picPet.Image = pet.PetImage;
            picPet.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void btnBacktoBrowsing_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
