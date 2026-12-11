namespace PetAdoptionSystem
{
    partial class BrowsePetsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblBrowsePetsTitle = new Label();
            lblBrowsePetsDescription = new Label();
            txtSearchPet = new TextBox();
            btnSearchPet = new Button();
            lblAvailablePetsTitle = new Label();
            dgvAvailablePets = new DataGridView();
            colBrowsePetID = new DataGridViewTextBoxColumn();
            colBrowsePetName = new DataGridViewTextBoxColumn();
            colBrowseSpecies = new DataGridViewTextBoxColumn();
            colBrowseBreed = new DataGridViewTextBoxColumn();
            colBrowseAge = new DataGridViewTextBoxColumn();
            colBrowseGender = new DataGridViewTextBoxColumn();
            colBrowsePersonality = new DataGridViewTextBoxColumn();
            colBrowseStatus = new DataGridViewTextBoxColumn();
            btnApplyForAdoption = new Button();
            btnViewDetails = new Button();
            btnAdminMenu = new Button();
            lblSearchResults = new Label();
            pnlAdminSidebar = new Panel();
            btnSidebarLogout = new Button();
            lblSubtitle = new Label();
            lblAppName = new Label();
            btnSidebarManageAdoptionApplications = new Button();
            btnSidebarBrowsePets = new Button();
            btnSidebarManagePets = new Button();
            btnSidebarDashboard = new Button();
            btnCloseSidebar = new Button();
            btnCheckApplicationStatus = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAvailablePets).BeginInit();
            pnlAdminSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // lblBrowsePetsTitle
            // 
            lblBrowsePetsTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBrowsePetsTitle.ForeColor = Color.Indigo;
            lblBrowsePetsTitle.Location = new Point(29, 35);
            lblBrowsePetsTitle.Name = "lblBrowsePetsTitle";
            lblBrowsePetsTitle.Size = new Size(466, 45);
            lblBrowsePetsTitle.TabIndex = 0;
            lblBrowsePetsTitle.Text = "Find Your New Best Friend";
            lblBrowsePetsTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblBrowsePetsDescription
            // 
            lblBrowsePetsDescription.BackColor = Color.White;
            lblBrowsePetsDescription.ForeColor = Color.Gray;
            lblBrowsePetsDescription.Location = new Point(34, 80);
            lblBrowsePetsDescription.Name = "lblBrowsePetsDescription";
            lblBrowsePetsDescription.Size = new Size(369, 30);
            lblBrowsePetsDescription.TabIndex = 1;
            lblBrowsePetsDescription.Text = "Explore our lovely pets looking for a forever home.";
            lblBrowsePetsDescription.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtSearchPet
            // 
            txtSearchPet.BackColor = Color.White;
            txtSearchPet.Font = new Font("Segoe UI", 11F);
            txtSearchPet.Location = new Point(37, 133);
            txtSearchPet.Name = "txtSearchPet";
            txtSearchPet.Size = new Size(300, 32);
            txtSearchPet.TabIndex = 2;
            txtSearchPet.TextChanged += txtSearchPet_TextChanged;
            // 
            // btnSearchPet
            // 
            btnSearchPet.FlatStyle = FlatStyle.Flat;
            btnSearchPet.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearchPet.ForeColor = Color.Indigo;
            btnSearchPet.Location = new Point(349, 130);
            btnSearchPet.Name = "btnSearchPet";
            btnSearchPet.Size = new Size(110, 38);
            btnSearchPet.TabIndex = 3;
            btnSearchPet.Text = "Search";
            btnSearchPet.UseVisualStyleBackColor = false;
            btnSearchPet.Click += btnSearchPet_Click;
            // 
            // lblAvailablePetsTitle
            // 
            lblAvailablePetsTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAvailablePetsTitle.ForeColor = Color.Indigo;
            lblAvailablePetsTitle.Location = new Point(30, 190);
            lblAvailablePetsTitle.Name = "lblAvailablePetsTitle";
            lblAvailablePetsTitle.Size = new Size(216, 40);
            lblAvailablePetsTitle.TabIndex = 4;
            lblAvailablePetsTitle.Text = "Available Pets";
            lblAvailablePetsTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvAvailablePets
            // 
            dgvAvailablePets.AllowUserToAddRows = false;
            dgvAvailablePets.AllowUserToDeleteRows = false;
            dgvAvailablePets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAvailablePets.BackgroundColor = Color.White;
            dgvAvailablePets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAvailablePets.Columns.AddRange(new DataGridViewColumn[] { colBrowsePetID, colBrowsePetName, colBrowseSpecies, colBrowseBreed, colBrowseAge, colBrowseGender, colBrowsePersonality, colBrowseStatus });
            dgvAvailablePets.Location = new Point(30, 240);
            dgvAvailablePets.MultiSelect = false;
            dgvAvailablePets.Name = "dgvAvailablePets";
            dgvAvailablePets.ReadOnly = true;
            dgvAvailablePets.RowHeadersWidth = 51;
            dgvAvailablePets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAvailablePets.Size = new Size(1120, 400);
            dgvAvailablePets.TabIndex = 5;
            // 
            // colBrowsePetID
            // 
            colBrowsePetID.HeaderText = "Pet ID";
            colBrowsePetID.MinimumWidth = 6;
            colBrowsePetID.Name = "colBrowsePetID";
            colBrowsePetID.ReadOnly = true;
            // 
            // colBrowsePetName
            // 
            colBrowsePetName.HeaderText = "Pet Name";
            colBrowsePetName.MinimumWidth = 6;
            colBrowsePetName.Name = "colBrowsePetName";
            colBrowsePetName.ReadOnly = true;
            // 
            // colBrowseSpecies
            // 
            colBrowseSpecies.HeaderText = "Species";
            colBrowseSpecies.MinimumWidth = 6;
            colBrowseSpecies.Name = "colBrowseSpecies";
            colBrowseSpecies.ReadOnly = true;
            // 
            // colBrowseBreed
            // 
            colBrowseBreed.HeaderText = "Breed";
            colBrowseBreed.MinimumWidth = 6;
            colBrowseBreed.Name = "colBrowseBreed";
            colBrowseBreed.ReadOnly = true;
            // 
            // colBrowseAge
            // 
            colBrowseAge.HeaderText = "Age";
            colBrowseAge.MinimumWidth = 6;
            colBrowseAge.Name = "colBrowseAge";
            colBrowseAge.ReadOnly = true;
            // 
            // colBrowseGender
            // 
            colBrowseGender.HeaderText = "Gender";
            colBrowseGender.MinimumWidth = 6;
            colBrowseGender.Name = "colBrowseGender";
            colBrowseGender.ReadOnly = true;
            // 
            // colBrowsePersonality
            // 
            colBrowsePersonality.HeaderText = "Personality";
            colBrowsePersonality.MinimumWidth = 6;
            colBrowsePersonality.Name = "colBrowsePersonality";
            colBrowsePersonality.ReadOnly = true;
            // 
            // colBrowseStatus
            // 
            colBrowseStatus.HeaderText = "Adoption Status";
            colBrowseStatus.MinimumWidth = 6;
            colBrowseStatus.Name = "colBrowseStatus";
            colBrowseStatus.ReadOnly = true;
            // 
            // btnApplyForAdoption
            // 
            btnApplyForAdoption.FlatStyle = FlatStyle.Flat;
            btnApplyForAdoption.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnApplyForAdoption.ForeColor = Color.Indigo;
            btnApplyForAdoption.Location = new Point(240, 650);
            btnApplyForAdoption.Name = "btnApplyForAdoption";
            btnApplyForAdoption.Size = new Size(200, 45);
            btnApplyForAdoption.TabIndex = 6;
            btnApplyForAdoption.Text = "Apply for Adoption";
            btnApplyForAdoption.UseVisualStyleBackColor = false;
            btnApplyForAdoption.Click += btnApplyForAdoption_Click;
            // 
            // btnViewDetails
            // 
            btnViewDetails.FlatStyle = FlatStyle.Flat;
            btnViewDetails.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewDetails.ForeColor = Color.Indigo;
            btnViewDetails.Location = new Point(29, 650);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(200, 45);
            btnViewDetails.TabIndex = 7;
            btnViewDetails.Text = "View Details";
            btnViewDetails.UseVisualStyleBackColor = false;
            btnViewDetails.Click += btnViewDetails_Click;
            // 
            // btnAdminMenu
            // 
            btnAdminMenu.BackColor = Color.White;
            btnAdminMenu.FlatAppearance.BorderSize = 0;
            btnAdminMenu.FlatStyle = FlatStyle.Flat;
            btnAdminMenu.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdminMenu.ForeColor = Color.Indigo;
            btnAdminMenu.Location = new Point(0, 0);
            btnAdminMenu.Name = "btnAdminMenu";
            btnAdminMenu.Size = new Size(149, 40);
            btnAdminMenu.TabIndex = 9;
            btnAdminMenu.Text = "☰ Admin Menu";
            btnAdminMenu.UseVisualStyleBackColor = false;
            btnAdminMenu.Click += btnAdminMenu_Click;
            // 
            // lblSearchResults
            // 
            lblSearchResults.AutoSize = true;
            lblSearchResults.BackColor = Color.White;
            lblSearchResults.ForeColor = Color.Red;
            lblSearchResults.Location = new Point(37, 173);
            lblSearchResults.Name = "lblSearchResults";
            lblSearchResults.Size = new Size(0, 20);
            lblSearchResults.TabIndex = 14;
            lblSearchResults.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlAdminSidebar
            // 
            pnlAdminSidebar.BackColor = Color.Indigo;
            pnlAdminSidebar.Controls.Add(btnSidebarLogout);
            pnlAdminSidebar.Controls.Add(lblSubtitle);
            pnlAdminSidebar.Controls.Add(lblAppName);
            pnlAdminSidebar.Controls.Add(btnSidebarManageAdoptionApplications);
            pnlAdminSidebar.Controls.Add(btnSidebarBrowsePets);
            pnlAdminSidebar.Controls.Add(btnSidebarManagePets);
            pnlAdminSidebar.Controls.Add(btnSidebarDashboard);
            pnlAdminSidebar.Controls.Add(btnCloseSidebar);
            pnlAdminSidebar.Location = new Point(0, 0);
            pnlAdminSidebar.Name = "pnlAdminSidebar";
            pnlAdminSidebar.Size = new Size(275, 703);
            pnlAdminSidebar.TabIndex = 16;
            // 
            // btnSidebarLogout
            // 
            btnSidebarLogout.BackColor = Color.Indigo;
            btnSidebarLogout.FlatStyle = FlatStyle.Flat;
            btnSidebarLogout.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSidebarLogout.ForeColor = Color.White;
            btnSidebarLogout.Location = new Point(93, 638);
            btnSidebarLogout.Name = "btnSidebarLogout";
            btnSidebarLogout.Size = new Size(90, 45);
            btnSidebarLogout.TabIndex = 7;
            btnSidebarLogout.Text = "Logout";
            btnSidebarLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnSidebarLogout.UseVisualStyleBackColor = false;
            btnSidebarLogout.Click += btnSidebarLogout_Click;
            // 
            // lblSubtitle
            // 
            lblSubtitle.BackColor = Color.Indigo;
            lblSubtitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.Gainsboro;
            lblSubtitle.Location = new Point(5, 40);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(222, 25);
            lblSubtitle.TabIndex = 6;
            lblSubtitle.Text = "PET ADOPTION SYSTEM";
            lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblAppName
            // 
            lblAppName.BackColor = Color.Indigo;
            lblAppName.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAppName.ForeColor = Color.White;
            lblAppName.Location = new Point(0, 0);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(184, 40);
            lblAppName.TabIndex = 5;
            lblAppName.Text = "Paw Haven";
            lblAppName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnSidebarManageAdoptionApplications
            // 
            btnSidebarManageAdoptionApplications.BackColor = Color.Indigo;
            btnSidebarManageAdoptionApplications.FlatStyle = FlatStyle.Flat;
            btnSidebarManageAdoptionApplications.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSidebarManageAdoptionApplications.ForeColor = Color.White;
            btnSidebarManageAdoptionApplications.Location = new Point(20, 345);
            btnSidebarManageAdoptionApplications.Name = "btnSidebarManageAdoptionApplications";
            btnSidebarManageAdoptionApplications.Size = new Size(233, 45);
            btnSidebarManageAdoptionApplications.TabIndex = 4;
            btnSidebarManageAdoptionApplications.Text = "Adoption Applications";
            btnSidebarManageAdoptionApplications.TextAlign = ContentAlignment.MiddleLeft;
            btnSidebarManageAdoptionApplications.UseVisualStyleBackColor = false;
            btnSidebarManageAdoptionApplications.Click += btnSidebarManageAdoptionApplications_Click;
            // 
            // btnSidebarBrowsePets
            // 
            btnSidebarBrowsePets.BackColor = Color.MediumPurple;
            btnSidebarBrowsePets.FlatStyle = FlatStyle.Flat;
            btnSidebarBrowsePets.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSidebarBrowsePets.ForeColor = Color.White;
            btnSidebarBrowsePets.Location = new Point(20, 290);
            btnSidebarBrowsePets.Name = "btnSidebarBrowsePets";
            btnSidebarBrowsePets.Size = new Size(233, 45);
            btnSidebarBrowsePets.TabIndex = 3;
            btnSidebarBrowsePets.Text = "Browse Pets";
            btnSidebarBrowsePets.TextAlign = ContentAlignment.MiddleLeft;
            btnSidebarBrowsePets.UseVisualStyleBackColor = false;
            // 
            // btnSidebarManagePets
            // 
            btnSidebarManagePets.BackColor = Color.Indigo;
            btnSidebarManagePets.FlatStyle = FlatStyle.Flat;
            btnSidebarManagePets.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSidebarManagePets.ForeColor = Color.White;
            btnSidebarManagePets.Location = new Point(20, 235);
            btnSidebarManagePets.Name = "btnSidebarManagePets";
            btnSidebarManagePets.Size = new Size(233, 45);
            btnSidebarManagePets.TabIndex = 2;
            btnSidebarManagePets.Text = "Manage Pets";
            btnSidebarManagePets.TextAlign = ContentAlignment.MiddleLeft;
            btnSidebarManagePets.UseVisualStyleBackColor = false;
            btnSidebarManagePets.Click += btnSidebarManagePets_Click;
            // 
            // btnSidebarDashboard
            // 
            btnSidebarDashboard.BackColor = Color.Indigo;
            btnSidebarDashboard.FlatStyle = FlatStyle.Flat;
            btnSidebarDashboard.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSidebarDashboard.ForeColor = Color.White;
            btnSidebarDashboard.Location = new Point(20, 180);
            btnSidebarDashboard.Name = "btnSidebarDashboard";
            btnSidebarDashboard.Size = new Size(233, 45);
            btnSidebarDashboard.TabIndex = 1;
            btnSidebarDashboard.Text = "Dashboard";
            btnSidebarDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnSidebarDashboard.UseVisualStyleBackColor = false;
            btnSidebarDashboard.Click += btnSidebarDashboard_Click;
            // 
            // btnCloseSidebar
            // 
            btnCloseSidebar.FlatAppearance.BorderSize = 0;
            btnCloseSidebar.FlatStyle = FlatStyle.Flat;
            btnCloseSidebar.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCloseSidebar.ForeColor = Color.White;
            btnCloseSidebar.Location = new Point(238, 0);
            btnCloseSidebar.Name = "btnCloseSidebar";
            btnCloseSidebar.Size = new Size(37, 48);
            btnCloseSidebar.TabIndex = 0;
            btnCloseSidebar.Text = "X";
            btnCloseSidebar.UseVisualStyleBackColor = true;
            btnCloseSidebar.Click += btnCloseSidebar_Click;
            // 
            // btnCheckApplicationStatus
            // 
            btnCheckApplicationStatus.FlatStyle = FlatStyle.Flat;
            btnCheckApplicationStatus.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCheckApplicationStatus.ForeColor = Color.Indigo;
            btnCheckApplicationStatus.Location = new Point(925, 650);
            btnCheckApplicationStatus.Name = "btnCheckApplicationStatus";
            btnCheckApplicationStatus.Size = new Size(225, 45);
            btnCheckApplicationStatus.TabIndex = 17;
            btnCheckApplicationStatus.Text = "Check Application Status";
            btnCheckApplicationStatus.UseVisualStyleBackColor = false;
            btnCheckApplicationStatus.Click += btnCheckApplicationStatus_Click;
            // 
            // BrowsePetsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1182, 703);
            Controls.Add(btnCheckApplicationStatus);
            Controls.Add(pnlAdminSidebar);
            Controls.Add(lblSearchResults);
            Controls.Add(btnAdminMenu);
            Controls.Add(btnViewDetails);
            Controls.Add(btnApplyForAdoption);
            Controls.Add(dgvAvailablePets);
            Controls.Add(lblAvailablePetsTitle);
            Controls.Add(btnSearchPet);
            Controls.Add(txtSearchPet);
            Controls.Add(lblBrowsePetsDescription);
            Controls.Add(lblBrowsePetsTitle);
            MaximizeBox = false;
            Name = "BrowsePetsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Paw Haven | Browse Pets";
            ((System.ComponentModel.ISupportInitialize)dgvAvailablePets).EndInit();
            pnlAdminSidebar.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBrowsePetsTitle;
        private Label lblBrowsePetsDescription;
        private TextBox txtSearchPet;
        private Button btnSearchPet;
        private Label lblAvailablePetsTitle;
        private DataGridView dgvAvailablePets;
        private Button btnApplyForAdoption;
        private DataGridViewTextBoxColumn colBrowsePetID;
        private DataGridViewTextBoxColumn colBrowsePetName;
        private DataGridViewTextBoxColumn colBrowseSpecies;
        private DataGridViewTextBoxColumn colBrowseBreed;
        private DataGridViewTextBoxColumn colBrowseAge;
        private DataGridViewTextBoxColumn colBrowseGender;
        private DataGridViewTextBoxColumn colBrowsePersonality;
        private DataGridViewTextBoxColumn colBrowseStatus;
        private Button btnViewDetails;
        private Button btnAdminMenu;
        private Label lblSearchResults;
        private Panel pnlAdminSidebar;
        private Button btnSidebarLogout;
        private Label lblSubtitle;
        private Label lblAppName;
        private Button btnSidebarManageAdoptionApplications;
        private Button btnSidebarBrowsePets;
        private Button btnSidebarManagePets;
        private Button btnSidebarDashboard;
        private Button btnCloseSidebar;
        private Button btnCheckApplicationStatus;
    }
}