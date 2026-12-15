namespace PetAdoptionSystem
{
    public partial class DashboardForm : Form
    {

        private const int RecentApplicationLimit = 5;

        public DashboardForm() //Constructor
        {
            InitializeComponent();

            LoadDashboardStatistics();
            LoadRecentApplications();
        }


        private void LoadDashboardStatistics()
        {
            // Total number of pets
            int totalPets = AppData.PetManager.GetTotalPetsCount();
            lblTotalPetsCount.Text = totalPets.ToString();

            // Number of available pets
            int availablePets = AppData.PetManager.GetAvailablePetsCount();
            lblAvailablePetsCount.Text = availablePets.ToString();

            // Number of pending applications
            int pendingApplications = AppData.ApplicationManager.GetPendingApplicationsCount();
            lblPendingApplicationsCount.Text = pendingApplications.ToString();
        }


        private void btnDashboard_Click(object sender, EventArgs e)
        {

        }

        private void btnManagePets_Click(object sender, EventArgs e)
        {
            ManagePetsForm managePets = new ManagePetsForm(); //Creates a new instance
            managePets.Show(); //opens Manage Pets Form
            this.Hide(); //Hides the Dashboard
        }

        private void btnBrowsePets_Click(object sender, EventArgs e)
        {
            BrowsePetsForm browsePets = new BrowsePetsForm(true); //true means the user is an administrator.
            browsePets.Show();
            this.Hide();

        }

        private void btnManageApplications_Click(object sender, EventArgs e)
        {
            ManageApplicationsForm manageApplications = new ManageApplicationsForm();
            manageApplications.Show();
            this.Hide();

        }

        private void btnSidebarLogout_Click(object sender, EventArgs e)
        {
            WelcomeLoginForm login = new WelcomeLoginForm();
            login.Show();
            this.Close();
        }


        private void LoadRecentApplications()
        {
            List<AdoptionApplication> applications =
                AppData.ApplicationManager.GetRecentApplications(RecentApplicationLimit);

            dgvRecentApplications.Rows.Clear();

            foreach (AdoptionApplication application in applications)
            {
                dgvRecentApplications.Rows.Add(
                    $"APP{application.ApplicationID:D3}",
                    application.Applicant.ApplicantName,
                    application.Pet.PetName,
                    application.ApplicationDate.ToString("dd MMM yyyy"),
                    application.ApplicationStatus
                );
            }
        }

    }
}
