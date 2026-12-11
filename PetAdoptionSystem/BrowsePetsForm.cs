using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PetAdoptionSystem
{
    public partial class BrowsePetsForm : Form
    {
        private bool isAdmin;

        public BrowsePetsForm(bool isAdmin)
        {
            InitializeComponent();

            this.isAdmin = isAdmin;

            pnlAdminSidebar.Visible = isAdmin;
            btnAdminMenu.Visible = isAdmin;
            btnApplyForAdoption.Visible = !isAdmin;
            btnCheckApplicationStatus.Visible = !isAdmin;

            LoadAvailablePets();
        }


        private void LoadAvailablePets()
        {
            SearchAndDisplayPets();
        }



        private void SearchAndDisplayPets()
        {
            string searchTerm = txtSearchPet.Text.Trim();

            List<Pet> matchingPets;

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                matchingPets = AppData.PetManager.GetAvailablePets();
            }
            else
            {
                matchingPets = AppData.PetManager.SearchPets(searchTerm)
                    .FindAll(p => p.AdoptionStatus == "Available");
            }

            dgvAvailablePets.Rows.Clear();

            foreach (Pet pet in matchingPets)
            {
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
                lblSearchResults.Text = $"{matchingPets.Count} available pets found.";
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
            if (dgvAvailablePets.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select a pet to view its details.",
                    "No Pet Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            string petIDText = dgvAvailablePets.CurrentRow.Cells[0].Value.ToString();

            int petID = Convert.ToInt32(petIDText.Replace("PET", ""));

            Pet? selectedPet = AppData.PetManager.GetAllPets()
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

            ViewPetDetailsForm detailsForm = new ViewPetDetailsForm(selectedPet);

            detailsForm.ShowDialog();
        }

        private void btnApplyForAdoption_Click(object sender, EventArgs e)
        {
            if (isAdmin)
            {
                return;
            }

            if (dgvAvailablePets.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select a pet before applying for adoption.",
                    "No Pet Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            string petIDText = dgvAvailablePets.CurrentRow.Cells[0].Value.ToString();
            int petID = Convert.ToInt32(petIDText.Replace("PET", ""));

            Pet? selectedPet = AppData.PetManager.GetAllPets()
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

            AdoptionApplicationForm applicationForm =
                new AdoptionApplicationForm(selectedPet);

            applicationForm.ShowDialog();
        }

        private void btnSidebarDashboard_Click(object sender, EventArgs e)
        {
            DashboardForm dashboard = new DashboardForm();
            dashboard.Show();
            this.Close();
        }

        private void btnSidebarManagePets_Click(object sender, EventArgs e)
        {
            ManagePetsForm managePets = new ManagePetsForm();
            managePets.Show();
            this.Close();
        }

        private void btnSidebarManageAdoptionApplications_Click(object sender, EventArgs e)
        {
            ManageApplicationsForm manageApplications = new ManageApplicationsForm();
            manageApplications.Show();
            this.Close();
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
            if (isAdmin)
            {
                return;
            }

            CheckApplicationStatusForm statusForm = new CheckApplicationStatusForm();

            statusForm.ShowDialog();
        }
    }
}
