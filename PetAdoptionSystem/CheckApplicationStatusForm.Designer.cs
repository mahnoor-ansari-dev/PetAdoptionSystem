namespace PetAdoptionSystem
{
    partial class CheckApplicationStatusForm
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
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlStatusChecker = new Panel();
            btnCheckStatus = new Button();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txtApplicationID = new TextBox();
            lblApplicationID = new Label();
            pnlStatusResult = new Panel();
            lblResultStatus = new Label();
            lblAppNameStatus = new Label();
            btnBack = new Button();
            pnlStatusChecker.SuspendLayout();
            pnlStatusResult.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Indigo;
            lblTitle.Location = new Point(12, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(602, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Check Your Adoption Application";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.Gray;
            lblSubtitle.Location = new Point(21, 67);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(475, 25);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Find out the latest status of your pet adoption application.\n";
            // 
            // pnlStatusChecker
            // 
            pnlStatusChecker.BackColor = Color.White;
            pnlStatusChecker.Controls.Add(btnCheckStatus);
            pnlStatusChecker.Controls.Add(txtEmail);
            pnlStatusChecker.Controls.Add(lblEmail);
            pnlStatusChecker.Controls.Add(txtApplicationID);
            pnlStatusChecker.Controls.Add(lblApplicationID);
            pnlStatusChecker.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            pnlStatusChecker.ForeColor = Color.Indigo;
            pnlStatusChecker.Location = new Point(12, 123);
            pnlStatusChecker.Name = "pnlStatusChecker";
            pnlStatusChecker.Size = new Size(563, 420);
            pnlStatusChecker.TabIndex = 2;
            // 
            // btnCheckStatus
            // 
            btnCheckStatus.BackColor = Color.Pink;
            btnCheckStatus.Cursor = Cursors.Hand;
            btnCheckStatus.FlatAppearance.BorderSize = 0;
            btnCheckStatus.FlatStyle = FlatStyle.Flat;
            btnCheckStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCheckStatus.ForeColor = Color.Indigo;
            btnCheckStatus.Location = new Point(113, 345);
            btnCheckStatus.Name = "btnCheckStatus";
            btnCheckStatus.Size = new Size(292, 48);
            btnCheckStatus.TabIndex = 4;
            btnCheckStatus.Text = "Check Application Status";
            btnCheckStatus.UseVisualStyleBackColor = false;
            btnCheckStatus.Click += btnCheckStatus_Click;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(53, 239);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(431, 34);
            txtEmail.TabIndex = 3;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(21, 188);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(344, 25);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email Address Used During Application";
            // 
            // txtApplicationID
            // 
            txtApplicationID.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtApplicationID.Location = new Point(53, 107);
            txtApplicationID.Name = "txtApplicationID";
            txtApplicationID.Size = new Size(431, 34);
            txtApplicationID.TabIndex = 1;
            // 
            // lblApplicationID
            // 
            lblApplicationID.AutoSize = true;
            lblApplicationID.Location = new Point(21, 57);
            lblApplicationID.Name = "lblApplicationID";
            lblApplicationID.Size = new Size(134, 25);
            lblApplicationID.TabIndex = 0;
            lblApplicationID.Text = "Application ID";
            // 
            // pnlStatusResult
            // 
            pnlStatusResult.BackColor = Color.WhiteSmoke;
            pnlStatusResult.Controls.Add(lblResultStatus);
            pnlStatusResult.Controls.Add(lblAppNameStatus);
            pnlStatusResult.Location = new Point(590, 174);
            pnlStatusResult.Name = "pnlStatusResult";
            pnlStatusResult.Size = new Size(550, 336);
            pnlStatusResult.TabIndex = 3;
            // 
            // lblResultStatus
            // 
            lblResultStatus.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResultStatus.Location = new Point(41, 100);
            lblResultStatus.Name = "lblResultStatus";
            lblResultStatus.Size = new Size(474, 199);
            lblResultStatus.TabIndex = 1;
            lblResultStatus.Text = "label1";
            // 
            // lblAppNameStatus
            // 
            lblAppNameStatus.AutoSize = true;
            lblAppNameStatus.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAppNameStatus.ForeColor = Color.Indigo;
            lblAppNameStatus.Location = new Point(41, 33);
            lblAppNameStatus.Name = "lblAppNameStatus";
            lblAppNameStatus.Size = new Size(165, 41);
            lblAppNameStatus.TabIndex = 0;
            lblAppNameStatus.Text = "Hey there!\n";
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Indigo;
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(33, 626);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(200, 45);
            btnBack.TabIndex = 4;
            btnBack.Text = "← Back to Browse Pets";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // CheckApplicationStatusForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1182, 703);
            Controls.Add(btnBack);
            Controls.Add(pnlStatusResult);
            Controls.Add(pnlStatusChecker);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "CheckApplicationStatusForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Paw Haven - Check Application Status\n";
            pnlStatusChecker.ResumeLayout(false);
            pnlStatusChecker.PerformLayout();
            pnlStatusResult.ResumeLayout(false);
            pnlStatusResult.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlStatusChecker;
        private Label lblApplicationID;
        private Button btnCheckStatus;
        private TextBox txtEmail;
        private Label lblEmail;
        private TextBox txtApplicationID;
        private Panel pnlStatusResult;
        private Label lblAppNameStatus;
        private Label lblResultStatus;
        private Button btnBack;
    }
}