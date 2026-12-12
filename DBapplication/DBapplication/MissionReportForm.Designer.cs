namespace DBapplication
{
    partial class MissionReportForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.grpStatistics = new System.Windows.Forms.GroupBox();
            this.lblCancelledMissions = new System.Windows.Forms.Label();
            this.lblCompletedMissions = new System.Windows.Forms.Label();
            this.lblInProgressMissions = new System.Windows.Forms.Label();
            this.lblScheduledMissions = new System.Windows.Forms.Label();
            this.lblPlannedMissions = new System.Windows.Forms.Label();
            this.lblTotalMissions = new System.Windows.Forms.Label();
            this.grpFilters = new System.Windows.Forms.GroupBox();
            this.dtpToDate = new System.Windows.Forms.DateTimePicker();
            this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
            this.cmbFilterClassification = new System.Windows.Forms.ComboBox();
            this.cmbFilterStatus = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnFilter = new System.Windows.Forms.Button();
            this.btnResetFilter = new System.Windows.Forms.Button();
            this.grpMissionRecords = new System.Windows.Forms.GroupBox();
            this.dgvMissionReports = new System.Windows.Forms.DataGridView();
            this.grpMissionDetails = new System.Windows.Forms.GroupBox();
            this.lblOutpostValue = new System.Windows.Forms.Label();
            this.lblPlannerValue = new System.Windows.Forms.Label();
            this.lblCelestialBodyValue = new System.Windows.Forms.Label();
            this.lblLaunchpadValue = new System.Windows.Forms.Label();
            this.lblSpacecraftValue = new System.Windows.Forms.Label();
            this.lblMissionNameValue = new System.Windows.Forms.Label();
            this.lblMissionCodeValue = new System.Windows.Forms.Label();
            this.grpCrew = new System.Windows.Forms.GroupBox();
            this.dgvMissionCrew = new System.Windows.Forms.DataGridView();
            this.grpStatistics.SuspendLayout();
            this.grpFilters.SuspendLayout();
            this.grpMissionRecords.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMissionReports)).BeginInit();
            this.grpMissionDetails.SuspendLayout();
            this.grpCrew.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMissionCrew)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(30, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(700, 53);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mission Reports";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Gray;
            this.label2.Location = new System.Drawing.Point(33, 73);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(543, 28);
            this.label2.TabIndex = 1;
            this.label2.Text = "View and analyze mission performance and crew assignments";
            // 
            // grpStatistics
            // 
            this.grpStatistics.Controls.Add(this.lblCancelledMissions);
            this.grpStatistics.Controls.Add(this.lblCompletedMissions);
            this.grpStatistics.Controls.Add(this.lblInProgressMissions);
            this.grpStatistics.Controls.Add(this.lblScheduledMissions);
            this.grpStatistics.Controls.Add(this.lblPlannedMissions);
            this.grpStatistics.Controls.Add(this.lblTotalMissions);
            this.grpStatistics.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpStatistics.Location = new System.Drawing.Point(30, 105);
            this.grpStatistics.Name = "grpStatistics";
            this.grpStatistics.Size = new System.Drawing.Size(1230, 86);
            this.grpStatistics.TabIndex = 2;
            this.grpStatistics.TabStop = false;
            this.grpStatistics.Text = "Mission Statistics";
            // 
            // lblCancelledMissions
            // 
            this.lblCancelledMissions.AutoSize = true;
            this.lblCancelledMissions.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCancelledMissions.Location = new System.Drawing.Point(1026, 39);
            this.lblCancelledMissions.Name = "lblCancelledMissions";
            this.lblCancelledMissions.Size = new System.Drawing.Size(106, 25);
            this.lblCancelledMissions.TabIndex = 5;
            this.lblCancelledMissions.Text = "Cancelled: 0";
            // 
            // lblCompletedMissions
            // 
            this.lblCompletedMissions.AutoSize = true;
            this.lblCompletedMissions.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCompletedMissions.Location = new System.Drawing.Point(803, 39);
            this.lblCompletedMissions.Name = "lblCompletedMissions";
            this.lblCompletedMissions.Size = new System.Drawing.Size(119, 25);
            this.lblCompletedMissions.TabIndex = 4;
            this.lblCompletedMissions.Text = "Completed: 0";
            // 
            // lblInProgressMissions
            // 
            this.lblInProgressMissions.AutoSize = true;
            this.lblInProgressMissions.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInProgressMissions.Location = new System.Drawing.Point(608, 39);
            this.lblInProgressMissions.Name = "lblInProgressMissions";
            this.lblInProgressMissions.Size = new System.Drawing.Size(120, 25);
            this.lblInProgressMissions.TabIndex = 3;
            this.lblInProgressMissions.Text = "In Progress: 0";
            // 
            // lblScheduledMissions
            // 
            this.lblScheduledMissions.AutoSize = true;
            this.lblScheduledMissions.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScheduledMissions.Location = new System.Drawing.Point(416, 39);
            this.lblScheduledMissions.Name = "lblScheduledMissions";
            this.lblScheduledMissions.Size = new System.Drawing.Size(113, 25);
            this.lblScheduledMissions.TabIndex = 2;
            this.lblScheduledMissions.Text = "Scheduled: 0";
            // 
            // lblPlannedMissions
            // 
            this.lblPlannedMissions.AutoSize = true;
            this.lblPlannedMissions.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlannedMissions.Location = new System.Drawing.Point(251, 35);
            this.lblPlannedMissions.Name = "lblPlannedMissions";
            this.lblPlannedMissions.Size = new System.Drawing.Size(94, 25);
            this.lblPlannedMissions.TabIndex = 1;
            this.lblPlannedMissions.Text = "Planned: 0";
            // 
            // lblTotalMissions
            // 
            this.lblTotalMissions.AutoSize = true;
            this.lblTotalMissions.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalMissions.Location = new System.Drawing.Point(28, 35);
            this.lblTotalMissions.Name = "lblTotalMissions";
            this.lblTotalMissions.Size = new System.Drawing.Size(142, 25);
            this.lblTotalMissions.TabIndex = 0;
            this.lblTotalMissions.Text = "Total Missions: 0";
            // 
            // grpFilters
            // 
            this.grpFilters.Controls.Add(this.dtpToDate);
            this.grpFilters.Controls.Add(this.dtpFromDate);
            this.grpFilters.Controls.Add(this.cmbFilterClassification);
            this.grpFilters.Controls.Add(this.cmbFilterStatus);
            this.grpFilters.Controls.Add(this.label6);
            this.grpFilters.Controls.Add(this.label5);
            this.grpFilters.Controls.Add(this.label4);
            this.grpFilters.Controls.Add(this.label3);
            this.grpFilters.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFilters.Location = new System.Drawing.Point(30, 213);
            this.grpFilters.Name = "grpFilters";
            this.grpFilters.Size = new System.Drawing.Size(1230, 140);
            this.grpFilters.TabIndex = 3;
            this.grpFilters.TabStop = false;
            this.grpFilters.Text = "Filter Missions";
            // 
            // dtpToDate
            // 
            this.dtpToDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpToDate.Location = new System.Drawing.Point(943, 80);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(200, 31);
            this.dtpToDate.TabIndex = 7;
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFromDate.Location = new System.Drawing.Point(658, 80);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(200, 31);
            this.dtpFromDate.TabIndex = 6;
            // 
            // cmbFilterClassification
            // 
            this.cmbFilterClassification.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterClassification.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbFilterClassification.FormattingEnabled = true;
            this.cmbFilterClassification.Location = new System.Drawing.Point(363, 78);
            this.cmbFilterClassification.Name = "cmbFilterClassification";
            this.cmbFilterClassification.Size = new System.Drawing.Size(183, 33);
            this.cmbFilterClassification.TabIndex = 5;
            // 
            // cmbFilterStatus
            // 
            this.cmbFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFilterStatus.FormattingEnabled = true;
            this.cmbFilterStatus.Location = new System.Drawing.Point(73, 78);
            this.cmbFilterStatus.Name = "cmbFilterStatus";
            this.cmbFilterStatus.Size = new System.Drawing.Size(206, 33);
            this.cmbFilterStatus.TabIndex = 4;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label6.Location = new System.Drawing.Point(938, 50);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(132, 25);
            this.label6.TabIndex = 3;
            this.label6.Text = "To Launch Date";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(653, 50);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(156, 25);
            this.label5.TabIndex = 2;
            this.label5.Text = "From Launch Date";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(358, 50);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(114, 25);
            this.label4.TabIndex = 1;
            this.label4.Text = "Classification";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(68, 50);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(126, 25);
            this.label3.TabIndex = 0;
            this.label3.Text = "Mission Status";
            // 
            // btnFilter
            // 
            this.btnFilter.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnFilter.Location = new System.Drawing.Point(307, 369);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(195, 46);
            this.btnFilter.TabIndex = 4;
            this.btnFilter.Text = "Filter";
            this.btnFilter.UseVisualStyleBackColor = true;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // btnResetFilter
            // 
            this.btnResetFilter.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnResetFilter.Location = new System.Drawing.Point(602, 369);
            this.btnResetFilter.Name = "btnResetFilter";
            this.btnResetFilter.Size = new System.Drawing.Size(201, 46);
            this.btnResetFilter.TabIndex = 5;
            this.btnResetFilter.Text = "Reset";
            this.btnResetFilter.UseVisualStyleBackColor = true;
            this.btnResetFilter.Click += new System.EventHandler(this.btnResetFilter_Click);
            // 
            // grpMissionRecords
            // 
            this.grpMissionRecords.Controls.Add(this.dgvMissionReports);
            this.grpMissionRecords.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.grpMissionRecords.Location = new System.Drawing.Point(30, 450);
            this.grpMissionRecords.Name = "grpMissionRecords";
            this.grpMissionRecords.Size = new System.Drawing.Size(1230, 270);
            this.grpMissionRecords.TabIndex = 6;
            this.grpMissionRecords.TabStop = false;
            this.grpMissionRecords.Text = "Mission Records";
            // 
            // dgvMissionReports
            // 
            this.dgvMissionReports.AllowUserToAddRows = false;
            this.dgvMissionReports.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMissionReports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMissionReports.Location = new System.Drawing.Point(24, 38);
            this.dgvMissionReports.MultiSelect = false;
            this.dgvMissionReports.Name = "dgvMissionReports";
            this.dgvMissionReports.ReadOnly = true;
            this.dgvMissionReports.RowHeadersVisible = false;
            this.dgvMissionReports.RowHeadersWidth = 62;
            this.dgvMissionReports.RowTemplate.Height = 28;
            this.dgvMissionReports.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMissionReports.Size = new System.Drawing.Size(1200, 220);
            this.dgvMissionReports.TabIndex = 0;
            this.dgvMissionReports.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMissionReports_CellClick);
            // 
            // grpMissionDetails
            // 
            this.grpMissionDetails.Controls.Add(this.lblOutpostValue);
            this.grpMissionDetails.Controls.Add(this.lblPlannerValue);
            this.grpMissionDetails.Controls.Add(this.lblCelestialBodyValue);
            this.grpMissionDetails.Controls.Add(this.lblLaunchpadValue);
            this.grpMissionDetails.Controls.Add(this.lblSpacecraftValue);
            this.grpMissionDetails.Controls.Add(this.lblMissionNameValue);
            this.grpMissionDetails.Controls.Add(this.lblMissionCodeValue);
            this.grpMissionDetails.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.grpMissionDetails.Location = new System.Drawing.Point(30, 748);
            this.grpMissionDetails.Name = "grpMissionDetails";
            this.grpMissionDetails.Size = new System.Drawing.Size(1230, 105);
            this.grpMissionDetails.TabIndex = 7;
            this.grpMissionDetails.TabStop = false;
            this.grpMissionDetails.Text = "Selected Mission Details";
            // 
            // lblOutpostValue
            // 
            this.lblOutpostValue.AutoSize = true;
            this.lblOutpostValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblOutpostValue.Location = new System.Drawing.Point(1076, 47);
            this.lblOutpostValue.Name = "lblOutpostValue";
            this.lblOutpostValue.Size = new System.Drawing.Size(94, 25);
            this.lblOutpostValue.TabIndex = 6;
            this.lblOutpostValue.Text = "Outpost:...";
            // 
            // lblPlannerValue
            // 
            this.lblPlannerValue.AutoSize = true;
            this.lblPlannerValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPlannerValue.Location = new System.Drawing.Point(947, 47);
            this.lblPlannerValue.Name = "lblPlannerValue";
            this.lblPlannerValue.Size = new System.Drawing.Size(90, 25);
            this.lblPlannerValue.TabIndex = 5;
            this.lblPlannerValue.Text = "Planner:....";
            // 
            // lblCelestialBodyValue
            // 
            this.lblCelestialBodyValue.AutoSize = true;
            this.lblCelestialBodyValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCelestialBodyValue.Location = new System.Drawing.Point(759, 47);
            this.lblCelestialBodyValue.Name = "lblCelestialBodyValue";
            this.lblCelestialBodyValue.Size = new System.Drawing.Size(147, 25);
            this.lblCelestialBodyValue.TabIndex = 4;
            this.lblCelestialBodyValue.Text = "Celestial Body: ....";
            // 
            // lblLaunchpadValue
            // 
            this.lblLaunchpadValue.AutoSize = true;
            this.lblLaunchpadValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLaunchpadValue.Location = new System.Drawing.Point(590, 47);
            this.lblLaunchpadValue.Name = "lblLaunchpadValue";
            this.lblLaunchpadValue.Size = new System.Drawing.Size(123, 25);
            this.lblLaunchpadValue.TabIndex = 3;
            this.lblLaunchpadValue.Text = "Launchpad: ....";
            // 
            // lblSpacecraftValue
            // 
            this.lblSpacecraftValue.AutoSize = true;
            this.lblSpacecraftValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSpacecraftValue.Location = new System.Drawing.Point(425, 47);
            this.lblSpacecraftValue.Name = "lblSpacecraftValue";
            this.lblSpacecraftValue.Size = new System.Drawing.Size(121, 25);
            this.lblSpacecraftValue.TabIndex = 2;
            this.lblSpacecraftValue.Text = "SpaceCraft:.....";
            // 
            // lblMissionNameValue
            // 
            this.lblMissionNameValue.AutoSize = true;
            this.lblMissionNameValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMissionNameValue.Location = new System.Drawing.Point(224, 47);
            this.lblMissionNameValue.Name = "lblMissionNameValue";
            this.lblMissionNameValue.Size = new System.Drawing.Size(153, 25);
            this.lblMissionNameValue.TabIndex = 1;
            this.lblMissionNameValue.Text = "Mission Name:......";
            // 
            // lblMissionCodeValue
            // 
            this.lblMissionCodeValue.AutoSize = true;
            this.lblMissionCodeValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMissionCodeValue.Location = new System.Drawing.Point(19, 47);
            this.lblMissionCodeValue.Name = "lblMissionCodeValue";
            this.lblMissionCodeValue.Size = new System.Drawing.Size(164, 25);
            this.lblMissionCodeValue.TabIndex = 0;
            this.lblMissionCodeValue.Text = "Mission Code:..........";
            // 
            // grpCrew
            // 
            this.grpCrew.Controls.Add(this.dgvMissionCrew);
            this.grpCrew.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.grpCrew.Location = new System.Drawing.Point(30, 874);
            this.grpCrew.Name = "grpCrew";
            this.grpCrew.Size = new System.Drawing.Size(1230, 220);
            this.grpCrew.TabIndex = 8;
            this.grpCrew.TabStop = false;
            this.grpCrew.Text = "Assigned Crew";
            // 
            // dgvMissionCrew
            // 
            this.dgvMissionCrew.AllowUserToAddRows = false;
            this.dgvMissionCrew.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMissionCrew.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMissionCrew.Location = new System.Drawing.Point(33, 38);
            this.dgvMissionCrew.MultiSelect = false;
            this.dgvMissionCrew.Name = "dgvMissionCrew";
            this.dgvMissionCrew.ReadOnly = true;
            this.dgvMissionCrew.RowHeadersVisible = false;
            this.dgvMissionCrew.RowHeadersWidth = 62;
            this.dgvMissionCrew.RowTemplate.Height = 28;
            this.dgvMissionCrew.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMissionCrew.Size = new System.Drawing.Size(1150, 160);
            this.dgvMissionCrew.TabIndex = 0;
            // 
            // MissionReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1420, 1170);
            this.Controls.Add(this.grpCrew);
            this.Controls.Add(this.grpMissionDetails);
            this.Controls.Add(this.grpMissionRecords);
            this.Controls.Add(this.btnResetFilter);
            this.Controls.Add(this.btnFilter);
            this.Controls.Add(this.grpFilters);
            this.Controls.Add(this.grpStatistics);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "MissionReportForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mission Reports";
            this.grpStatistics.ResumeLayout(false);
            this.grpStatistics.PerformLayout();
            this.grpFilters.ResumeLayout(false);
            this.grpFilters.PerformLayout();
            this.grpMissionRecords.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMissionReports)).EndInit();
            this.grpMissionDetails.ResumeLayout(false);
            this.grpMissionDetails.PerformLayout();
            this.grpCrew.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMissionCrew)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox grpStatistics;
        private System.Windows.Forms.Label lblTotalMissions;
        private System.Windows.Forms.Label lblCancelledMissions;
        private System.Windows.Forms.Label lblCompletedMissions;
        private System.Windows.Forms.Label lblInProgressMissions;
        private System.Windows.Forms.Label lblScheduledMissions;
        private System.Windows.Forms.Label lblPlannedMissions;
        private System.Windows.Forms.GroupBox grpFilters;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.ComboBox cmbFilterClassification;
        private System.Windows.Forms.ComboBox cmbFilterStatus;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Button btnResetFilter;
        private System.Windows.Forms.GroupBox grpMissionRecords;
        private System.Windows.Forms.DataGridView dgvMissionReports;
        private System.Windows.Forms.GroupBox grpMissionDetails;
        private System.Windows.Forms.Label lblMissionNameValue;
        private System.Windows.Forms.Label lblMissionCodeValue;
        private System.Windows.Forms.Label lblOutpostValue;
        private System.Windows.Forms.Label lblPlannerValue;
        private System.Windows.Forms.Label lblCelestialBodyValue;
        private System.Windows.Forms.Label lblLaunchpadValue;
        private System.Windows.Forms.Label lblSpacecraftValue;
        private System.Windows.Forms.GroupBox grpCrew;
        private System.Windows.Forms.DataGridView dgvMissionCrew;
    }
}