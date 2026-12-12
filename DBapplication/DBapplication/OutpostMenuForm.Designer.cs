namespace DBapplication
{
    partial class OutpostMenuForm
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
            this.btnOutposts = new System.Windows.Forms.Button();
            this.btnResources = new System.Windows.Forms.Button();
            this.btnCargo = new System.Windows.Forms.Button();
            this.btnLifeSupport = new System.Windows.Forms.Button();
            this.btnEmergency = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(700, 52);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Outpost Operations";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSubtitle.Location = new System.Drawing.Point(32, 72);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(800, 28);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Choose a task";
            // 
            // btnOutposts
            // 
            this.btnOutposts.Location = new System.Drawing.Point(60, 120);
            this.btnOutposts.Name = "btnOutposts";
            this.btnOutposts.Size = new System.Drawing.Size(460, 70);
            this.btnOutposts.TabIndex = 2;
            this.btnOutposts.Text = "Outposts";
            this.btnOutposts.UseVisualStyleBackColor = true;
            this.btnOutposts.Click += new System.EventHandler(this.btnOutposts_Click);
            // 
            // btnResources
            // 
            this.btnResources.Location = new System.Drawing.Point(570, 120);
            this.btnResources.Name = "btnResources";
            this.btnResources.Size = new System.Drawing.Size(460, 70);
            this.btnResources.TabIndex = 3;
            this.btnResources.Text = "Harvested resources";
            this.btnResources.UseVisualStyleBackColor = true;
            this.btnResources.Click += new System.EventHandler(this.btnResources_Click);
            // 
            // btnCargo
            // 
            this.btnCargo.Location = new System.Drawing.Point(60, 215);
            this.btnCargo.Name = "btnCargo";
            this.btnCargo.Size = new System.Drawing.Size(460, 70);
            this.btnCargo.TabIndex = 4;
            this.btnCargo.Text = "Receive incoming cargo";
            this.btnCargo.UseVisualStyleBackColor = true;
            this.btnCargo.Click += new System.EventHandler(this.btnCargo_Click);
            // 
            // btnLifeSupport
            // 
            this.btnLifeSupport.Location = new System.Drawing.Point(570, 215);
            this.btnLifeSupport.Name = "btnLifeSupport";
            this.btnLifeSupport.Size = new System.Drawing.Size(460, 70);
            this.btnLifeSupport.TabIndex = 5;
            this.btnLifeSupport.Text = "Life-support monitoring";
            this.btnLifeSupport.UseVisualStyleBackColor = true;
            this.btnLifeSupport.Click += new System.EventHandler(this.btnLifeSupport_Click);
            // 
            // btnEmergency
            // 
            this.btnEmergency.Location = new System.Drawing.Point(60, 310);
            this.btnEmergency.Name = "btnEmergency";
            this.btnEmergency.Size = new System.Drawing.Size(460, 70);
            this.btnEmergency.TabIndex = 6;
            this.btnEmergency.Text = "Emergency protocols";
            this.btnEmergency.UseVisualStyleBackColor = true;
            this.btnEmergency.Click += new System.EventHandler(this.btnEmergency_Click);
            // 
            // btnReports
            // 
            this.btnReports.Location = new System.Drawing.Point(570, 310);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(460, 70);
            this.btnReports.TabIndex = 7;
            this.btnReports.Text = "Outpost reports";
            this.btnReports.UseVisualStyleBackColor = true;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // OutpostMenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1100, 430);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.btnOutposts);
            this.Controls.Add(this.btnResources);
            this.Controls.Add(this.btnCargo);
            this.Controls.Add(this.btnLifeSupport);
            this.Controls.Add(this.btnEmergency);
            this.Controls.Add(this.btnReports);
            this.Name = "OutpostMenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Outpost Menu Form";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnOutposts;
        private System.Windows.Forms.Button btnResources;
        private System.Windows.Forms.Button btnCargo;
        private System.Windows.Forms.Button btnLifeSupport;
        private System.Windows.Forms.Button btnEmergency;
        private System.Windows.Forms.Button btnReports;
    }
}