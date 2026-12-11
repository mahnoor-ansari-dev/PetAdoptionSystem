using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PetAdoptionSystem
{
    public partial class ManagePetsForm : Form
    {
        public ManagePetsForm()
        {
            InitializeComponent();
        }

        private void btnSidebarDashboard_Click(object sender, EventArgs e)
        {
            DashboardForm dashboard = new DashboardForm();
            dashboard.Show();
            this.Close();
        }

        private void btnSidebarManagePets_Click(object sender, EventArgs e)
        {

        }

        private void btnSidebarBrowsePets_Click(object sender, EventArgs e)
        {
            BrowsePetsForm browsePets = new BrowsePetsForm(true);
            browsePets.Show();
            this.Close();
        }

        private void btnSidebarManageApplications_Click(object sender, EventArgs e)
        {
            ManageApplicationsForm manageApplications = new ManageApplicationsForm();
            manageApplications.Show();
            this.Close();
        }

        private void btnSidebarLogout_Click(object sender, EventArgs e)
        {
            WelcomeLoginForm login = new WelcomeLoginForm();
            login.Show();
            this.Close();
        }

        private void btnCloseSidebar_Click(object sender, EventArgs e)
        {
            pnlAdminSidebar.Visible = false;
        }

        private void btnAdminMenu_Click(object sender, EventArgs e)
        {
            pnlAdminSidebar.Visible = true;
        }

        private void btnAddNewPet_Click(object sender, EventArgs e)
        {
            AddEditPetForm addPetForm = new AddEditPetForm();
            addPetForm.ShowDialog();

            LoadPets();
        }

        private void btnEditPet_Click(object sender, EventArgs e)
        {
            if (dgvPets.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a pet to edit.",
                    "No Pet Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string? displayID = dgvPets.SelectedRows[0].Cells[0].Value?.ToString();

            if (string.IsNullOrWhiteSpace(displayID))
            {
                MessageBox.Show("Invalid Pet ID.");
                return;
            }

            int petID = Convert.ToInt32(displayID.Replace("PET", ""));

            Pet? selectedPet = AppData.PetManager.GetAllPets()
                .Find(p => p.PetID == petID);

            if (selectedPet != null)
            {
                AddEditPetForm editPetForm = new AddEditPetForm(selectedPet);
                editPetForm.ShowDialog();

                LoadPets();
            }
        }

        private void btnRemovePet_Click(object sender, EventArgs e)
        {
            if (dgvPets.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a pet to remove.",
                    "No Pet Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string? displayID = dgvPets.SelectedRows[0].Cells[0].Value?.ToString();

            if (string.IsNullOrWhiteSpace(displayID))
            {
                MessageBox.Show("Invalid Pet ID.");
                return;
            }

            int petID = Convert.ToInt32(displayID.Replace("PET", ""));

            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove this pet?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                bool success = AppData.PetManager.DeletePet(petID);

                if (success)
                {
                    MessageBox.Show("Pet removed successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadPets();
                }
                else
                {
                    MessageBox.Show("Unable to remove the pet.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void LoadPets()
        {
            dgvPets.Rows.Clear();

            List<Pet> pets = AppData.PetManager.GetAllPets();

            foreach (Pet pet in pets)
            {
                dgvPets.Rows.Add(
                    $"PET{pet.PetID:D3}",
                    pet.PetName,
                    pet.Species,
                    pet.Breed,
                    pet.Age,
                    pet.Gender,
                    pet.AdoptionStatus
                );
            }
        }

        private void ManagePetsForm_Load(object sender, EventArgs e)
        {
            LoadPets(); //whenever Manage Pets opens, the table automatically loads all stored pets.
        }
    }


}
