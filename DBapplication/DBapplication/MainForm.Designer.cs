namespace DBapplication
{
    partial class MainForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.btnChangePassword = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.grpAdmin = new System.Windows.Forms.GroupBox();
            this.btnUsers = new System.Windows.Forms.Button();
            this.btnSpecializations = new System.Windows.Forms.Button();
            this.btnBodies = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.grpCrewFleet = new System.Windows.Forms.GroupBox();
            this.btnCrewFleet = new System.Windows.Forms.Button();
            this.grpPlanning = new System.Windows.Forms.GroupBox();
            this.btnMissions = new System.Windows.Forms.Button();
            this.btnCrewAssignment = new System.Windows.Forms.Button();
            this.btnManifests = new System.Windows.Forms.Button();
            this.btnCargoItems = new System.Windows.Forms.Button();
            this.btnAvailability = new System.Windows.Forms.Button();
            this.btnMissionReport = new System.Windows.Forms.Button();
            this.btnCargoReport = new System.Windows.Forms.Button();
            this.grpOutposts = new System.Windows.Forms.GroupBox();
            this.btnOutposts = new System.Windows.Forms.Button();
            this.grpAdmin.SuspendLayout();
            this.grpCrewFleet.SuspendLayout();
            this.grpPlanning.SuspendLayout();
            this.grpOutposts.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(420, 52);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Space Logistics";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Location = new System.Drawing.Point(32, 85);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(120, 20);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "Welcome";
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.Location = new System.Drawing.Point(460, 22);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(270, 40);
            this.btnChangePassword.TabIndex = 2;
            this.btnChangePassword.Text = "Change password";
            this.btnChangePassword.UseVisualStyleBackColor = true;
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(460, 70);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(270, 40);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "Sign out";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSubtitle.Location = new System.Drawing.Point(32, 115);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(500, 28);
            this.lblSubtitle.TabIndex = 4;
            this.lblSubtitle.Text = "Choose a task";
            // 
            // grpAdmin
            // 
            this.grpAdmin.Location = new System.Drawing.Point(30, 150);
            this.grpAdmin.Name = "grpAdmin";
            this.grpAdmin.Size = new System.Drawing.Size(700, 160);
            this.grpAdmin.TabIndex = 5;
            this.grpAdmin.Text = "Administration";
            this.grpAdmin.TabStop = false;
            this.grpAdmin.Controls.Add(this.btnUsers);
            this.grpAdmin.Controls.Add(this.btnSpecializations);
            this.grpAdmin.Controls.Add(this.btnBodies);
            this.grpAdmin.Controls.Add(this.btnDashboard);
            // 
            // btnUsers
            // 
            this.btnUsers.Location = new System.Drawing.Point(20, 40);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Size = new System.Drawing.Size(320, 45);
            this.btnUsers.TabIndex = 6;
            this.btnUsers.Text = "Users and roles";
            this.btnUsers.UseVisualStyleBackColor = true;
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            // 
            // btnSpecializations
            // 
            this.btnSpecializations.Location = new System.Drawing.Point(360, 40);
            this.btnSpecializations.Name = "btnSpecializations";
            this.btnSpecializations.Size = new System.Drawing.Size(320, 45);
            this.btnSpecializations.TabIndex = 7;
            this.btnSpecializations.Text = "Specializations";
            this.btnSpecializations.UseVisualStyleBackColor = true;
            this.btnSpecializations.Click += new System.EventHandler(this.btnSpecializations_Click);
            // 
            // btnBodies
            // 
            this.btnBodies.Location = new System.Drawing.Point(20, 95);
            this.btnBodies.Name = "btnBodies";
            this.btnBodies.Size = new System.Drawing.Size(320, 45);
            this.btnBodies.TabIndex = 8;
            this.btnBodies.Text = "Celestial bodies";
            this.btnBodies.UseVisualStyleBackColor = true;
            this.btnBodies.Click += new System.EventHandler(this.btnBodies_Click);
            // 
            // btnDashboard
            // 
            this.btnDashboard.Location = new System.Drawing.Point(360, 95);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(320, 45);
            this.btnDashboard.TabIndex = 9;
            this.btnDashboard.Text = "Admin dashboard";
            this.btnDashboard.UseVisualStyleBackColor = true;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // grpCrewFleet
            // 
            this.grpCrewFleet.Location = new System.Drawing.Point(30, 330);
            this.grpCrewFleet.Name = "grpCrewFleet";
            this.grpCrewFleet.Size = new System.Drawing.Size(700, 100);
            this.grpCrewFleet.TabIndex = 10;
            this.grpCrewFleet.Text = "Crew and fleet";
            this.grpCrewFleet.TabStop = false;
            this.grpCrewFleet.Controls.Add(this.btnCrewFleet);
            // 
            // btnCrewFleet
            // 
            this.btnCrewFleet.Location = new System.Drawing.Point(20, 40);
            this.btnCrewFleet.Name = "btnCrewFleet";
            this.btnCrewFleet.Size = new System.Drawing.Size(320, 45);
            this.btnCrewFleet.TabIndex = 11;
            this.btnCrewFleet.Text = "Astronauts, spacecraft, launchpads";
            this.btnCrewFleet.UseVisualStyleBackColor = true;
            this.btnCrewFleet.Click += new System.EventHandler(this.btnCrewFleet_Click);
            // 
            // grpPlanning
            // 
            this.grpPlanning.Location = new System.Drawing.Point(30, 450);
            this.grpPlanning.Name = "grpPlanning";
            this.grpPlanning.Size = new System.Drawing.Size(700, 270);
            this.grpPlanning.TabIndex = 12;
            this.grpPlanning.Text = "Mission planning";
            this.grpPlanning.TabStop = false;
            this.grpPlanning.Controls.Add(this.btnMissions);
            this.grpPlanning.Controls.Add(this.btnCrewAssignment);
            this.grpPlanning.Controls.Add(this.btnManifests);
            this.grpPlanning.Controls.Add(this.btnCargoItems);
            this.grpPlanning.Controls.Add(this.btnAvailability);
            this.grpPlanning.Controls.Add(this.btnMissionReport);
            this.grpPlanning.Controls.Add(this.btnCargoReport);
            // 
            // btnMissions
            // 
            this.btnMissions.Location = new System.Drawing.Point(20, 40);
            this.btnMissions.Name = "btnMissions";
            this.btnMissions.Size = new System.Drawing.Size(320, 45);
            this.btnMissions.TabIndex = 13;
            this.btnMissions.Text = "Missions and scheduling";
            this.btnMissions.UseVisualStyleBackColor = true;
            this.btnMissions.Click += new System.EventHandler(this.btnMissions_Click);
            // 
            // btnCrewAssignment
            // 
            this.btnCrewAssignment.Location = new System.Drawing.Point(360, 40);
            this.btnCrewAssignment.Name = "btnCrewAssignment";
            this.btnCrewAssignment.Size = new System.Drawing.Size(320, 45);
            this.btnCrewAssignment.TabIndex = 14;
            this.btnCrewAssignment.Text = "Assign crew";
            this.btnCrewAssignment.UseVisualStyleBackColor = true;
            this.btnCrewAssignment.Click += new System.EventHandler(this.btnCrewAssignment_Click);
            // 
            // btnManifests
            // 
            this.btnManifests.Location = new System.Drawing.Point(20, 95);
            this.btnManifests.Name = "btnManifests";
            this.btnManifests.Size = new System.Drawing.Size(320, 45);
            this.btnManifests.TabIndex = 15;
            this.btnManifests.Text = "Supply manifests";
            this.btnManifests.UseVisualStyleBackColor = true;
            this.btnManifests.Click += new System.EventHandler(this.btnManifests_Click);
            // 
            // btnCargoItems
            // 
            this.btnCargoItems.Location = new System.Drawing.Point(360, 95);
            this.btnCargoItems.Name = "btnCargoItems";
            this.btnCargoItems.Size = new System.Drawing.Size(320, 45);
            this.btnCargoItems.TabIndex = 16;
            this.btnCargoItems.Text = "Cargo catalog";
            this.btnCargoItems.UseVisualStyleBackColor = true;
            this.btnCargoItems.Click += new System.EventHandler(this.btnCargoItems_Click);
            // 
            // btnAvailability
            // 
            this.btnAvailability.Location = new System.Drawing.Point(20, 150);
            this.btnAvailability.Name = "btnAvailability";
            this.btnAvailability.Size = new System.Drawing.Size(320, 45);
            this.btnAvailability.TabIndex = 17;
            this.btnAvailability.Text = "Availability checker";
            this.btnAvailability.UseVisualStyleBackColor = true;
            this.btnAvailability.Click += new System.EventHandler(this.btnAvailability_Click);
            // 
            // btnMissionReport
            // 
            this.btnMissionReport.Location = new System.Drawing.Point(360, 150);
            this.btnMissionReport.Name = "btnMissionReport";
            this.btnMissionReport.Size = new System.Drawing.Size(320, 45);
            this.btnMissionReport.TabIndex = 18;
            this.btnMissionReport.Text = "Mission report";
            this.btnMissionReport.UseVisualStyleBackColor = true;
            this.btnMissionReport.Click += new System.EventHandler(this.btnMissionReport_Click);
            // 
            // btnCargoReport
            // 
            this.btnCargoReport.Location = new System.Drawing.Point(20, 205);
            this.btnCargoReport.Name = "btnCargoReport";
            this.btnCargoReport.Size = new System.Drawing.Size(320, 45);
            this.btnCargoReport.TabIndex = 19;
            this.btnCargoReport.Text = "Cargo report";
            this.btnCargoReport.UseVisualStyleBackColor = true;
            this.btnCargoReport.Click += new System.EventHandler(this.btnCargoReport_Click);
            // 
            // grpOutposts
            // 
            this.grpOutposts.Location = new System.Drawing.Point(30, 740);
            this.grpOutposts.Name = "grpOutposts";
            this.grpOutposts.Size = new System.Drawing.Size(700, 100);
            this.grpOutposts.TabIndex = 20;
            this.grpOutposts.Text = "Outpost operations";
            this.grpOutposts.TabStop = false;
            this.grpOutposts.Controls.Add(this.btnOutposts);
            // 
            // btnOutposts
            // 
            this.btnOutposts.Location = new System.Drawing.Point(20, 40);
            this.btnOutposts.Name = "btnOutposts";
            this.btnOutposts.Size = new System.Drawing.Size(320, 45);
            this.btnOutposts.TabIndex = 21;
            this.btnOutposts.Text = "Outposts, resources and life support";
            this.btnOutposts.UseVisualStyleBackColor = true;
            this.btnOutposts.Click += new System.EventHandler(this.btnOutposts_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(760, 880);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.btnChangePassword);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.grpAdmin);
            this.Controls.Add(this.grpCrewFleet);
            this.Controls.Add(this.grpPlanning);
            this.Controls.Add(this.grpOutposts);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Space Logistics";
            this.grpAdmin.ResumeLayout(false);
            this.grpAdmin.PerformLayout();
            this.grpCrewFleet.ResumeLayout(false);
            this.grpCrewFleet.PerformLayout();
            this.grpPlanning.ResumeLayout(false);
            this.grpPlanning.PerformLayout();
            this.grpOutposts.ResumeLayout(false);
            this.grpOutposts.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnChangePassword;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.GroupBox grpAdmin;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnSpecializations;
        private System.Windows.Forms.Button btnBodies;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.GroupBox grpCrewFleet;
        private System.Windows.Forms.Button btnCrewFleet;
        private System.Windows.Forms.GroupBox grpPlanning;
        private System.Windows.Forms.Button btnMissions;
        private System.Windows.Forms.Button btnCrewAssignment;
        private System.Windows.Forms.Button btnManifests;
        private System.Windows.Forms.Button btnCargoItems;
        private System.Windows.Forms.Button btnAvailability;
        private System.Windows.Forms.Button btnMissionReport;
        private System.Windows.Forms.Button btnCargoReport;
        private System.Windows.Forms.GroupBox grpOutposts;
        private System.Windows.Forms.Button btnOutposts;
    }
}
