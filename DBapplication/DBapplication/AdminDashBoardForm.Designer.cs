namespace DBapplication
{
    partial class AdminDashboardForm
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
            this.btnRefresh = new System.Windows.Forms.Button();
            this.grpUsers = new System.Windows.Forms.GroupBox();
            this.dgvUsersPerRole = new System.Windows.Forms.DataGridView();
            this.grpMissions = new System.Windows.Forms.GroupBox();
            this.dgvMissionsByStatus = new System.Windows.Forms.DataGridView();
            this.grpActivity = new System.Windows.Forms.GroupBox();
            this.dgvActivity = new System.Windows.Forms.DataGridView();
            this.grpRecent = new System.Windows.Forms.GroupBox();
            this.dgvRecentMissions = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsersPerRole)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMissionsByStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActivity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentMissions)).BeginInit();
            this.grpUsers.SuspendLayout();
            this.grpMissions.SuspendLayout();
            this.grpActivity.SuspendLayout();
            this.grpRecent.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(600, 52);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Admin Dashboard";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSubtitle.Location = new System.Drawing.Point(32, 72);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(800, 28);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Users, missions and overall system activity";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(30, 110);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(160, 42);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // grpUsers
            // 
            this.grpUsers.Location = new System.Drawing.Point(30, 170);
            this.grpUsers.Name = "grpUsers";
            this.grpUsers.Size = new System.Drawing.Size(505, 250);
            this.grpUsers.TabIndex = 3;
            this.grpUsers.Text = "Users per role";
            this.grpUsers.TabStop = false;
            this.grpUsers.Controls.Add(this.dgvUsersPerRole);
            // 
            // dgvUsersPerRole
            // 
            this.dgvUsersPerRole.Location = new System.Drawing.Point(15, 30);
            this.dgvUsersPerRole.Name = "dgvUsersPerRole";
            this.dgvUsersPerRole.Size = new System.Drawing.Size(475, 205);
            this.dgvUsersPerRole.TabIndex = 4;
            this.dgvUsersPerRole.AllowUserToAddRows = false;
            this.dgvUsersPerRole.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsersPerRole.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsersPerRole.MultiSelect = false;
            this.dgvUsersPerRole.ReadOnly = true;
            this.dgvUsersPerRole.RowHeadersVisible = false;
            this.dgvUsersPerRole.RowHeadersWidth = 62;
            this.dgvUsersPerRole.RowTemplate.Height = 28;
            this.dgvUsersPerRole.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // grpMissions
            // 
            this.grpMissions.Location = new System.Drawing.Point(565, 170);
            this.grpMissions.Name = "grpMissions";
            this.grpMissions.Size = new System.Drawing.Size(505, 250);
            this.grpMissions.TabIndex = 5;
            this.grpMissions.Text = "Missions by status";
            this.grpMissions.TabStop = false;
            this.grpMissions.Controls.Add(this.dgvMissionsByStatus);
            // 
            // dgvMissionsByStatus
            // 
            this.dgvMissionsByStatus.Location = new System.Drawing.Point(15, 30);
            this.dgvMissionsByStatus.Name = "dgvMissionsByStatus";
            this.dgvMissionsByStatus.Size = new System.Drawing.Size(475, 205);
            this.dgvMissionsByStatus.TabIndex = 6;
            this.dgvMissionsByStatus.AllowUserToAddRows = false;
            this.dgvMissionsByStatus.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMissionsByStatus.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMissionsByStatus.MultiSelect = false;
            this.dgvMissionsByStatus.ReadOnly = true;
            this.dgvMissionsByStatus.RowHeadersVisible = false;
            this.dgvMissionsByStatus.RowHeadersWidth = 62;
            this.dgvMissionsByStatus.RowTemplate.Height = 28;
            this.dgvMissionsByStatus.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // grpActivity
            // 
            this.grpActivity.Location = new System.Drawing.Point(30, 440);
            this.grpActivity.Name = "grpActivity";
            this.grpActivity.Size = new System.Drawing.Size(505, 360);
            this.grpActivity.TabIndex = 7;
            this.grpActivity.Text = "System activity";
            this.grpActivity.TabStop = false;
            this.grpActivity.Controls.Add(this.dgvActivity);
            // 
            // dgvActivity
            // 
            this.dgvActivity.Location = new System.Drawing.Point(15, 30);
            this.dgvActivity.Name = "dgvActivity";
            this.dgvActivity.Size = new System.Drawing.Size(475, 315);
            this.dgvActivity.TabIndex = 8;
            this.dgvActivity.AllowUserToAddRows = false;
            this.dgvActivity.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvActivity.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvActivity.MultiSelect = false;
            this.dgvActivity.ReadOnly = true;
            this.dgvActivity.RowHeadersVisible = false;
            this.dgvActivity.RowHeadersWidth = 62;
            this.dgvActivity.RowTemplate.Height = 28;
            this.dgvActivity.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // grpRecent
            // 
            this.grpRecent.Location = new System.Drawing.Point(565, 440);
            this.grpRecent.Name = "grpRecent";
            this.grpRecent.Size = new System.Drawing.Size(505, 360);
            this.grpRecent.TabIndex = 9;
            this.grpRecent.Text = "Latest missions";
            this.grpRecent.TabStop = false;
            this.grpRecent.Controls.Add(this.dgvRecentMissions);
            // 
            // dgvRecentMissions
            // 
            this.dgvRecentMissions.Location = new System.Drawing.Point(15, 30);
            this.dgvRecentMissions.Name = "dgvRecentMissions";
            this.dgvRecentMissions.Size = new System.Drawing.Size(475, 315);
            this.dgvRecentMissions.TabIndex = 10;
            this.dgvRecentMissions.AllowUserToAddRows = false;
            this.dgvRecentMissions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecentMissions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecentMissions.MultiSelect = false;
            this.dgvRecentMissions.ReadOnly = true;
            this.dgvRecentMissions.RowHeadersVisible = false;
            this.dgvRecentMissions.RowHeadersWidth = 62;
            this.dgvRecentMissions.RowTemplate.Height = 28;
            this.dgvRecentMissions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // AdminDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1100, 830);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.grpUsers);
            this.Controls.Add(this.grpMissions);
            this.Controls.Add(this.grpActivity);
            this.Controls.Add(this.grpRecent);
            this.Name = "AdminDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Dashboard";
            this.grpUsers.ResumeLayout(false);
            this.grpUsers.PerformLayout();
            this.grpMissions.ResumeLayout(false);
            this.grpMissions.PerformLayout();
            this.grpActivity.ResumeLayout(false);
            this.grpActivity.PerformLayout();
            this.grpRecent.ResumeLayout(false);
            this.grpRecent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsersPerRole)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMissionsByStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActivity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentMissions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.GroupBox grpUsers;
        private System.Windows.Forms.DataGridView dgvUsersPerRole;
        private System.Windows.Forms.GroupBox grpMissions;
        private System.Windows.Forms.DataGridView dgvMissionsByStatus;
        private System.Windows.Forms.GroupBox grpActivity;
        private System.Windows.Forms.DataGridView dgvActivity;
        private System.Windows.Forms.GroupBox grpRecent;
        private System.Windows.Forms.DataGridView dgvRecentMissions;
    }
}
