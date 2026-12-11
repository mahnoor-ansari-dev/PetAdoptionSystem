namespace PetAdoptionSystem
{
    partial class ManageApplicationsForm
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
            lblHeading = new Label();
            lblDescription = new Label();
            lblFilter = new Label();
            cmbStatusFilter = new ComboBox();
            dgvAdoptionApplications = new DataGridView();
            colApplicationID = new DataGridViewTextBoxColumn();
            colApplicantName = new DataGridViewTextBoxColumn();
            colPetID = new DataGridViewTextBoxColumn();
            colPetName = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            btnApprove = new Button();
            btnReject = new Button();
            btnViewDetails = new Button();
            btnAdminMenu = new Button();
            pnlAdminSidebar = new Panel();
            btnSidebarLogout = new Button();
            lblSubtitle = new Label();
            lblAppName = new Label();
            btnSidebarApplications = new Button();
            btnSidebarBrowsePets = new Button();
            btnSidebarManagePets = new Button();
            btnSidebarDashboard = new Button();
            btnCloseSidebar = new Button();
            lblNoApplications = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvAdoptionApplications).BeginInit();
            pnlAdminSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeading.ForeColor = Color.Indigo;
            lblHeading.Location = new Point(38, 53);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(415, 50);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "Adoption Applications";
            lblHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescription.ForeColor = Color.DimGray;
            lblDescription.Location = new Point(38, 103);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(554, 23);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Review and manage pet adoption applications submitted by applicants.";
            lblDescription.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFilter.ForeColor = Color.Black;
            lblFilter.Location = new Point(38, 168);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(137, 23);
            lblFilter.TabIndex = 2;
            lblFilter.Text = "Filter by Status:";
            lblFilter.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbStatusFilter
            // 
            cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusFilter.Font = new Font("Segoe UI", 10F);
            cmbStatusFilter.FormattingEnabled = true;
            cmbStatusFilter.Items.AddRange(new object[] { "All Applications", "Pending", "Approved", "Rejected" });
            cmbStatusFilter.Location = new Point(193, 168);
            cmbStatusFilter.Name = "cmbStatusFilter";
            cmbStatusFilter.Size = new Size(220, 31);
            cmbStatusFilter.TabIndex = 3;
            cmbStatusFilter.SelectedIndexChanged += cmbStatusFilter_SelectedIndexChanged;
            // 
            // dgvAdoptionApplications
            // 
            dgvAdoptionApplications.AllowUserToAddRows = false;
            dgvAdoptionApplications.AllowUserToDeleteRows = false;
            dgvAdoptionApplications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAdoptionApplications.BackgroundColor = Color.White;
            dgvAdoptionApplications.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAdoptionApplications.Columns.AddRange(new DataGridViewColumn[] { colApplicationID, colApplicantName, colPetID, colPetName, colEmail, colPhone, colStatus });
            dgvAdoptionApplications.Location = new Point(38, 228);
            dgvAdoptionApplications.MultiSelect = false;
            dgvAdoptionApplications.Name = "dgvAdoptionApplications";
            dgvAdoptionApplications.ReadOnly = true;
            dgvAdoptionApplications.RowHeadersVisible = false;
            dgvAdoptionApplications.RowHeadersWidth = 51;
            dgvAdoptionApplications.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAdoptionApplications.Size = new Size(1100, 350);
            dgvAdoptionApplications.TabIndex = 4;
            // 
            // colApplicationID
            // 
            colApplicationID.HeaderText = "Application ID";
            colApplicationID.MinimumWidth = 6;
            colApplicationID.Name = "colApplicationID";
            colApplicationID.ReadOnly = true;
            // 
            // colApplicantName
            // 
            colApplicantName.HeaderText = "Applicant Name";
            colApplicantName.MinimumWidth = 6;
            colApplicantName.Name = "colApplicantName";
            colApplicantName.ReadOnly = true;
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
            // colEmail
            // 
            colEmail.HeaderText = "Email";
            colEmail.MinimumWidth = 6;
            colEmail.Name = "colEmail";
            colEmail.ReadOnly = true;
            // 
            // colPhone
            // 
            colPhone.HeaderText = "Phone";
            colPhone.MinimumWidth = 6;
            colPhone.Name = "colPhone";
            colPhone.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // btnApprove
            // 
            btnApprove.BackColor = Color.Indigo;
            btnApprove.FlatStyle = FlatStyle.Flat;
            btnApprove.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnApprove.ForeColor = Color.White;
            btnApprove.Location = new Point(558, 613);
            btnApprove.Name = "btnApprove";
            btnApprove.Size = new Size(190, 45);
            btnApprove.TabIndex = 5;
            btnApprove.Text = "Approve Application";
            btnApprove.UseVisualStyleBackColor = false;
            btnApprove.Click += btnApprove_Click;
            // 
            // btnReject
            // 
            btnReject.BackColor = Color.Firebrick;
            btnReject.FlatStyle = FlatStyle.Flat;
            btnReject.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReject.ForeColor = Color.White;
            btnReject.Location = new Point(768, 613);
            btnReject.Name = "btnReject";
            btnReject.Size = new Size(190, 45);
            btnReject.TabIndex = 6;
            btnReject.Text = "Reject Application";
            btnReject.UseVisualStyleBackColor = false;
            btnReject.Click += btnReject_Click;
            // 
            // btnViewDetails
            // 
            btnViewDetails.BackColor = Color.Gainsboro;
            btnViewDetails.FlatStyle = FlatStyle.Flat;
            btnViewDetails.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewDetails.ForeColor = Color.Black;
            btnViewDetails.Location = new Point(978, 613);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(160, 45);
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
            btnAdminMenu.TabIndex = 8;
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
            pnlAdminSidebar.Controls.Add(btnSidebarApplications);
            pnlAdminSidebar.Controls.Add(btnSidebarBrowsePets);
            pnlAdminSidebar.Controls.Add(btnSidebarManagePets);
            pnlAdminSidebar.Controls.Add(btnSidebarDashboard);
            pnlAdminSidebar.Controls.Add(btnCloseSidebar);
            pnlAdminSidebar.Location = new Point(0, 0);
            pnlAdminSidebar.Name = "pnlAdminSidebar";
            pnlAdminSidebar.Size = new Size(275, 703);
            pnlAdminSidebar.TabIndex = 12;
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
            // btnSidebarApplications
            // 
            btnSidebarApplications.BackColor = Color.MediumPurple;
            btnSidebarApplications.FlatStyle = FlatStyle.Flat;
            btnSidebarApplications.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSidebarApplications.ForeColor = Color.White;
            btnSidebarApplications.Location = new Point(20, 345);
            btnSidebarApplications.Name = "btnSidebarApplications";
            btnSidebarApplications.Size = new Size(233, 60);
            btnSidebarApplications.TabIndex = 4;
            btnSidebarApplications.Text = "Manage Adoption Applications";
            btnSidebarApplications.TextAlign = ContentAlignment.MiddleLeft;
            btnSidebarApplications.UseVisualStyleBackColor = false;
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
            // lblNoApplications
            // 
            lblNoApplications.AutoSize = true;
            lblNoApplications.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNoApplications.ForeColor = Color.Red;
            lblNoApplications.Location = new Point(430, 173);
            lblNoApplications.Name = "lblNoApplications";
            lblNoApplications.Size = new Size(160, 20);
            lblNoApplications.TabIndex = 13;
            lblNoApplications.Text = "No applications found.";
            lblNoApplications.Visible = false;
            // 
            // ManageApplicationsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1182, 703);
            Controls.Add(lblNoApplications);
            Controls.Add(pnlAdminSidebar);
            Controls.Add(btnAdminMenu);
            Controls.Add(btnViewDetails);
            Controls.Add(btnReject);
            Controls.Add(btnApprove);
            Controls.Add(dgvAdoptionApplications);
            Controls.Add(cmbStatusFilter);
            Controls.Add(lblFilter);
            Controls.Add(lblDescription);
            Controls.Add(lblHeading);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ManageApplicationsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Paw Haven - Manage Applications";
            ((System.ComponentModel.ISupportInitialize)dgvAdoptionApplications).EndInit();
            pnlAdminSidebar.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHeading;
        private Label lblDescription;
        private Label lblFilter;
        private ComboBox cmbStatusFilter;
        private DataGridView dgvAdoptionApplications;
        private Button btnApprove;
        private Button btnReject;
        private Button btnViewDetails;
        private DataGridViewTextBoxColumn colApplicationID;
        private DataGridViewTextBoxColumn colApplicantName;
        private DataGridViewTextBoxColumn colPetID;
        private DataGridViewTextBoxColumn colPetName;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colPhone;
        private DataGridViewTextBoxColumn colStatus;
        private Button btnAdminMenu;
        private Panel pnlAdminSidebar;
        private Button btnSidebarLogout;
        private Label lblSubtitle;
        private Label lblAppName;
        private Button btnSidebarApplications;
        private Button btnSidebarBrowsePets;
        private Button btnSidebarManagePets;
        private Button btnSidebarDashboard;
        private Button btnCloseSidebar;
        private Label lblNoApplications;
    }
}