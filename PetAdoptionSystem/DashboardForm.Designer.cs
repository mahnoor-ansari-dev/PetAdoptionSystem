namespace PetAdoptionSystem
{
    partial class DashboardForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            btnSidebarLogout = new Button();
            btnManageApplications = new Button();
            btnBrowsePets = new Button();
            btnManagePets = new Button();
            lblSubtitle = new Label();
            lblAppName = new Label();
            btnDashboard = new Button();
            lblWelcome = new Label();
            lblDescription = new Label();
            pnlTotalPets = new Panel();
            lblTotalPetsCount = new Label();
            lblTotalPetsTitle = new Label();
            pnlAvailablePets = new Panel();
            lblAvailablePetsCount = new Label();
            lblAvailablePetsTitle = new Label();
            pnlPendingApplications = new Panel();
            lblPendingApplicationsCount = new Label();
            lblPendingApplicationsTitle = new Label();
            lblRecentApplications = new Label();
            dgvRecentApplications = new DataGridView();
            colApplicationID = new DataGridViewTextBoxColumn();
            colApplicantName = new DataGridViewTextBoxColumn();
            colPetName = new DataGridViewTextBoxColumn();
            colApplicationDate = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            pnlSidebar.SuspendLayout();
            pnlTotalPets.SuspendLayout();
            pnlAvailablePets.SuspendLayout();
            pnlPendingApplications.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentApplications).BeginInit();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.Indigo;
            pnlSidebar.Controls.Add(btnSidebarLogout);
            pnlSidebar.Controls.Add(btnManageApplications);
            pnlSidebar.Controls.Add(btnBrowsePets);
            pnlSidebar.Controls.Add(btnManagePets);
            pnlSidebar.Controls.Add(lblSubtitle);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(244, 703);
            pnlSidebar.TabIndex = 0;
            // 
            // btnSidebarLogout
            // 
            btnSidebarLogout.BackColor = Color.Indigo;
            btnSidebarLogout.FlatStyle = FlatStyle.Flat;
            btnSidebarLogout.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSidebarLogout.ForeColor = Color.White;
            btnSidebarLogout.Location = new Point(73, 645);
            btnSidebarLogout.Name = "btnSidebarLogout";
            btnSidebarLogout.Size = new Size(90, 45);
            btnSidebarLogout.TabIndex = 8;
            btnSidebarLogout.Text = "Logout";
            btnSidebarLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnSidebarLogout.UseVisualStyleBackColor = false;
            btnSidebarLogout.Click += btnSidebarLogout_Click;
            // 
            // btnManageApplications
            // 
            btnManageApplications.FlatStyle = FlatStyle.Flat;
            btnManageApplications.ForeColor = Color.White;
            btnManageApplications.Location = new Point(20, 290);
            btnManageApplications.Name = "btnManageApplications";
            btnManageApplications.Size = new Size(201, 56);
            btnManageApplications.TabIndex = 5;
            btnManageApplications.Text = "Manage Adoption Applications";
            btnManageApplications.TextAlign = ContentAlignment.MiddleLeft;
            btnManageApplications.UseVisualStyleBackColor = false;
            btnManageApplications.Click += btnManageApplications_Click;
            // 
            // btnBrowsePets
            // 
            btnBrowsePets.FlatStyle = FlatStyle.Flat;
            btnBrowsePets.ForeColor = Color.White;
            btnBrowsePets.Location = new Point(20, 235);
            btnBrowsePets.Name = "btnBrowsePets";
            btnBrowsePets.Size = new Size(200, 45);
            btnBrowsePets.TabIndex = 4;
            btnBrowsePets.Text = "Browse Pets";
            btnBrowsePets.TextAlign = ContentAlignment.MiddleLeft;
            btnBrowsePets.UseVisualStyleBackColor = true;
            btnBrowsePets.Click += btnBrowsePets_Click;
            // 
            // btnManagePets
            // 
            btnManagePets.FlatStyle = FlatStyle.Flat;
            btnManagePets.ForeColor = Color.White;
            btnManagePets.Location = new Point(20, 180);
            btnManagePets.Name = "btnManagePets";
            btnManagePets.Size = new Size(200, 45);
            btnManagePets.TabIndex = 3;
            btnManagePets.Text = "Manage Pets";
            btnManagePets.TextAlign = ContentAlignment.MiddleLeft;
            btnManagePets.UseVisualStyleBackColor = true;
            btnManagePets.Click += btnManagePets_Click;
            // 
            // lblSubtitle
            // 
            lblSubtitle.BackColor = Color.Indigo;
            lblSubtitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.Gainsboro;
            lblSubtitle.Location = new Point(26, 65);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(222, 25);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "PET ADOPTION SYSTEM";
            lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblAppName
            // 
            lblAppName.BackColor = Color.Indigo;
            lblAppName.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAppName.ForeColor = Color.White;
            lblAppName.Location = new Point(22, 25);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(222, 40);
            lblAppName.TabIndex = 1;
            lblAppName.Text = "Paw Haven";
            lblAppName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.MediumPurple;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(21, 125);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(200, 45);
            btnDashboard.TabIndex = 2;
            btnDashboard.Text = "Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.Indigo;
            lblWelcome.Location = new Point(275, 35);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(405, 46);
            lblWelcome.TabIndex = 3;
            lblWelcome.Text = "Welcome to Paw Haven!";
            lblWelcome.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDescription
            // 
            lblDescription.ForeColor = Color.Gray;
            lblDescription.Location = new Point(281, 80);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(451, 30);
            lblDescription.TabIndex = 4;
            lblDescription.Text = "Manage your shelter and help pets find loving homes.";
            lblDescription.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlTotalPets
            // 
            pnlTotalPets.BorderStyle = BorderStyle.FixedSingle;
            pnlTotalPets.Controls.Add(lblTotalPetsCount);
            pnlTotalPets.Controls.Add(lblTotalPetsTitle);
            pnlTotalPets.Location = new Point(275, 130);
            pnlTotalPets.Name = "pnlTotalPets";
            pnlTotalPets.Size = new Size(260, 130);
            pnlTotalPets.TabIndex = 5;
            // 
            // lblTotalPetsCount
            // 
            lblTotalPetsCount.AutoSize = true;
            lblTotalPetsCount.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPetsCount.ForeColor = Color.Indigo;
            lblTotalPetsCount.Location = new Point(15, 50);
            lblTotalPetsCount.Name = "lblTotalPetsCount";
            lblTotalPetsCount.Size = new Size(100, 60);
            lblTotalPetsCount.TabIndex = 1;
            lblTotalPetsCount.Text = "120";
            lblTotalPetsCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotalPetsTitle
            // 
            lblTotalPetsTitle.AutoSize = true;
            lblTotalPetsTitle.ForeColor = Color.Gray;
            lblTotalPetsTitle.Location = new Point(15, 15);
            lblTotalPetsTitle.Name = "lblTotalPetsTitle";
            lblTotalPetsTitle.Size = new Size(105, 23);
            lblTotalPetsTitle.TabIndex = 0;
            lblTotalPetsTitle.Text = "TOTAL PETS";
            lblTotalPetsTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlAvailablePets
            // 
            pnlAvailablePets.BorderStyle = BorderStyle.FixedSingle;
            pnlAvailablePets.Controls.Add(lblAvailablePetsCount);
            pnlAvailablePets.Controls.Add(lblAvailablePetsTitle);
            pnlAvailablePets.Location = new Point(555, 130);
            pnlAvailablePets.Name = "pnlAvailablePets";
            pnlAvailablePets.Size = new Size(260, 130);
            pnlAvailablePets.TabIndex = 6;
            // 
            // lblAvailablePetsCount
            // 
            lblAvailablePetsCount.AutoSize = true;
            lblAvailablePetsCount.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAvailablePetsCount.ForeColor = Color.Indigo;
            lblAvailablePetsCount.Location = new Point(15, 50);
            lblAvailablePetsCount.Name = "lblAvailablePetsCount";
            lblAvailablePetsCount.Size = new Size(75, 60);
            lblAvailablePetsCount.TabIndex = 1;
            lblAvailablePetsCount.Text = "85";
            lblAvailablePetsCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblAvailablePetsTitle
            // 
            lblAvailablePetsTitle.AutoSize = true;
            lblAvailablePetsTitle.ForeColor = Color.Gray;
            lblAvailablePetsTitle.Location = new Point(15, 15);
            lblAvailablePetsTitle.Name = "lblAvailablePetsTitle";
            lblAvailablePetsTitle.Size = new Size(142, 23);
            lblAvailablePetsTitle.TabIndex = 0;
            lblAvailablePetsTitle.Text = "AVAILABLE PETS";
            lblAvailablePetsTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlPendingApplications
            // 
            pnlPendingApplications.BorderStyle = BorderStyle.FixedSingle;
            pnlPendingApplications.Controls.Add(lblPendingApplicationsCount);
            pnlPendingApplications.Controls.Add(lblPendingApplicationsTitle);
            pnlPendingApplications.Location = new Point(835, 130);
            pnlPendingApplications.Name = "pnlPendingApplications";
            pnlPendingApplications.Size = new Size(260, 130);
            pnlPendingApplications.TabIndex = 7;
            // 
            // lblPendingApplicationsCount
            // 
            lblPendingApplicationsCount.AutoSize = true;
            lblPendingApplicationsCount.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPendingApplicationsCount.ForeColor = Color.Indigo;
            lblPendingApplicationsCount.Location = new Point(15, 50);
            lblPendingApplicationsCount.Name = "lblPendingApplicationsCount";
            lblPendingApplicationsCount.Size = new Size(75, 60);
            lblPendingApplicationsCount.TabIndex = 1;
            lblPendingApplicationsCount.Text = "12";
            lblPendingApplicationsCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPendingApplicationsTitle
            // 
            lblPendingApplicationsTitle.AutoSize = true;
            lblPendingApplicationsTitle.ForeColor = Color.Gray;
            lblPendingApplicationsTitle.Location = new Point(15, 15);
            lblPendingApplicationsTitle.Name = "lblPendingApplicationsTitle";
            lblPendingApplicationsTitle.Size = new Size(209, 23);
            lblPendingApplicationsTitle.TabIndex = 0;
            lblPendingApplicationsTitle.Text = "PENDING APPLICATIONS";
            lblPendingApplicationsTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblRecentApplications
            // 
            lblRecentApplications.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecentApplications.ForeColor = Color.Indigo;
            lblRecentApplications.Location = new Point(275, 295);
            lblRecentApplications.Name = "lblRecentApplications";
            lblRecentApplications.Size = new Size(414, 40);
            lblRecentApplications.TabIndex = 2;
            lblRecentApplications.Text = "Recent Adoption Applications";
            lblRecentApplications.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvRecentApplications
            // 
            dgvRecentApplications.AllowUserToAddRows = false;
            dgvRecentApplications.AllowUserToDeleteRows = false;
            dgvRecentApplications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentApplications.BackgroundColor = Color.White;
            dgvRecentApplications.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecentApplications.Columns.AddRange(new DataGridViewColumn[] { colApplicationID, colApplicantName, colPetName, colApplicationDate, colStatus });
            dgvRecentApplications.Location = new Point(275, 345);
            dgvRecentApplications.MultiSelect = false;
            dgvRecentApplications.Name = "dgvRecentApplications";
            dgvRecentApplications.ReadOnly = true;
            dgvRecentApplications.RowHeadersVisible = false;
            dgvRecentApplications.RowHeadersWidth = 51;
            dgvRecentApplications.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecentApplications.Size = new Size(850, 250);
            dgvRecentApplications.TabIndex = 8;
            // 
            // colApplicationID
            // 
            colApplicationID.HeaderText = "Application ID";
            colApplicationID.MinimumWidth = 6;
            colApplicationID.Name = "colApplicationID";
            colApplicationID.ReadOnly = true;
            colApplicationID.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colApplicantName
            // 
            colApplicantName.HeaderText = "Applicant Name";
            colApplicantName.MinimumWidth = 6;
            colApplicantName.Name = "colApplicantName";
            colApplicantName.ReadOnly = true;
            colApplicantName.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPetName
            // 
            colPetName.HeaderText = "Pet Name";
            colPetName.MinimumWidth = 6;
            colPetName.Name = "colPetName";
            colPetName.ReadOnly = true;
            colPetName.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colApplicationDate
            // 
            colApplicationDate.HeaderText = "Application Date";
            colApplicationDate.MinimumWidth = 6;
            colApplicationDate.Name = "colApplicationDate";
            colApplicationDate.ReadOnly = true;
            colApplicationDate.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            colStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(10F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1182, 703);
            Controls.Add(dgvRecentApplications);
            Controls.Add(lblRecentApplications);
            Controls.Add(pnlPendingApplications);
            Controls.Add(pnlAvailablePets);
            Controls.Add(pnlTotalPets);
            Controls.Add(lblDescription);
            Controls.Add(lblWelcome);
            Controls.Add(btnDashboard);
            Controls.Add(lblAppName);
            Controls.Add(pnlSidebar);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Paw Haven - Admin Dashboard";
            pnlSidebar.ResumeLayout(false);
            pnlTotalPets.ResumeLayout(false);
            pnlTotalPets.PerformLayout();
            pnlAvailablePets.ResumeLayout(false);
            pnlAvailablePets.PerformLayout();
            pnlPendingApplications.ResumeLayout(false);
            pnlPendingApplications.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentApplications).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSidebar;
        private Label lblAppName;
        private Label lblSubtitle;
        private Button btnDashboard;
        private Button btnManagePets;
        private Button btnManageApplications;
        private Button btnBrowsePets;
        private Label lblWelcome;
        private Label lblDescription;
        private Panel pnlTotalPets;
        private Label lblTotalPetsCount;
        private Label lblTotalPetsTitle;
        private Panel pnlAvailablePets;
        private Label lblAvailablePetsCount;
        private Label lblAvailablePetsTitle;
        private Panel pnlPendingApplications;
        private Label lblPendingApplicationsCount;
        private Label lblPendingApplicationsTitle;
        private Label lblRecentApplications;
        private DataGridView dgvRecentApplications;
        private Button btnSidebarLogout;
        private DataGridViewTextBoxColumn colApplicationID;
        private DataGridViewTextBoxColumn colApplicantName;
        private DataGridViewTextBoxColumn colPetName;
        private DataGridViewTextBoxColumn colApplicationDate;
        private DataGridViewTextBoxColumn colStatus;
    }
}
