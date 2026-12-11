namespace PetAdoptionSystem
{
    partial class AddEditPetForm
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
            lblPetName = new Label();
            txtPetName = new TextBox();
            lblSpecies = new Label();
            cmbSpecies = new ComboBox();
            lblBreed = new Label();
            txtBreed = new TextBox();
            lblAge = new Label();
            numAge = new NumericUpDown();
            lblGender = new Label();
            cmbGender = new ComboBox();
            lblAdoptionStatus = new Label();
            cmbAdoptionStatus = new ComboBox();
            btnSavePet = new Button();
            btnClearForm = new Button();
            lblPersonality = new Label();
            txtPersonality = new TextBox();
            lblPetID = new Label();
            txtPetID = new TextBox();
            lblPetPhoto = new Label();
            picPetImage = new PictureBox();
            btnBrowseImage = new Button();
            btnRemoveImage = new Button();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)numAge).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPetImage).BeginInit();
            SuspendLayout();
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeading.ForeColor = Color.Indigo;
            lblHeading.Location = new Point(40, 30);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(298, 50);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "Pet Information";
            lblHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 10F);
            lblDescription.ForeColor = Color.DimGray;
            lblDescription.Location = new Point(40, 80);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(421, 23);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Enter the details below to add or update a pet record.";
            lblDescription.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPetName
            // 
            lblPetName.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPetName.ForeColor = Color.Black;
            lblPetName.Location = new Point(520, 150);
            lblPetName.Name = "lblPetName";
            lblPetName.Size = new Size(100, 30);
            lblPetName.TabIndex = 2;
            lblPetName.Text = "Pet Name:";
            lblPetName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPetName
            // 
            txtPetName.Font = new Font("Segoe UI", 10F);
            txtPetName.Location = new Point(630, 150);
            txtPetName.Name = "txtPetName";
            txtPetName.Size = new Size(300, 30);
            txtPetName.TabIndex = 3;
            // 
            // lblSpecies
            // 
            lblSpecies.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSpecies.ForeColor = Color.Black;
            lblSpecies.Location = new Point(40, 204);
            lblSpecies.Name = "lblSpecies";
            lblSpecies.Size = new Size(100, 30);
            lblSpecies.TabIndex = 4;
            lblSpecies.Text = "Species:";
            lblSpecies.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbSpecies
            // 
            cmbSpecies.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSpecies.Font = new Font("Segoe UI", 10F);
            cmbSpecies.FormattingEnabled = true;
            cmbSpecies.Items.AddRange(new object[] { "Dog", "Cat", "Bird", "Rabbit", "Other" });
            cmbSpecies.Location = new Point(180, 205);
            cmbSpecies.Name = "cmbSpecies";
            cmbSpecies.Size = new Size(300, 31);
            cmbSpecies.TabIndex = 5;
            // 
            // lblBreed
            // 
            lblBreed.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBreed.ForeColor = Color.Black;
            lblBreed.Location = new Point(520, 204);
            lblBreed.Name = "lblBreed";
            lblBreed.Size = new Size(100, 30);
            lblBreed.TabIndex = 6;
            lblBreed.Text = "Breed:";
            lblBreed.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtBreed
            // 
            txtBreed.Font = new Font("Segoe UI", 10F);
            txtBreed.Location = new Point(630, 205);
            txtBreed.Name = "txtBreed";
            txtBreed.Size = new Size(300, 30);
            txtBreed.TabIndex = 7;
            // 
            // lblAge
            // 
            lblAge.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAge.ForeColor = Color.Black;
            lblAge.Location = new Point(40, 265);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(100, 30);
            lblAge.TabIndex = 8;
            lblAge.Text = "Age (Years):";
            lblAge.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // numAge
            // 
            numAge.Location = new Point(180, 265);
            numAge.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            numAge.Name = "numAge";
            numAge.Size = new Size(130, 27);
            numAge.TabIndex = 9;
            numAge.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblGender
            // 
            lblGender.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGender.ForeColor = Color.Black;
            lblGender.Location = new Point(520, 262);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(100, 30);
            lblGender.TabIndex = 10;
            lblGender.Text = "Gender:";
            lblGender.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbGender
            // 
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.Font = new Font("Segoe UI", 10F);
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Male", "Female", "Unknown" });
            cmbGender.Location = new Point(630, 261);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(300, 31);
            cmbGender.TabIndex = 11;
            // 
            // lblAdoptionStatus
            // 
            lblAdoptionStatus.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAdoptionStatus.ForeColor = Color.Black;
            lblAdoptionStatus.Location = new Point(40, 324);
            lblAdoptionStatus.Name = "lblAdoptionStatus";
            lblAdoptionStatus.Size = new Size(110, 51);
            lblAdoptionStatus.TabIndex = 12;
            lblAdoptionStatus.Text = "Adoption Status:";
            lblAdoptionStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbAdoptionStatus
            // 
            cmbAdoptionStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAdoptionStatus.Font = new Font("Segoe UI", 10F);
            cmbAdoptionStatus.FormattingEnabled = true;
            cmbAdoptionStatus.Items.AddRange(new object[] { "Available", "Pending", "Adopted" });
            cmbAdoptionStatus.Location = new Point(180, 323);
            cmbAdoptionStatus.Name = "cmbAdoptionStatus";
            cmbAdoptionStatus.Size = new Size(300, 31);
            cmbAdoptionStatus.TabIndex = 13;
            // 
            // btnSavePet
            // 
            btnSavePet.BackColor = Color.Indigo;
            btnSavePet.FlatStyle = FlatStyle.Flat;
            btnSavePet.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSavePet.ForeColor = Color.White;
            btnSavePet.Location = new Point(814, 630);
            btnSavePet.Name = "btnSavePet";
            btnSavePet.Size = new Size(160, 45);
            btnSavePet.TabIndex = 16;
            btnSavePet.Text = "Save Pet";
            btnSavePet.UseVisualStyleBackColor = false;
            btnSavePet.Click += btnSavePet_Click;
            // 
            // btnClearForm
            // 
            btnClearForm.BackColor = Color.Gainsboro;
            btnClearForm.FlatStyle = FlatStyle.Flat;
            btnClearForm.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClearForm.ForeColor = Color.Black;
            btnClearForm.Location = new Point(980, 630);
            btnClearForm.Name = "btnClearForm";
            btnClearForm.Size = new Size(140, 45);
            btnClearForm.TabIndex = 17;
            btnClearForm.Text = "Clear Form";
            btnClearForm.UseVisualStyleBackColor = false;
            btnClearForm.Click += btnClearForm_Click;
            // 
            // lblPersonality
            // 
            lblPersonality.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPersonality.ForeColor = Color.Black;
            lblPersonality.Location = new Point(40, 401);
            lblPersonality.Name = "lblPersonality";
            lblPersonality.Size = new Size(209, 30);
            lblPersonality.TabIndex = 18;
            lblPersonality.Text = "Personality/Description:";
            lblPersonality.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPersonality
            // 
            txtPersonality.Font = new Font("Segoe UI", 10F);
            txtPersonality.Location = new Point(40, 437);
            txtPersonality.Multiline = true;
            txtPersonality.Name = "txtPersonality";
            txtPersonality.ScrollBars = ScrollBars.Vertical;
            txtPersonality.Size = new Size(400, 100);
            txtPersonality.TabIndex = 20;
            // 
            // lblPetID
            // 
            lblPetID.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPetID.ForeColor = Color.Black;
            lblPetID.Location = new Point(40, 150);
            lblPetID.Name = "lblPetID";
            lblPetID.Size = new Size(100, 30);
            lblPetID.TabIndex = 21;
            lblPetID.Text = "Pet ID:";
            lblPetID.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPetID
            // 
            txtPetID.Font = new Font("Segoe UI", 10F);
            txtPetID.Location = new Point(180, 150);
            txtPetID.Name = "txtPetID";
            txtPetID.ReadOnly = true;
            txtPetID.Size = new Size(300, 30);
            txtPetID.TabIndex = 23;
            // 
            // lblPetPhoto
            // 
            lblPetPhoto.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPetPhoto.ForeColor = Color.Black;
            lblPetPhoto.Location = new Point(520, 324);
            lblPetPhoto.Name = "lblPetPhoto";
            lblPetPhoto.Size = new Size(149, 30);
            lblPetPhoto.TabIndex = 24;
            lblPetPhoto.Text = "Pet Photograph:";
            lblPetPhoto.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // picPetImage
            // 
            picPetImage.BorderStyle = BorderStyle.FixedSingle;
            picPetImage.Location = new Point(710, 323);
            picPetImage.Name = "picPetImage";
            picPetImage.Size = new Size(220, 180);
            picPetImage.SizeMode = PictureBoxSizeMode.Zoom;
            picPetImage.TabIndex = 25;
            picPetImage.TabStop = false;
            // 
            // btnBrowseImage
            // 
            btnBrowseImage.BackColor = Color.Indigo;
            btnBrowseImage.FlatStyle = FlatStyle.Flat;
            btnBrowseImage.Font = new Font("Segoe UI", 7F, FontStyle.Bold);
            btnBrowseImage.ForeColor = Color.White;
            btnBrowseImage.Location = new Point(716, 509);
            btnBrowseImage.Name = "btnBrowseImage";
            btnBrowseImage.Size = new Size(102, 38);
            btnBrowseImage.TabIndex = 26;
            btnBrowseImage.Text = "Browse Image";
            btnBrowseImage.UseVisualStyleBackColor = false;
            btnBrowseImage.Click += btnBrowseImage_Click;
            // 
            // btnRemoveImage
            // 
            btnRemoveImage.BackColor = Color.IndianRed;
            btnRemoveImage.FlatStyle = FlatStyle.Flat;
            btnRemoveImage.Font = new Font("Segoe UI", 7F, FontStyle.Bold);
            btnRemoveImage.ForeColor = Color.White;
            btnRemoveImage.Location = new Point(823, 509);
            btnRemoveImage.Name = "btnRemoveImage";
            btnRemoveImage.Size = new Size(102, 38);
            btnRemoveImage.TabIndex = 27;
            btnRemoveImage.Text = "Remove Image";
            btnRemoveImage.UseVisualStyleBackColor = false;
            btnRemoveImage.Click += btnRemoveImage_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Indigo;
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(21, 630);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(138, 45);
            btnBack.TabIndex = 28;
            btnBack.Text = "← Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // AddEditPetForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1182, 703);
            Controls.Add(btnBack);
            Controls.Add(btnRemoveImage);
            Controls.Add(btnBrowseImage);
            Controls.Add(picPetImage);
            Controls.Add(lblPetPhoto);
            Controls.Add(txtPetID);
            Controls.Add(lblPetID);
            Controls.Add(txtPersonality);
            Controls.Add(lblPersonality);
            Controls.Add(btnClearForm);
            Controls.Add(btnSavePet);
            Controls.Add(cmbAdoptionStatus);
            Controls.Add(lblAdoptionStatus);
            Controls.Add(cmbGender);
            Controls.Add(lblGender);
            Controls.Add(numAge);
            Controls.Add(lblAge);
            Controls.Add(txtBreed);
            Controls.Add(lblBreed);
            Controls.Add(cmbSpecies);
            Controls.Add(lblSpecies);
            Controls.Add(txtPetName);
            Controls.Add(lblPetName);
            Controls.Add(lblDescription);
            Controls.Add(lblHeading);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AddEditPetForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Paw Haven - Add or Edit Pet";
            ((System.ComponentModel.ISupportInitialize)numAge).EndInit();
            ((System.ComponentModel.ISupportInitialize)picPetImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHeading;
        private Label lblDescription;
        private Label lblPetName;
        private TextBox txtPetName;
        private Label lblSpecies;
        private ComboBox cmbSpecies;
        private Label lblBreed;
        private TextBox txtBreed;
        private Label lblAge;
        private NumericUpDown numAge;
        private Label lblGender;
        private ComboBox cmbGender;
        private Label lblAdoptionStatus;
        private ComboBox cmbAdoptionStatus;
        private Button btnSavePet;
        private Button btnClearForm;
        private Label lblPersonality;
        private TextBox txtPersonality;
        private Label lblPetID;
        private TextBox txtPetID;
        private Label lblPetPhoto;
        private PictureBox picPetImage;
        private Button btnBrowseImage;
        private Button btnRemoveImage;
        private Button btnBack;
    }
}