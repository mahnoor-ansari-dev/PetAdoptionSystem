using System; // Imports the basic .NET functionality.
using System.Collections.Generic; // Provides classes for working with collections.
using System.ComponentModel;
using System.Data; // Provides classes for working with data.
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO; // Provides classes for working with files and streams.

namespace PetAdoptionSystem
{
    // Defines the form used to add new pets or edit existing pet details.
    public partial class AddEditPetForm : Form
    {
        // Stores the pet being edited.
        private Pet? petToEdit; //? tells C# that this variable is allowed to be null

        // Tracks whether the form is being used to edit an existing pet.
        // False means adding a new pet; true means editing.
        private bool isEditMode = false;

        public AddEditPetForm() // Constructor used when opening the form to add a new pet.
        {
            InitializeComponent(); // Loads and initialises the form controls.

            txtPetID.Text = "Auto-generated"; //msg because the Pet ID is generated automatically
        }

        // Executes when the Save Pet button is clicked.
        private void btnSavePet_Click(object sender, EventArgs e)
        {
            // Checks whether the pet name is empty or contains only spaces
            if (string.IsNullOrWhiteSpace(txtPetName.Text))
            {
                MessageBox.Show("Please enter the pet's name.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtPetName.Focus(); // Moves the cursor to the pet name textbox.
            }
            else if (cmbSpecies.SelectedIndex == -1) // Checks whether a species has been selected from the dropdown.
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
                txtBreed.Focus(); // Moves focus to the breed textbox.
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

            else // Executes only when all validation checks have passed.
            {
                Pet pet = new Pet(); // Creates a new Pet object to store the entered information.


                // If editing, keep the existing Pet ID.
                // If adding a new pet, use 0 because the database generates the ID.
                // The ! tells C# that petToEdit is expected to have a value in edit mode.
                pet.PetID = isEditMode ? petToEdit!.PetID : 0; 
                pet.PetName = txtPetName.Text.Trim(); // Gets the pet name and removes unnecessary spaces at the beginning and end.
                pet.Species = cmbSpecies.Text;
                pet.Breed = txtBreed.Text.Trim(); // Gets the breed and removes unnecessary spaces.
                pet.Age = (int)numAge.Value;  // Converts the age from decimal to integer.
                pet.Gender = cmbGender.Text;
                pet.AdoptionStatus = cmbAdoptionStatus.Text;
                pet.Personality = txtPersonality.Text.Trim();
                pet.PetImage = new Bitmap(picPetImage.Image); // Creates a new Bitmap copy of the selected pet image.

                bool success; // Stores whether the database operation was successful.

                if (isEditMode) // Checks whether the form is being used to edit an existing pet.
                {
                    success = AppData.PetManager.UpdatePet(pet); // Updates the existing pet record in the database.
                }
                else
                {
                    success = AppData.PetManager.AddPet(pet); // Adds a new pet record to the database.
                }

                if (success) // Checks whether the database operation was successful.
                {
                    
                    MessageBox.Show(
                        isEditMode ? "Pet details updated successfully!" : "Pet added successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK; // Sets the dialog result to OK to indicate successful completion.
                    this.Close(); // Closes the form.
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

        // Executes when the Back button is clicked.
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close(); // Closes the current form.
        }

        // Executes when the Clear Form button is clicked.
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

        // Executes when the Browse Image button is clicked.
        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            // Creates a dialog that allows the user to select a file.
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Title = "Select Pet Image"; // Sets the title displayed on the file selection window.
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"; // Restricts the displayed files to supported image formats.

            if (openFileDialog.ShowDialog() == DialogResult.OK) // Checks whether the user selected a file and clicked Open.
            {

                // Opens the selected image file using a FileStream.
                // using automatically releases the file resources afterwards.
                using (FileStream fileStream = new FileStream(
                    openFileDialog.FileName, FileMode.Open, FileAccess.Read))
                {
                    // Loads the selected image from the file stream.
                    // using releases the temporary image resources afterwards.
                    using (Image selectedImage = Image.FromStream(fileStream))
                    {
                        picPetImage.Image = new Bitmap(selectedImage); // Creates a separate Bitmap copy and displays it in the PictureBox.
                    }
                }
                // Resizes the displayed image to fit inside the PictureBox while maintaining its original proportions.
                picPetImage.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        // Executes when the Remove Image button is clicked.
        private void btnRemoveImage_Click(object sender, EventArgs e)
        {
            if (picPetImage.Image != null)
            {
                picPetImage.Image.Dispose(); // Releases the resources used by the image.
                picPetImage.Image = null;  // Removes the image from the PictureBox.
            }
            else
            {
                MessageBox.Show("There is no image to remove.",
                    "No Image",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        // Constructor used when opening the form to edit an existing pet.
        // Receives the selected Pet object as a parameter.
        public AddEditPetForm(Pet pet)
        {
            InitializeComponent(); // Loads and initialises the form controls.

            petToEdit = pet; // Stores the pet object that needs to be edited.
            isEditMode = true;

            // Fills the form with the existing pet information.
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
