namespace DBapplication
{
    partial class CrewFleetMenuForm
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
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.btnAstronauts = new System.Windows.Forms.Button();
            this.btnSpacecraft = new System.Windows.Forms.Button();
            this.btnLaunchpads = new System.Windows.Forms.Button();
            this.btnAvailability = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(500, 52);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Crew and Fleet";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSubtitle.Location = new System.Drawing.Point(32, 72);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(500, 28);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Choose a task";
            // 
            // btnAstronauts
            // 
            this.btnAstronauts.Location = new System.Drawing.Point(40, 120);
            this.btnAstronauts.Name = "btnAstronauts";
            this.btnAstronauts.Size = new System.Drawing.Size(400, 55);
            this.btnAstronauts.TabIndex = 2;
            this.btnAstronauts.Text = "Astronauts";
            this.btnAstronauts.UseVisualStyleBackColor = true;
            this.btnAstronauts.Click += new System.EventHandler(this.btnAstronauts_Click);
            // 
            // btnSpacecraft
            // 
            this.btnSpacecraft.Location = new System.Drawing.Point(40, 190);
            this.btnSpacecraft.Name = "btnSpacecraft";
            this.btnSpacecraft.Size = new System.Drawing.Size(400, 55);
            this.btnSpacecraft.TabIndex = 3;
            this.btnSpacecraft.Text = "Spacecraft";
            this.btnSpacecraft.UseVisualStyleBackColor = true;
            this.btnSpacecraft.Click += new System.EventHandler(this.btnSpacecraft_Click);
            // 
            // btnLaunchpads
            // 
            this.btnLaunchpads.Location = new System.Drawing.Point(40, 260);
            this.btnLaunchpads.Name = "btnLaunchpads";
            this.btnLaunchpads.Size = new System.Drawing.Size(400, 55);
            this.btnLaunchpads.TabIndex = 4;
            this.btnLaunchpads.Text = "Launchpads";
            this.btnLaunchpads.UseVisualStyleBackColor = true;
            this.btnLaunchpads.Click += new System.EventHandler(this.btnLaunchpads_Click);
            // 
            // btnAvailability
            // 
            this.btnAvailability.Location = new System.Drawing.Point(40, 330);
            this.btnAvailability.Name = "btnAvailability";
            this.btnAvailability.Size = new System.Drawing.Size(400, 55);
            this.btnAvailability.TabIndex = 5;
            this.btnAvailability.Text = "Availability checker";
            this.btnAvailability.UseVisualStyleBackColor = true;
            this.btnAvailability.Click += new System.EventHandler(this.btnAvailability_Click);
            // 
            // btnReports
            // 
            this.btnReports.Location = new System.Drawing.Point(40, 400);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(400, 55);
            this.btnReports.TabIndex = 6;
            this.btnReports.Text = "Crew and fleet reports";
            this.btnReports.UseVisualStyleBackColor = true;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // CrewFleetMenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(480, 490);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.btnAstronauts);
            this.Controls.Add(this.btnSpacecraft);
            this.Controls.Add(this.btnLaunchpads);
            this.Controls.Add(this.btnAvailability);
            this.Controls.Add(this.btnReports);
            this.Name = "CrewFleetMenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Crew and Fleet";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnAstronauts;
        private System.Windows.Forms.Button btnSpacecraft;
        private System.Windows.Forms.Button btnLaunchpads;
        private System.Windows.Forms.Button btnAvailability;
        private System.Windows.Forms.Button btnReports;
    }
}