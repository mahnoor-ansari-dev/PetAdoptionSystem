namespace PetAdoptionSystem
{
    partial class WelcomeLoginForm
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
            pnlBranding = new Panel();
            panel1 = new Panel();
            lblDescription = new Label();
            lblWelcome = new Label();
            lblAppName = new Label();
            pnlLogin = new Panel();
            lblFooter = new Label();
            btnContinueVisitor = new Button();
            btnAdminLogin = new Button();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            lblLoginDescription = new Label();
            lblLoginHeading = new Label();
            pnlBranding.SuspendLayout();
            pnlLogin.SuspendLayout();
            SuspendLayout();
            // 
            // pnlBranding
            // 
            pnlBranding.BackColor = Color.Indigo;
            pnlBranding.Controls.Add(panel1);
            pnlBranding.Controls.Add(lblDescription);
            pnlBranding.Controls.Add(lblWelcome);
            pnlBranding.Controls.Add(lblAppName);
            pnlBranding.Location = new Point(0, 0);
            pnlBranding.Name = "pnlBranding";
            pnlBranding.Size = new Size(480, 750);
            pnlBranding.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.BackgroundImage = Properties.Resources.PetAdotpionSystem3;
            panel1.Location = new Point(-8, 444);
            panel1.Name = "panel1";
            panel1.Size = new Size(436, 259);
            panel1.TabIndex = 3;
            // 
            // lblDescription
            // 
            lblDescription.BackColor = Color.Transparent;
            lblDescription.Font = new Font("Segoe UI", 12F);
            lblDescription.ForeColor = Color.White;
            lblDescription.Location = new Point(40, 325);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(400, 55);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "Every pet deserves a loving home.";
            lblDescription.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblWelcome
            // 
            lblWelcome.Font = new Font("Segoe UI", 19.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.Location = new Point(35, 265);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(410, 45);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "Welcome to Paw Haven";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAppName
            // 
            lblAppName.Font = new Font("Segoe UI", 30F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAppName.ForeColor = Color.White;
            lblAppName.Location = new Point(45, 160);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(390, 65);
            lblAppName.TabIndex = 0;
            lblAppName.Text = "PAW HAVEN";
            lblAppName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlLogin
            // 
            pnlLogin.BackColor = Color.Silver;
            pnlLogin.BorderStyle = BorderStyle.FixedSingle;
            pnlLogin.Controls.Add(lblFooter);
            pnlLogin.Controls.Add(btnContinueVisitor);
            pnlLogin.Controls.Add(btnAdminLogin);
            pnlLogin.Controls.Add(txtPassword);
            pnlLogin.Controls.Add(lblPassword);
            pnlLogin.Controls.Add(txtUsername);
            pnlLogin.Controls.Add(lblUsername);
            pnlLogin.Controls.Add(lblLoginDescription);
            pnlLogin.Controls.Add(lblLoginHeading);
            pnlLogin.Location = new Point(481, 0);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(710, 750);
            pnlLogin.TabIndex = 0;
            // 
            // lblFooter
            // 
            lblFooter.BackColor = Color.Transparent;
            lblFooter.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFooter.ForeColor = Color.DimGray;
            lblFooter.Location = new Point(110, 635);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(500, 30);
            lblFooter.TabIndex = 8;
            lblFooter.Text = "Paw Haven • Giving Every Pet a Home";
            lblFooter.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnContinueVisitor
            // 
            btnContinueVisitor.BackColor = Color.White;
            btnContinueVisitor.Cursor = Cursors.Hand;
            btnContinueVisitor.FlatAppearance.BorderColor = Color.Indigo;
            btnContinueVisitor.FlatStyle = FlatStyle.Flat;
            btnContinueVisitor.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnContinueVisitor.ForeColor = Color.Indigo;
            btnContinueVisitor.Location = new Point(145, 535);
            btnContinueVisitor.Name = "btnContinueVisitor";
            btnContinueVisitor.Size = new Size(430, 50);
            btnContinueVisitor.TabIndex = 7;
            btnContinueVisitor.Text = "Continue as Visitor";
            btnContinueVisitor.UseVisualStyleBackColor = false;
            btnContinueVisitor.Click += btnContinueVisitor_Click;
            // 
            // btnAdminLogin
            // 
            btnAdminLogin.BackColor = Color.Indigo;
            btnAdminLogin.Cursor = Cursors.Hand;
            btnAdminLogin.FlatAppearance.BorderSize = 0;
            btnAdminLogin.FlatStyle = FlatStyle.Flat;
            btnAdminLogin.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdminLogin.ForeColor = Color.White;
            btnAdminLogin.Location = new Point(145, 465);
            btnAdminLogin.Name = "btnAdminLogin";
            btnAdminLogin.Size = new Size(430, 50);
            btnAdminLogin.TabIndex = 6;
            btnAdminLogin.Text = "Login as Administrator";
            btnAdminLogin.UseVisualStyleBackColor = false;
            btnAdminLogin.Click += btnAdminLogin_Click;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.Location = new Point(145, 385);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(430, 32);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.BackColor = Color.Transparent;
            lblPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.ForeColor = Color.Indigo;
            lblPassword.Location = new Point(145, 355);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(92, 25);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Password";
            lblPassword.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 11F);
            txtUsername.Location = new Point(145, 302);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(430, 32);
            txtUsername.TabIndex = 3;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.BackColor = Color.Transparent;
            lblUsername.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsername.ForeColor = Color.Indigo;
            lblUsername.Location = new Point(145, 255);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(97, 25);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Username";
            lblUsername.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLoginDescription
            // 
            lblLoginDescription.AutoSize = true;
            lblLoginDescription.BackColor = Color.Transparent;
            lblLoginDescription.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLoginDescription.ForeColor = Color.DimGray;
            lblLoginDescription.Location = new Point(231, 170);
            lblLoginDescription.Name = "lblLoginDescription";
            lblLoginDescription.Size = new Size(248, 25);
            lblLoginDescription.TabIndex = 1;
            lblLoginDescription.Text = "Sign in to manage Paw Haven";
            lblLoginDescription.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLoginHeading
            // 
            lblLoginHeading.BackColor = Color.Transparent;
            lblLoginHeading.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLoginHeading.ForeColor = Color.Indigo;
            lblLoginHeading.Location = new Point(110, 115);
            lblLoginHeading.Name = "lblLoginHeading";
            lblLoginHeading.Size = new Size(500, 50);
            lblLoginHeading.TabIndex = 0;
            lblLoginHeading.Text = "Administrator Login";
            lblLoginHeading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // WelcomeLoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(1182, 703);
            Controls.Add(pnlLogin);
            Controls.Add(pnlBranding);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "WelcomeLoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Paw Haven - Welcome";
            pnlBranding.ResumeLayout(false);
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlBranding;
        private Panel pnlLogin;
        private Label lblWelcome;
        private Label lblAppName;
        private Label lblDescription;
        private Label lblLoginHeading;
        private Label lblLoginDescription;
        private TextBox txtUsername;
        private Label lblUsername;
        private TextBox txtPassword;
        private Label lblPassword;
        private Button btnContinueVisitor;
        private Button btnAdminLogin;
        private Label lblFooter;
        private Panel panel1;
    }
}