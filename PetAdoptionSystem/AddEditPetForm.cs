using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace PetAdoptionSystem
{
    public partial class AddEditPetForm : Form
    {

        private Pet? petToEdit; //? tells C# that this variable is allowed to be null
        private bool isEditMode = false;

        public AddEditPetForm()
        {
            InitializeComponent();

            txtPetID.Text = "Auto-generated";
        }

        private void btnSavePet_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtPetName.Text))
            {
                MessageBox.Show("Please enter the pet's name.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtPetName.Focus();
            }
            else if (cmbSpecies.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a species.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                cmbSpecies.Focus();
            }
            else if (string.IsNullOrWhiteSpace(txtBreed.Text))
            {
                MessageBox.Show("Please enter the pet's breed.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtBreed.Focus();
            }

            else if (numAge.Value < 0)
            {
                MessageBox.Show("Please enter a valid pet age.",
                    "Invalid Age",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                numAge.Focus();
            }

            else if (cmbGender.SelectedIndex == -1)
            {
                MessageBox.Show("Please select the pet's gender.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                cmbGender.Focus();
            }
            else if (cmbAdoptionStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an adoption status.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                cmbAdoptionStatus.Focus();
            }
            else if (string.IsNullOrWhiteSpace(txtPersonality.Text))
            {
                MessageBox.Show("Please enter the pet's personality or description.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtPersonality.Focus();
            }
            else if (picPetImage.Image == null)
            {
                MessageBox.Show("Please upload an image of the pet.",
                    "Missing Pet Image",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                btnBrowseImage.Focus();
            }

            else
            {
                Pet pet = new Pet();

                pet.PetID = isEditMode ? petToEdit!.PetID : 0; //! tells C# that we expect petToEdit to have a value when edit mode is active.
                pet.PetName = txtPetName.Text.Trim();
                pet.Species = cmbSpecies.Text;
                pet.Breed = txtBreed.Text.Trim();
                pet.Age = (int)numAge.Value;
                pet.Gender = cmbGender.Text;
                pet.AdoptionStatus = cmbAdoptionStatus.Text;
                pet.Personality = txtPersonality.Text.Trim();
                pet.PetImage = new Bitmap(picPetImage.Image);

                bool success;

                if (isEditMode)
                {
                    success = AppData.PetManager.UpdatePet(pet);
                }
                else
                {
                    success = AppData.PetManager.AddPet(pet);
                }

                if (success)
                {
                    
                    MessageBox.Show(
                        isEditMode ? "Pet details updated successfully!" : "Pet added successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Unable to save the pet. Please try again.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClearForm_Click(object sender, EventArgs e)
        {
            txtPetName.Clear();
            cmbSpecies.SelectedIndex = -1;
            txtBreed.Clear();
            numAge.Value = 0;
            cmbGender.SelectedIndex = -1;
            cmbAdoptionStatus.SelectedIndex = -1;
            txtPersonality.Clear();

            if (picPetImage.Image != null)
            {
                picPetImage.Image.Dispose();
                picPetImage.Image = null;
            }

            txtPetName.Focus();
        }

        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Title = "Select Pet Image";
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                using (FileStream fileStream = new FileStream(
                    openFileDialog.FileName, FileMode.Open, FileAccess.Read))
                {
                    using (Image selectedImage = Image.FromStream(fileStream))
                    {
                        picPetImage.Image = new Bitmap(selectedImage);
                    }
                }

                picPetImage.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private void btnRemoveImage_Click(object sender, EventArgs e)
        {
            if (picPetImage.Image != null)
            {
                picPetImage.Image.Dispose();
                picPetImage.Image = null;
            }
            else
            {
                MessageBox.Show("There is no image to remove.",
                    "No Image",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        public AddEditPetForm(Pet pet)
        {
            InitializeComponent();

            petToEdit = pet;
            isEditMode = true;

            txtPetID.Text = $"PET{pet.PetID:D3}";
            txtPetName.Text = pet.PetName;
            cmbSpecies.Text = pet.Species;
            txtBreed.Text = pet.Breed;
            numAge.Value = pet.Age;
            cmbGender.Text = pet.Gender;
            cmbAdoptionStatus.Text = pet.AdoptionStatus;
            txtPersonality.Text = pet.Personality;

            if (pet.PetImage != null)
            {
                picPetImage.Image = new Bitmap(pet.PetImage);
                picPetImage.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

    }
}
