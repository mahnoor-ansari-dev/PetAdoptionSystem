namespace PetAdoptionSystem
{
    partial class ViewPetDetailsForm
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
            pnlPetImage = new Panel();
            lblPetName = new Label();
            picPet = new PictureBox();
            pnlPetInformation = new Panel();
            lblAdoptionStatusValue = new Label();
            lblAdoptionStatusTitle = new Label();
            lblPersonalityValue = new Label();
            lblPersonalityTitle = new Label();
            lblGenderValue = new Label();
            lblGenderTitle = new Label();
            lblAgeValue = new Label();
            lblAgeTitle = new Label();
            lblBreedValue = new Label();
            lblBreedTitle = new Label();
            lblSpeciesValue = new Label();
            lblSpeciesTitle = new Label();
            lblPetNameValue = new Label();
            lblPetNameTitle = new Label();
            lblPetIDValue = new Label();
            lblPetIDTitle = new Label();
            lblInformationTitle = new Label();
            lblPageTitle = new Label();
            btnBacktoBrowsing = new Button();
            pnlPetImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPet).BeginInit();
            pnlPetInformation.SuspendLayout();
            SuspendLayout();
            // 
            // pnlPetImage
            // 
            pnlPetImage.BackColor = Color.WhiteSmoke;
            pnlPetImage.BorderStyle = BorderStyle.FixedSingle;
            pnlPetImage.Controls.Add(lblPetName);
            pnlPetImage.Controls.Add(picPet);
            pnlPetImage.Location = new Point(50, 100);
            pnlPetImage.Name = "pnlPetImage";
            pnlPetImage.Size = new Size(400, 500);
            pnlPetImage.TabIndex = 0;
            // 
            // lblPetName
            // 
            lblPetName.AutoSize = true;
            lblPetName.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPetName.ForeColor = Color.Indigo;
            lblPetName.Location = new Point(110, 405);
            lblPetName.Name = "lblPetName";
            lblPetName.Size = new Size(165, 41);
            lblPetName.TabIndex = 1;
            lblPetName.Text = "Meet Bob!";
            lblPetName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picPet
            // 
            picPet.BackColor = Color.White;
            picPet.BorderStyle = BorderStyle.FixedSingle;
            picPet.Location = new Point(24, 30);
            picPet.Name = "picPet";
            picPet.Size = new Size(350, 350);
            picPet.SizeMode = PictureBoxSizeMode.Zoom;
            picPet.TabIndex = 0;
            picPet.TabStop = false;
            // 
            // pnlPetInformation
            // 
            pnlPetInformation.BorderStyle = BorderStyle.FixedSingle;
            pnlPetInformation.Controls.Add(lblAdoptionStatusValue);
            pnlPetInformation.Controls.Add(lblAdoptionStatusTitle);
            pnlPetInformation.Controls.Add(lblPersonalityValue);
            pnlPetInformation.Controls.Add(lblPersonalityTitle);
            pnlPetInformation.Controls.Add(lblGenderValue);
            pnlPetInformation.Controls.Add(lblGenderTitle);
            pnlPetInformation.Controls.Add(lblAgeValue);
            pnlPetInformation.Controls.Add(lblAgeTitle);
            pnlPetInformation.Controls.Add(lblBreedValue);
            pnlPetInformation.Controls.Add(lblBreedTitle);
            pnlPetInformation.Controls.Add(lblSpeciesValue);
            pnlPetInformation.Controls.Add(lblSpeciesTitle);
            pnlPetInformation.Controls.Add(lblPetNameValue);
            pnlPetInformation.Controls.Add(lblPetNameTitle);
            pnlPetInformation.Controls.Add(lblPetIDValue);
            pnlPetInformation.Controls.Add(lblPetIDTitle);
            pnlPetInformation.Controls.Add(lblInformationTitle);
            pnlPetInformation.Location = new Point(480, 77);
            pnlPetInformation.Name = "pnlPetInformation";
            pnlPetInformation.Size = new Size(650, 550);
            pnlPetInformation.TabIndex = 1;
            // 
            // lblAdoptionStatusValue
            // 
            lblAdoptionStatusValue.AutoSize = true;
            lblAdoptionStatusValue.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAdoptionStatusValue.ForeColor = Color.Green;
            lblAdoptionStatusValue.Location = new Point(180, 480);
            lblAdoptionStatusValue.Name = "lblAdoptionStatusValue";
            lblAdoptionStatusValue.Size = new Size(83, 25);
            lblAdoptionStatusValue.TabIndex = 16;
            lblAdoptionStatusValue.Text = "Available";
            // 
            // lblAdoptionStatusTitle
            // 
            lblAdoptionStatusTitle.AutoSize = true;
            lblAdoptionStatusTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAdoptionStatusTitle.ForeColor = Color.Indigo;
            lblAdoptionStatusTitle.Location = new Point(30, 480);
            lblAdoptionStatusTitle.Name = "lblAdoptionStatusTitle";
            lblAdoptionStatusTitle.Size = new Size(155, 25);
            lblAdoptionStatusTitle.TabIndex = 15;
            lblAdoptionStatusTitle.Text = "Adoption Status:";
            // 
            // lblPersonalityValue
            // 
            lblPersonalityValue.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPersonalityValue.ForeColor = Color.Black;
            lblPersonalityValue.Location = new Point(30, 415);
            lblPersonalityValue.Name = "lblPersonalityValue";
            lblPersonalityValue.Size = new Size(570, 55);
            lblPersonalityValue.TabIndex = 14;
            lblPersonalityValue.Text = "Friendly and playful. Loves playing outdoors and enjoys spending time with people.";
            // 
            // lblPersonalityTitle
            // 
            lblPersonalityTitle.AutoSize = true;
            lblPersonalityTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPersonalityTitle.ForeColor = Color.Indigo;
            lblPersonalityTitle.Location = new Point(30, 385);
            lblPersonalityTitle.Name = "lblPersonalityTitle";
            lblPersonalityTitle.Size = new Size(226, 25);
            lblPersonalityTitle.TabIndex = 13;
            lblPersonalityTitle.Text = "Personality / Description:";
            // 
            // lblGenderValue
            // 
            lblGenderValue.AutoSize = true;
            lblGenderValue.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGenderValue.ForeColor = Color.Black;
            lblGenderValue.Location = new Point(180, 335);
            lblGenderValue.Name = "lblGenderValue";
            lblGenderValue.Size = new Size(50, 25);
            lblGenderValue.TabIndex = 12;
            lblGenderValue.Text = "Male";
            // 
            // lblGenderTitle
            // 
            lblGenderTitle.AutoSize = true;
            lblGenderTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGenderTitle.ForeColor = Color.Indigo;
            lblGenderTitle.Location = new Point(30, 335);
            lblGenderTitle.Name = "lblGenderTitle";
            lblGenderTitle.Size = new Size(80, 25);
            lblGenderTitle.TabIndex = 11;
            lblGenderTitle.Text = "Gender:";
            // 
            // lblAgeValue
            // 
            lblAgeValue.AutoSize = true;
            lblAgeValue.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAgeValue.ForeColor = Color.Black;
            lblAgeValue.Location = new Point(180, 285);
            lblAgeValue.Name = "lblAgeValue";
            lblAgeValue.Size = new Size(67, 25);
            lblAgeValue.TabIndex = 10;
            lblAgeValue.Text = "2 Years";
            // 
            // lblAgeTitle
            // 
            lblAgeTitle.AutoSize = true;
            lblAgeTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAgeTitle.ForeColor = Color.Indigo;
            lblAgeTitle.Location = new Point(30, 285);
            lblAgeTitle.Name = "lblAgeTitle";
            lblAgeTitle.Size = new Size(51, 25);
            lblAgeTitle.TabIndex = 9;
            lblAgeTitle.Text = "Age:";
            // 
            // lblBreedValue
            // 
            lblBreedValue.AutoSize = true;
            lblBreedValue.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBreedValue.ForeColor = Color.Black;
            lblBreedValue.Location = new Point(180, 235);
            lblBreedValue.Name = "lblBreedValue";
            lblBreedValue.Size = new Size(142, 25);
            lblBreedValue.TabIndex = 8;
            lblBreedValue.Text = "Golden Retriever";
            // 
            // lblBreedTitle
            // 
            lblBreedTitle.AutoSize = true;
            lblBreedTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBreedTitle.ForeColor = Color.Indigo;
            lblBreedTitle.Location = new Point(30, 235);
            lblBreedTitle.Name = "lblBreedTitle";
            lblBreedTitle.Size = new Size(67, 25);
            lblBreedTitle.TabIndex = 7;
            lblBreedTitle.Text = "Breed:";
            // 
            // lblSpeciesValue
            // 
            lblSpeciesValue.AutoSize = true;
            lblSpeciesValue.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSpeciesValue.ForeColor = Color.Black;
            lblSpeciesValue.Location = new Point(180, 185);
            lblSpeciesValue.Name = "lblSpeciesValue";
            lblSpeciesValue.Size = new Size(47, 25);
            lblSpeciesValue.TabIndex = 6;
            lblSpeciesValue.Text = "Dog";
            // 
            // lblSpeciesTitle
            // 
            lblSpeciesTitle.AutoSize = true;
            lblSpeciesTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSpeciesTitle.ForeColor = Color.Indigo;
            lblSpeciesTitle.Location = new Point(30, 185);
            lblSpeciesTitle.Name = "lblSpeciesTitle";
            lblSpeciesTitle.Size = new Size(80, 25);
            lblSpeciesTitle.TabIndex = 5;
            lblSpeciesTitle.Text = "Species:";
            // 
            // lblPetNameValue
            // 
            lblPetNameValue.AutoSize = true;
            lblPetNameValue.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPetNameValue.ForeColor = Color.Black;
            lblPetNameValue.Location = new Point(180, 135);
            lblPetNameValue.Name = "lblPetNameValue";
            lblPetNameValue.Size = new Size(44, 25);
            lblPetNameValue.TabIndex = 4;
            lblPetNameValue.Text = "Bob";
            // 
            // lblPetNameTitle
            // 
            lblPetNameTitle.AutoSize = true;
            lblPetNameTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPetNameTitle.ForeColor = Color.Indigo;
            lblPetNameTitle.Location = new Point(30, 135);
            lblPetNameTitle.Name = "lblPetNameTitle";
            lblPetNameTitle.Size = new Size(99, 25);
            lblPetNameTitle.TabIndex = 3;
            lblPetNameTitle.Text = "Pet Name:";
            // 
            // lblPetIDValue
            // 
            lblPetIDValue.AutoSize = true;
            lblPetIDValue.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPetIDValue.ForeColor = Color.Black;
            lblPetIDValue.Location = new Point(180, 85);
            lblPetIDValue.Name = "lblPetIDValue";
            lblPetIDValue.Size = new Size(52, 25);
            lblPetIDValue.TabIndex = 2;
            lblPetIDValue.Text = "P001";
            // 
            // lblPetIDTitle
            // 
            lblPetIDTitle.AutoSize = true;
            lblPetIDTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPetIDTitle.ForeColor = Color.Indigo;
            lblPetIDTitle.Location = new Point(30, 85);
            lblPetIDTitle.Name = "lblPetIDTitle";
            lblPetIDTitle.Size = new Size(68, 25);
            lblPetIDTitle.TabIndex = 1;
            lblPetIDTitle.Text = "Pet ID:";
            // 
            // lblInformationTitle
            // 
            lblInformationTitle.AutoSize = true;
            lblInformationTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInformationTitle.ForeColor = Color.Indigo;
            lblInformationTitle.Location = new Point(30, 25);
            lblInformationTitle.Name = "lblInformationTitle";
            lblInformationTitle.Size = new Size(241, 41);
            lblInformationTitle.TabIndex = 0;
            lblInformationTitle.Text = "Pet Information";
            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPageTitle.ForeColor = Color.Indigo;
            lblPageTitle.Location = new Point(50, 30);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(207, 50);
            lblPageTitle.TabIndex = 2;
            lblPageTitle.Text = "Pet Details";
            // 
            // btnBacktoBrowsing
            // 
            btnBacktoBrowsing.BackColor = Color.Indigo;
            btnBacktoBrowsing.Cursor = Cursors.Hand;
            btnBacktoBrowsing.FlatAppearance.BorderSize = 0;
            btnBacktoBrowsing.FlatStyle = FlatStyle.Flat;
            btnBacktoBrowsing.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBacktoBrowsing.ForeColor = Color.White;
            btnBacktoBrowsing.Location = new Point(12, 645);
            btnBacktoBrowsing.Name = "btnBacktoBrowsing";
            btnBacktoBrowsing.Size = new Size(200, 45);
            btnBacktoBrowsing.TabIndex = 3;
            btnBacktoBrowsing.Text = "← Back to Browse Pets";
            btnBacktoBrowsing.UseVisualStyleBackColor = false;
            btnBacktoBrowsing.Click += btnBacktoBrowsing_Click;
            // 
            // ViewPetDetailsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1182, 703);
            Controls.Add(btnBacktoBrowsing);
            Controls.Add(lblPageTitle);
            Controls.Add(pnlPetInformation);
            Controls.Add(pnlPetImage);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ViewPetDetailsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Paw Haven - Pet Details";
            pnlPetImage.ResumeLayout(false);
            pnlPetImage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picPet).EndInit();
            pnlPetInformation.ResumeLayout(false);
            pnlPetInformation.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlPetImage;
        private Panel pnlPetInformation;
        private PictureBox picPet;
        private Label lblPetName;
        private Label lblPageTitle;
        private Label lblPetIDTitle;
        private Label lblInformationTitle;
        private Label lblPetNameValue;
        private Label lblPetNameTitle;
        private Label lblPetIDValue;
        private Label lblBreedValue;
        private Label lblBreedTitle;
        private Label lblSpeciesValue;
        private Label lblSpeciesTitle;
        private Label lblGenderValue;
        private Label lblGenderTitle;
        private Label lblAgeValue;
        private Label lblAgeTitle;
        private Label lblPersonalityValue;
        private Label lblPersonalityTitle;
        private Label lblAdoptionStatusValue;
        private Label lblAdoptionStatusTitle;
        private Button btnBacktoBrowsing;
    }
}