namespace PetAdoptionSystem
{
    partial class ManagePetsForm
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
            lblManagePetsTitle = new Label();
            lblManagePetsDescription = new Label();
            btnAddNewPet = new Button();
            btnEditPet = new Button();
            btnRemovePet = new Button();
            dgvPets = new DataGridView();
            colPetID = new DataGridViewTextBoxColumn();
            colPetName = new DataGridViewTextBoxColumn();
            colSpecies = new DataGridViewTextBoxColumn();
            colBreed = new DataGridViewTextBoxColumn();
            colAge = new DataGridViewTextBoxColumn();
            colGender = new DataGridViewTextBoxColumn();
            colAdoptionStatus = new DataGridViewTextBoxColumn();
            btnAdminMenu = new Button();
            pnlAdminSidebar = new Panel();
            btnSidebarLogout = new Button();
            lblSubtitle = new Label();
            lblAppName = new Label();
            btnSidebarManageApplications = new Button();
            btnSidebarBrowsePets = new Button();
            btnSidebarManagePets = new Button();
            btnSidebarDashboard = new Button();
            btnCloseSidebar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPets).BeginInit();
            pnlAdminSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // lblManagePetsTitle
            // 
            lblManagePetsTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblManagePetsTitle.ForeColor = Color.Indigo;
            lblManagePetsTitle.Location = new Point(30, 45);
            lblManagePetsTitle.Name = "lblManagePetsTitle";
            lblManagePetsTitle.Size = new Size(245, 45);
            lblManagePetsTitle.TabIndex = 0;
            lblManagePetsTitle.Text = "Manage Pets";
            lblManagePetsTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblManagePetsDescription
            // 
            lblManagePetsDescription.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblManagePetsDescription.ForeColor = Color.Gray;
            lblManagePetsDescription.Location = new Point(30, 95);
            lblManagePetsDescription.Name = "lblManagePetsDescription";
            lblManagePetsDescription.Size = new Size(328, 30);
            lblManagePetsDescription.TabIndex = 1;
            lblManagePetsDescription.Text = "View, add, edit, and manage shelter pets.";
            lblManagePetsDescription.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnAddNewPet
            // 
            btnAddNewPet.FlatStyle = FlatStyle.Flat;
            btnAddNewPet.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddNewPet.ForeColor = Color.Indigo;
            btnAddNewPet.Location = new Point(30, 145);
            btnAddNewPet.Name = "btnAddNewPet";
            btnAddNewPet.Size = new Size(160, 45);
            btnAddNewPet.TabIndex = 2;
            btnAddNewPet.Text = "+ Add New Pet";
            btnAddNewPet.TextAlign = ContentAlignment.MiddleLeft;
            btnAddNewPet.UseVisualStyleBackColor = false;
            btnAddNewPet.Click += btnAddNewPet_Click;
            // 
            // btnEditPet
            // 
            btnEditPet.FlatStyle = FlatStyle.Flat;
            btnEditPet.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditPet.ForeColor = Color.Indigo;
            btnEditPet.Location = new Point(205, 145);
            btnEditPet.Name = "btnEditPet";
            btnEditPet.Size = new Size(140, 45);
            btnEditPet.TabIndex = 3;
            btnEditPet.Text = "Edit Pet";
            btnEditPet.TextAlign = ContentAlignment.MiddleLeft;
            btnEditPet.UseVisualStyleBackColor = false;
            btnEditPet.Click += btnEditPet_Click;
            // 
            // btnRemovePet
            // 
            btnRemovePet.FlatStyle = FlatStyle.Flat;
            btnRemovePet.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRemovePet.ForeColor = Color.Indigo;
            btnRemovePet.Location = new Point(360, 145);
            btnRemovePet.Name = "btnRemovePet";
            btnRemovePet.Size = new Size(150, 45);
            btnRemovePet.TabIndex = 4;
            btnRemovePet.Text = "Remove Pet";
            btnRemovePet.TextAlign = ContentAlignment.MiddleLeft;
            btnRemovePet.UseVisualStyleBackColor = false;
            btnRemovePet.Click += btnRemovePet_Click;
            // 
            // dgvPets
            // 
            dgvPets.AllowUserToAddRows = false;
            dgvPets.AllowUserToDeleteRows = false;
            dgvPets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPets.BackgroundColor = Color.White;
            dgvPets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPets.Columns.AddRange(new DataGridViewColumn[] { colPetID, colPetName, colSpecies, colBreed, colAge, colGender, colAdoptionStatus });
            dgvPets.Location = new Point(30, 210);
            dgvPets.MultiSelect = false;
            dgvPets.Name = "dgvPets";
            dgvPets.ReadOnly = true;
            dgvPets.RowHeadersWidth = 51;
            dgvPets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPets.Size = new Size(1120, 470);
            dgvPets.TabIndex = 5;
            // 
            // colPetID
            // 
            colPetID.HeaderText = "Pet ID";
            colPetID.MinimumWidth = 6;
            colPetID.Name = "colPetID";
            colPetID.ReadOnly = true;
            // 
            // colPetName
            // 
            colPetName.HeaderText = "Pet Name";
            colPetName.MinimumWidth = 6;
            colPetName.Name = "colPetName";
            colPetName.ReadOnly = true;
            // 
            // colSpecies
            // 
            colSpecies.HeaderText = "Species";
            colSpecies.MinimumWidth = 6;
            colSpecies.Name = "colSpecies";
            colSpecies.ReadOnly = true;
            // 
            // colBreed
            // 
            colBreed.HeaderText = "Breed";
            colBreed.MinimumWidth = 6;
            colBreed.Name = "colBreed";
            colBreed.ReadOnly = true;
            // 
            // colAge
            // 
            colAge.HeaderText = "Age";
            colAge.MinimumWidth = 6;
            colAge.Name = "colAge";
            colAge.ReadOnly = true;
            // 
            // colGender
            // 
            colGender.HeaderText = "Gender";
            colGender.MinimumWidth = 6;
            colGender.Name = "colGender";
            colGender.ReadOnly = true;
            // 
            // colAdoptionStatus
            // 
            colAdoptionStatus.HeaderText = "Adoption Status";
            colAdoptionStatus.MinimumWidth = 6;
            colAdoptionStatus.Name = "colAdoptionStatus";
            colAdoptionStatus.ReadOnly = true;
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
            btnAdminMenu.TabIndex = 7;
            btnAdminMenu.Text = "☰ Admin Menu";
            btnAdminMenu.UseVisualStyleBackColor = false;
            btnAdminMenu.Click += btnAdminMenu_Click;
            // 
            // pnlAdminSidebar
            // 
            pnlAdminSidebar.BackColor = Color.Indigo;
            pnlAdminSidebar.Controls.Add(btnSidebarLogout);
            pnlAdminSidebar.Controls.Add(lblSubtitle);
            pnlAdminSidebar.Controls.Add(lblAppName);
            pnlAdminSidebar.Controls.Add(btnSidebarManageApplications);
            pnlAdminSidebar.Controls.Add(btnSidebarBrowsePets);
            pnlAdminSidebar.Controls.Add(btnSidebarManagePets);
            pnlAdminSidebar.Controls.Add(btnSidebarDashboard);
            pnlAdminSidebar.Controls.Add(btnCloseSidebar);
            pnlAdminSidebar.Location = new Point(0, 0);
            pnlAdminSidebar.Name = "pnlAdminSidebar";
            pnlAdminSidebar.Size = new Size(275, 703);
            pnlAdminSidebar.TabIndex = 9;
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
            // btnSidebarManageApplications
            // 
            btnSidebarManageApplications.BackColor = Color.Indigo;
            btnSidebarManageApplications.FlatStyle = FlatStyle.Flat;
            btnSidebarManageApplications.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSidebarManageApplications.ForeColor = Color.White;
            btnSidebarManageApplications.Location = new Point(20, 345);
            btnSidebarManageApplications.Name = "btnSidebarManageApplications";
            btnSidebarManageApplications.Size = new Size(233, 61);
            btnSidebarManageApplications.TabIndex = 4;
            btnSidebarManageApplications.Text = "Manage Adoption Applications";
            btnSidebarManageApplications.TextAlign = ContentAlignment.MiddleLeft;
            btnSidebarManageApplications.UseVisualStyleBackColor = false;
            btnSidebarManageApplications.Click += btnSidebarManageApplications_Click;
            // 
            // btnSidebarBrowsePets
            // 
            btnSidebarBrowsePets.BackColor = Color.Indigo;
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
            btnSidebarBrowsePets.Click += btnSidebarBrowsePets_Click;
            // 
            // btnSidebarManagePets
            // 
            btnSidebarManagePets.BackColor = Color.MediumPurple;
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
            // ManagePetsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1182, 703);
            Controls.Add(pnlAdminSidebar);
            Controls.Add(btnAdminMenu);
            Controls.Add(dgvPets);
            Controls.Add(btnRemovePet);
            Controls.Add(btnEditPet);
            Controls.Add(btnAddNewPet);
            Controls.Add(lblManagePetsDescription);
            Controls.Add(lblManagePetsTitle);
            Name = "ManagePetsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Paw Haven | Manage Pets";
            Load += ManagePetsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPets).EndInit();
            pnlAdminSidebar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblManagePetsTitle;
        private Label lblManagePetsDescription;
        private Button btnAddNewPet;
        private Button btnEditPet;
        private Button btnRemovePet;
        private DataGridView dgvPets;
        private DataGridViewTextBoxColumn colPetID;
        private DataGridViewTextBoxColumn colPetName;
        private DataGridViewTextBoxColumn colSpecies;
        private DataGridViewTextBoxColumn colBreed;
        private DataGridViewTextBoxColumn colAge;
        private DataGridViewTextBoxColumn colGender;
        private DataGridViewTextBoxColumn colAdoptionStatus;
        private Button btnAdminMenu;
        private Panel pnlAdminSidebar;
        private Button btnSidebarLogout;
        private Label lblSubtitle;
        private Label lblAppName;
        private Button btnSidebarManageApplications;
        private Button btnSidebarBrowsePets;
        private Button btnSidebarManagePets;
        private Button btnSidebarDashboard;
        private Button btnCloseSidebar;
    }
}