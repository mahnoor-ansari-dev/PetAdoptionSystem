namespace PetAdoptionSystem
{
    partial class AdoptionApplicationForm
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
            lblPetSection = new Label();
            lblPetName = new Label();
            txtPetName = new TextBox();
            lblSpecies = new Label();
            txtSpecies = new TextBox();
            lblApplicantSection = new Label();
            lblFullName = new Label();
            txtApplicantFullName = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            btnSubmitApplication = new Button();
            btnClearForm = new Button();
            lblReason = new Label();
            txtReasonToAdopt = new TextBox();
            btnBack = new Button();
            lblPetID = new Label();
            textPetID = new TextBox();
            txtApplicationID = new TextBox();
            lblApplicationID = new Label();
            SuspendLayout();
            // 
            // lblHeading
            // 
            lblHeading.BackColor = Color.White;
            lblHeading.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeading.ForeColor = Color.Indigo;
            lblHeading.Location = new Point(40, 24);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(500, 45);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "Adoption Application";
            lblHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDescription
            // 
            lblDescription.BackColor = Color.White;
            lblDescription.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescription.ForeColor = Color.DimGray;
            lblDescription.Location = new Point(40, 74);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(500, 30);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Complete the form below to begin your pet adoption journey.";
            lblDescription.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPetSection
            // 
            lblPetSection.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPetSection.ForeColor = Color.Indigo;
            lblPetSection.Location = new Point(40, 200);
            lblPetSection.Name = "lblPetSection";
            lblPetSection.Size = new Size(220, 30);
            lblPetSection.TabIndex = 2;
            lblPetSection.Text = "Pet Information";
            lblPetSection.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPetName
            // 
            lblPetName.AutoSize = true;
            lblPetName.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPetName.ForeColor = Color.Black;
            lblPetName.Location = new Point(440, 252);
            lblPetName.Name = "lblPetName";
            lblPetName.Size = new Size(85, 23);
            lblPetName.TabIndex = 3;
            lblPetName.Text = "Pet Name";
            lblPetName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPetName
            // 
            txtPetName.BackColor = Color.White;
            txtPetName.Location = new Point(550, 245);
            txtPetName.Name = "txtPetName";
            txtPetName.ReadOnly = true;
            txtPetName.Size = new Size(125, 30);
            txtPetName.TabIndex = 4;
            // 
            // lblSpecies
            // 
            lblSpecies.AutoSize = true;
            lblSpecies.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSpecies.ForeColor = Color.Black;
            lblSpecies.Location = new Point(850, 252);
            lblSpecies.Name = "lblSpecies";
            lblSpecies.Size = new Size(66, 23);
            lblSpecies.TabIndex = 5;
            lblSpecies.Text = "Species";
            lblSpecies.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtSpecies
            // 
            txtSpecies.BackColor = Color.White;
            txtSpecies.Location = new Point(950, 245);
            txtSpecies.Name = "txtSpecies";
            txtSpecies.ReadOnly = true;
            txtSpecies.Size = new Size(125, 30);
            txtSpecies.TabIndex = 6;
            // 
            // lblApplicantSection
            // 
            lblApplicantSection.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblApplicantSection.ForeColor = Color.Indigo;
            lblApplicantSection.Location = new Point(40, 300);
            lblApplicantSection.Name = "lblApplicantSection";
            lblApplicantSection.Size = new Size(400, 30);
            lblApplicantSection.TabIndex = 7;
            lblApplicantSection.Text = "Applicant Information";
            lblApplicantSection.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFullName.ForeColor = Color.Black;
            lblFullName.Location = new Point(40, 345);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(87, 23);
            lblFullName.TabIndex = 8;
            lblFullName.Text = "Full Name";
            lblFullName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtApplicantFullName
            // 
            txtApplicantFullName.BackColor = Color.White;
            txtApplicantFullName.Location = new Point(149, 345);
            txtApplicantFullName.Name = "txtApplicantFullName";
            txtApplicantFullName.Size = new Size(300, 30);
            txtApplicantFullName.TabIndex = 9;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmail.ForeColor = Color.Black;
            lblEmail.Location = new Point(500, 345);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(116, 23);
            lblEmail.TabIndex = 10;
            lblEmail.Text = "Email Address";
            lblEmail.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.White;
            txtEmail.Location = new Point(630, 345);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(350, 30);
            txtEmail.TabIndex = 11;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPhone.ForeColor = Color.Black;
            lblPhone.Location = new Point(40, 390);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(127, 23);
            lblPhone.TabIndex = 12;
            lblPhone.Text = "Phone Number";
            lblPhone.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPhone
            // 
            txtPhone.BackColor = Color.White;
            txtPhone.Location = new Point(180, 390);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(125, 30);
            txtPhone.TabIndex = 13;
            // 
            // lblAddress
            // 
            lblAddress.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAddress.ForeColor = Color.Indigo;
            lblAddress.Location = new Point(40, 445);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(127, 30);
            lblAddress.TabIndex = 14;
            lblAddress.Text = "Address";
            lblAddress.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtAddress
            // 
            txtAddress.BackColor = Color.White;
            txtAddress.Location = new Point(180, 445);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(300, 30);
            txtAddress.TabIndex = 15;
            // 
            // btnSubmitApplication
            // 
            btnSubmitApplication.AutoSize = true;
            btnSubmitApplication.BackColor = Color.Indigo;
            btnSubmitApplication.FlatStyle = FlatStyle.Flat;
            btnSubmitApplication.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSubmitApplication.ForeColor = Color.White;
            btnSubmitApplication.Location = new Point(700, 634);
            btnSubmitApplication.Name = "btnSubmitApplication";
            btnSubmitApplication.Size = new Size(181, 35);
            btnSubmitApplication.TabIndex = 18;
            btnSubmitApplication.Text = "Submit Application";
            btnSubmitApplication.UseVisualStyleBackColor = false;
            btnSubmitApplication.Click += btnSubmitApplication_Click;
            // 
            // btnClearForm
            // 
            btnClearForm.AutoSize = true;
            btnClearForm.BackColor = Color.Gainsboro;
            btnClearForm.FlatStyle = FlatStyle.Flat;
            btnClearForm.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClearForm.ForeColor = Color.Black;
            btnClearForm.Location = new Point(890, 634);
            btnClearForm.Name = "btnClearForm";
            btnClearForm.Size = new Size(181, 35);
            btnClearForm.TabIndex = 19;
            btnClearForm.Text = "Clear Form";
            btnClearForm.UseVisualStyleBackColor = false;
            // 
            // lblReason
            // 
            lblReason.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReason.ForeColor = Color.Indigo;
            lblReason.Location = new Point(40, 500);
            lblReason.Name = "lblReason";
            lblReason.Size = new Size(440, 30);
            lblReason.TabIndex = 16;
            lblReason.Text = "Why would you like to adopt this pet?";
            lblReason.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtReasonToAdopt
            // 
            txtReasonToAdopt.BackColor = Color.White;
            txtReasonToAdopt.Location = new Point(40, 535);
            txtReasonToAdopt.Name = "txtReasonToAdopt";
            txtReasonToAdopt.ScrollBars = ScrollBars.Vertical;
            txtReasonToAdopt.Size = new Size(940, 30);
            txtReasonToAdopt.TabIndex = 17;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Indigo;
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(34, 631);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(200, 40);
            btnBack.TabIndex = 22;
            btnBack.Text = "← Back to Browse Pets";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // lblPetID
            // 
            lblPetID.AutoSize = true;
            lblPetID.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPetID.ForeColor = Color.Black;
            lblPetID.Location = new Point(42, 252);
            lblPetID.Name = "lblPetID";
            lblPetID.Size = new Size(56, 23);
            lblPetID.TabIndex = 20;
            lblPetID.Text = "Pet ID";
            lblPetID.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // textPetID
            // 
            textPetID.BackColor = Color.White;
            textPetID.Location = new Point(109, 245);
            textPetID.Name = "textPetID";
            textPetID.ReadOnly = true;
            textPetID.Size = new Size(125, 30);
            textPetID.TabIndex = 21;
            // 
            // txtApplicationID
            // 
            txtApplicationID.BackColor = Color.White;
            txtApplicationID.Location = new Point(224, 130);
            txtApplicationID.Name = "txtApplicationID";
            txtApplicationID.ReadOnly = true;
            txtApplicationID.Size = new Size(177, 30);
            txtApplicationID.TabIndex = 24;
            // 
            // lblApplicationID
            // 
            lblApplicationID.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblApplicationID.ForeColor = Color.Indigo;
            lblApplicationID.Location = new Point(43, 133);
            lblApplicationID.Name = "lblApplicationID";
            lblApplicationID.Size = new Size(178, 32);
            lblApplicationID.TabIndex = 23;
            lblApplicationID.Text = "Application ID ID";
            lblApplicationID.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // AdoptionApplicationForm
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1182, 703);
            Controls.Add(txtApplicationID);
            Controls.Add(lblApplicationID);
            Controls.Add(btnBack);
            Controls.Add(textPetID);
            Controls.Add(lblPetID);
            Controls.Add(btnClearForm);
            Controls.Add(btnSubmitApplication);
            Controls.Add(txtReasonToAdopt);
            Controls.Add(lblReason);
            Controls.Add(txtAddress);
            Controls.Add(lblAddress);
            Controls.Add(txtPhone);
            Controls.Add(lblPhone);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtApplicantFullName);
            Controls.Add(lblFullName);
            Controls.Add(lblApplicantSection);
            Controls.Add(txtSpecies);
            Controls.Add(lblSpecies);
            Controls.Add(txtPetName);
            Controls.Add(lblPetName);
            Controls.Add(lblPetSection);
            Controls.Add(lblDescription);
            Controls.Add(lblHeading);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AdoptionApplicationForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Paw Haven - Adoption Application";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHeading;
        private Label lblDescription;
        private Label lblPetSection;
        private Label lblPetName;
        private TextBox txtPetName;
        private Label lblSpecies;
        private TextBox txtSpecies;
        private Label lblApplicantSection;
        private Label lblFullName;
        private TextBox txtApplicantFullName;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblAddress;
        private TextBox txtAddress;
        private Button btnSubmitApplication;
        private Button btnClearForm;
        private Label lblReason;
        private TextBox txtReasonToAdopt;
        private Button btnBack;
        private Label lblPetID;
        private TextBox textPetID;
        private TextBox txtApplicationID;
        private Label lblApplicationID;
    }
}