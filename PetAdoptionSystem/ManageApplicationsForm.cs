using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;

namespace PetAdoptionSystem
{
    public partial class ManageApplicationsForm : Form
    {
        public ManageApplicationsForm()
        {
            InitializeComponent();

            cmbStatusFilter.SelectedIndex = 0;

            LoadApplications();
        }



        private void LoadApplications()
        {
            // Retrieve applications from SQL Server
            List<AdoptionApplication> applications =
                AppData.ApplicationManager.GetAllApplications();

            string selectedStatus = cmbStatusFilter.SelectedItem?.ToString()
                                    ?? "All Applications";

            if (selectedStatus != "All Applications")
            {
                applications = applications
                    .Where(a => a.ApplicationStatus.Trim()
                    .Equals(selectedStatus.Trim(), StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // Clear existing rows
            dgvAdoptionApplications.Rows.Clear();

            // Display each application
            foreach (AdoptionApplication application in applications)
            {
                dgvAdoptionApplications.Rows.Add(
                    $"APP{application.ApplicationID:D3}",
                    application.Applicant.ApplicantName,
                    $"PET{application.Pet.PetID:D3}",
                    application.Pet.PetName,
                    application.Applicant.Email,
                    application.Applicant.ContactNumber,
                    application.ApplicationStatus
                );
            }

            if (applications.Count == 0)
            {
                lblNoApplications.Visible = true;
            }
            else
            {
                lblNoApplications.Visible = false;
            }
        }


        private void dgvApplications_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAdminMenu_Click(object sender, EventArgs e)
        {
            pnlAdminSidebar.Visible = true;
        }

        private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadApplications();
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

        private void btnSidebarBrowsePets_Click(object sender, EventArgs e)
        {
            BrowsePetsForm browsePets = new BrowsePetsForm(true);
            browsePets.Show();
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

        private void btnApprove_Click(object sender, EventArgs e)
        {
            if (dgvAdoptionApplications.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select an application first.",
                    "No Application Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string applicationIDText =
                dgvAdoptionApplications.CurrentRow.Cells[0].Value.ToString();

            int applicationID = Convert.ToInt32(
                applicationIDText.Replace("APP", ""));

            DialogResult confirmation = MessageBox.Show(
                "Are you sure you want to approve this adoption application?",
                "Confirm Approval",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation == DialogResult.Yes)
            {
                bool approved =
                    AppData.ApplicationManager.ApproveApplication(applicationID);

                if (approved)
                {
                    MessageBox.Show(
                        "The adoption application has been approved successfully!",
                        "Application Approved",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadApplications();
                }
                else
                {
                    MessageBox.Show(
                        "Unable to approve this application. It may no longer be pending, or the pet may no longer be available.",
                        "Approval Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    LoadApplications();
                }
            }
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            if (dgvAdoptionApplications.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select an application first.",
                    "No Application Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string applicationIDText =
                dgvAdoptionApplications.CurrentRow.Cells[0].Value.ToString();

            int applicationID = Convert.ToInt32(
                applicationIDText.Replace("APP", ""));

            DialogResult confirmation = MessageBox.Show(
                "Are you sure you want to reject this adoption application?",
                "Confirm Rejection",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation == DialogResult.Yes)
            {
                bool rejected =
                    AppData.ApplicationManager.RejectApplication(applicationID);

                if (rejected)
                {
                    MessageBox.Show(
                        "The adoption application has been rejected.",
                        "Application Rejected",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadApplications();
                }
                else
                {
                    MessageBox.Show(
                        "Unable to reject this application. It may no longer be pending.",
                        "Rejection Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    LoadApplications();
                }
            }
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (dgvAdoptionApplications.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select an application first.",
                    "No Application Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string applicationIDText =
                dgvAdoptionApplications.CurrentRow.Cells[0].Value.ToString();

            int applicationID = Convert.ToInt32(
                applicationIDText.Replace("APP", ""));

            AdoptionApplication? selectedApplication =
                AppData.ApplicationManager.GetAllApplications()
                .Find(a => a.ApplicationID == applicationID);

            if (selectedApplication == null)
            {
                MessageBox.Show(
                    "The selected application could not be found.",
                    "Application Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            ViewApplicationDetailsForm detailsForm =
                new ViewApplicationDetailsForm(selectedApplication);

            detailsForm.ShowDialog();
        }
    }
}
