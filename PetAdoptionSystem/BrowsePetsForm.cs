using System;
using System.Collections.Generic; // Allows us to use List<T>.
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PetAdoptionSystem
{
    // Defines the form used to browse, search, view and apply for available pets.
    public partial class BrowsePetsForm : Form
    {
        // Stores whether the current user is an administrator.
        private bool isAdmin;

        // Constructor that receives whether the form is being opened by an admin.
        public BrowsePetsForm(bool isAdmin)
        {
            InitializeComponent(); // Loads and initializes the controls designed in the Designer.

            this.isAdmin = isAdmin; // Stores the constructor parameter in this form's field.

            // Shows admin navigation controls only for administrators.
            pnlAdminSidebar.Visible = isAdmin;
            btnAdminMenu.Visible = isAdmin;

            // Hides visitor-only options from administrators.
            btnApplyForAdoption.Visible = !isAdmin;
            btnCheckApplicationStatus.Visible = !isAdmin;

            LoadAvailablePets(); 
        }


        private void LoadAvailablePets() // Starts the process of loading available pets.
        {
            SearchAndDisplayPets(); // Reuses the search and display method with no search entered.
        }


        // Searches for pets and displays the matching results in the DataGridView.
        private void SearchAndDisplayPets()
        {
            string searchTerm = txtSearchPet.Text.Trim(); // Gets the search text and removes unnecessary spaces at its beginning and end.

            List<Pet> matchingPets; // Declares a list that will contain the pets matching the search.

            if (string.IsNullOrWhiteSpace(searchTerm)) // If the search box is empty
            {
                matchingPets = AppData.PetManager.GetAvailablePets(); 
            }
            else
            {
                matchingPets = AppData.PetManager.SearchPets(searchTerm)
                    .FindAll(p => p.AdoptionStatus == "Available");
            }

            dgvAvailablePets.Rows.Clear(); // Removes existing rows before displaying the new search results.

            // Goes through each matching pet in the list.
            foreach (Pet pet in matchingPets)
            {
                // Adds the pet's information as a new row in the DataGridView.
                dgvAvailablePets.Rows.Add(
                    $"PET{pet.PetID:D3}",
                    pet.PetName,
                    pet.Species,
                    pet.Breed,
                    pet.Age,
                    pet.Gender,
                    pet.Personality,
                    pet.AdoptionStatus
                );
            }

            if (matchingPets.Count == 0)
            {
                lblSearchResults.Text = "No available pets found matching your search.";
            }
            else if (string.IsNullOrWhiteSpace(searchTerm))
            {
                lblSearchResults.Text = $"{matchingPets.Count} available pets found."; // Displays the total available pets when no search term was entered.
            }
            else
            {
                lblSearchResults.Text = $"{matchingPets.Count} matching pet(s) found.";
            }
        }




        private void btnAdminMenu_Click(object sender, EventArgs e)
        {
            pnlAdminSidebar.Visible = true;
        }

        // Automatically refreshes search results whenever the search text changes.
        private void txtSearchPet_TextChanged(object sender, EventArgs e)
        {
            SearchAndDisplayPets();
        }

        private void btnSearchPet_Click(object sender, EventArgs e)
        {
            SearchAndDisplayPets();
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (dgvAvailablePets.CurrentRow == null) // Checks whether a row has been selected.
            {
                MessageBox.Show(
                    "Please select a pet to view its details.",
                    "No Pet Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return; // Stops the method because no pet is selected.
            }

            // Retrieves the displayed ID from the first cell of the selected row.
            string petIDText = dgvAvailablePets.CurrentRow.Cells[0].Value.ToString();

            int petID = Convert.ToInt32(petIDText.Replace("PET", ""));

            Pet? selectedPet = AppData.PetManager.GetAllPets() // Finds the pet object with the matching ID in the complete pet list.
                .Find(p => p.PetID == petID);

            if (selectedPet == null) // Checks whether the pet was successfully found.
            {
                MessageBox.Show(
                    "The selected pet could not be found.",
                    "Pet Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return; // Stops if the pet cannot be located.
            }

            // Creates the details form and passes the selected Pet object to it.
            ViewPetDetailsForm detailsForm = new ViewPetDetailsForm(selectedPet);

            detailsForm.ShowDialog(); // Opens the details form as a dialog.
        }

        private void btnApplyForAdoption_Click(object sender, EventArgs e)
        {
            if (isAdmin) // Prevents administrators from applying for adoption.
            {
                return;
            }

            // Checks that the visitor selected a pet.
            if (dgvAvailablePets.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select a pet before applying for adoption.",
                    "No Pet Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            // Gets the selected pet's displayed ID.
            string petIDText = dgvAvailablePets.CurrentRow.Cells[0].Value.ToString();

            int petID = Convert.ToInt32(petIDText.Replace("PET", "")); // Converts the displayed ID into its numeric database ID.


            Pet? selectedPet = AppData.PetManager.GetAllPets() // Finds the corresponding Pet object.
                .Find(p => p.PetID == petID);

            if (selectedPet == null)
            {
                MessageBox.Show(
                    "The selected pet could not be found.",
                    "Pet Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            // Creates the application form and passes the selected pet into it.
            AdoptionApplicationForm applicationForm = new AdoptionApplicationForm(selectedPet);

            applicationForm.ShowDialog(); // Opens the adoption application form as a dialog.
        }

        private void btnSidebarDashboard_Click(object sender, EventArgs e)
        {
            DashboardForm dashboard = new DashboardForm(); //Creates a new instance of your DashboardForm.
            dashboard.Show();
            this.Close();
        }

        // Navigates to the admin dashboard.
        private void btnSidebarManagePets_Click(object sender, EventArgs e)
        {
            ManagePetsForm managePets = new ManagePetsForm();
            managePets.Show();
            this.Close(); // Closes the current browsing form.
        }

        private void btnSidebarManageAdoptionApplications_Click(object sender, EventArgs e)
        {
            ManageApplicationsForm manageApplications = new ManageApplicationsForm();
            manageApplications.Show();
            this.Close(); // Closes the current browsing form.
        }

        private void btnCloseSidebar_Click(object sender, EventArgs e)
        {
            pnlAdminSidebar.Visible = false;
        }

        private void btnSidebarLogout_Click(object sender, EventArgs e)
        {
            WelcomeLoginForm login = new WelcomeLoginForm();
            login.Show();
            this.Close();
        }

        private void btnCheckApplicationStatus_Click(object sender, EventArgs e)
        {
            // Prevents administrators from accessing the visitor status-check feature.
            if (isAdmin)
            {
                return;
            }

            // Creates the application status checking form.
            CheckApplicationStatusForm statusForm = new CheckApplicationStatusForm(); 

            statusForm.ShowDialog();
        }
    }
}
