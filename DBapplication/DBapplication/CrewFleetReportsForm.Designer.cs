namespace DBapplication
{
    partial class CrewFleetReportsForm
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
            this.btnExport = new System.Windows.Forms.Button();
            this.tabReports = new System.Windows.Forms.TabControl();
            this.tabRosterBySpec = new System.Windows.Forms.TabPage();
            this.dgvRosterBySpec = new System.Windows.Forms.DataGridView();
            this.tabRoster = new System.Windows.Forms.TabPage();
            this.dgvRoster = new System.Windows.Forms.DataGridView();
            this.tabFleet = new System.Windows.Forms.TabPage();
            this.dgvFleet = new System.Windows.Forms.DataGridView();
            this.tabPads = new System.Windows.Forms.TabPage();
            this.dgvPads = new System.Windows.Forms.DataGridView();
            this.tabSummary = new System.Windows.Forms.TabPage();
            this.dgvSummary = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRosterBySpec)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRoster)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFleet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPads)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSummary)).BeginInit();
            this.tabReports.SuspendLayout();
            this.tabRosterBySpec.SuspendLayout();
            this.tabRoster.SuspendLayout();
            this.tabFleet.SuspendLayout();
            this.tabPads.SuspendLayout();
            this.tabSummary.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(700, 52);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Crew and Fleet Reports";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSubtitle.Location = new System.Drawing.Point(32, 72);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(800, 28);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Astronaut roster by specialization and experience, fleet and launchpad status";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(30, 115);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(150, 45);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(200, 115);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(190, 45);
            this.btnExport.TabIndex = 3;
            this.btnExport.Text = "Export to CSV";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // tabReports
            // 
            this.tabReports.Location = new System.Drawing.Point(30, 175);
            this.tabReports.Name = "tabReports";
            this.tabReports.Size = new System.Drawing.Size(1026, 560);
            this.tabReports.TabIndex = 4;
            this.tabReports.SelectedIndex = 0;
            this.tabReports.Controls.Add(this.tabRosterBySpec);
            this.tabReports.Controls.Add(this.tabRoster);
            this.tabReports.Controls.Add(this.tabFleet);
            this.tabReports.Controls.Add(this.tabPads);
            this.tabReports.Controls.Add(this.tabSummary);
            // 
            // tabRosterBySpec
            // 
            this.tabRosterBySpec.Location = new System.Drawing.Point(4, 29);
            this.tabRosterBySpec.Name = "tabRosterBySpec";
            this.tabRosterBySpec.Padding = new System.Windows.Forms.Padding(3);
            this.tabRosterBySpec.Size = new System.Drawing.Size(1018, 523);
            this.tabRosterBySpec.TabIndex = 5;
            this.tabRosterBySpec.Text = "Roster by specialization";
            this.tabRosterBySpec.UseVisualStyleBackColor = true;
            this.tabRosterBySpec.Controls.Add(this.dgvRosterBySpec);
            // 
            // dgvRosterBySpec
            // 
            this.dgvRosterBySpec.Location = new System.Drawing.Point(6, 6);
            this.dgvRosterBySpec.Name = "dgvRosterBySpec";
            this.dgvRosterBySpec.Size = new System.Drawing.Size(1006, 508);
            this.dgvRosterBySpec.TabIndex = 6;
            this.dgvRosterBySpec.AllowUserToAddRows = false;
            this.dgvRosterBySpec.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRosterBySpec.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRosterBySpec.MultiSelect = false;
            this.dgvRosterBySpec.ReadOnly = true;
            this.dgvRosterBySpec.RowHeadersVisible = false;
            this.dgvRosterBySpec.RowHeadersWidth = 62;
            this.dgvRosterBySpec.RowTemplate.Height = 28;
            this.dgvRosterBySpec.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // tabRoster
            // 
            this.tabRoster.Location = new System.Drawing.Point(4, 29);
            this.tabRoster.Name = "tabRoster";
            this.tabRoster.Padding = new System.Windows.Forms.Padding(3);
            this.tabRoster.Size = new System.Drawing.Size(1018, 523);
            this.tabRoster.TabIndex = 7;
            this.tabRoster.Text = "Astronaut roster";
            this.tabRoster.UseVisualStyleBackColor = true;
            this.tabRoster.Controls.Add(this.dgvRoster);
            // 
            // dgvRoster
            // 
            this.dgvRoster.Location = new System.Drawing.Point(6, 6);
            this.dgvRoster.Name = "dgvRoster";
            this.dgvRoster.Size = new System.Drawing.Size(1006, 508);
            this.dgvRoster.TabIndex = 8;
            this.dgvRoster.AllowUserToAddRows = false;
            this.dgvRoster.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRoster.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRoster.MultiSelect = false;
            this.dgvRoster.ReadOnly = true;
            this.dgvRoster.RowHeadersVisible = false;
            this.dgvRoster.RowHeadersWidth = 62;
            this.dgvRoster.RowTemplate.Height = 28;
            this.dgvRoster.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // tabFleet
            // 
            this.tabFleet.Location = new System.Drawing.Point(4, 29);
            this.tabFleet.Name = "tabFleet";
            this.tabFleet.Padding = new System.Windows.Forms.Padding(3);
            this.tabFleet.Size = new System.Drawing.Size(1018, 523);
            this.tabFleet.TabIndex = 9;
            this.tabFleet.Text = "Fleet status";
            this.tabFleet.UseVisualStyleBackColor = true;
            this.tabFleet.Controls.Add(this.dgvFleet);
            // 
            // dgvFleet
            // 
            this.dgvFleet.Location = new System.Drawing.Point(6, 6);
            this.dgvFleet.Name = "dgvFleet";
            this.dgvFleet.Size = new System.Drawing.Size(1006, 508);
            this.dgvFleet.TabIndex = 10;
            this.dgvFleet.AllowUserToAddRows = false;
            this.dgvFleet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFleet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFleet.MultiSelect = false;
            this.dgvFleet.ReadOnly = true;
            this.dgvFleet.RowHeadersVisible = false;
            this.dgvFleet.RowHeadersWidth = 62;
            this.dgvFleet.RowTemplate.Height = 28;
            this.dgvFleet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // tabPads
            // 
            this.tabPads.Location = new System.Drawing.Point(4, 29);
            this.tabPads.Name = "tabPads";
            this.tabPads.Padding = new System.Windows.Forms.Padding(3);
            this.tabPads.Size = new System.Drawing.Size(1018, 523);
            this.tabPads.TabIndex = 11;
            this.tabPads.Text = "Launchpad utilization";
            this.tabPads.UseVisualStyleBackColor = true;
            this.tabPads.Controls.Add(this.dgvPads);
            // 
            // dgvPads
            // 
            this.dgvPads.Location = new System.Drawing.Point(6, 6);
            this.dgvPads.Name = "dgvPads";
            this.dgvPads.Size = new System.Drawing.Size(1006, 508);
            this.dgvPads.TabIndex = 12;
            this.dgvPads.AllowUserToAddRows = false;
            this.dgvPads.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPads.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPads.MultiSelect = false;
            this.dgvPads.ReadOnly = true;
            this.dgvPads.RowHeadersVisible = false;
            this.dgvPads.RowHeadersWidth = 62;
            this.dgvPads.RowTemplate.Height = 28;
            this.dgvPads.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // tabSummary
            // 
            this.tabSummary.Location = new System.Drawing.Point(4, 29);
            this.tabSummary.Name = "tabSummary";
            this.tabSummary.Padding = new System.Windows.Forms.Padding(3);
            this.tabSummary.Size = new System.Drawing.Size(1018, 523);
            this.tabSummary.TabIndex = 13;
            this.tabSummary.Text = "Status summary";
            this.tabSummary.UseVisualStyleBackColor = true;
            this.tabSummary.Controls.Add(this.dgvSummary);
            // 
            // dgvSummary
            // 
            this.dgvSummary.Location = new System.Drawing.Point(6, 6);
            this.dgvSummary.Name = "dgvSummary";
            this.dgvSummary.Size = new System.Drawing.Size(1006, 508);
            this.dgvSummary.TabIndex = 14;
            this.dgvSummary.AllowUserToAddRows = false;
            this.dgvSummary.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSummary.MultiSelect = false;
            this.dgvSummary.ReadOnly = true;
            this.dgvSummary.RowHeadersVisible = false;
            this.dgvSummary.RowHeadersWidth = 62;
            this.dgvSummary.RowTemplate.Height = 28;
            this.dgvSummary.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // CrewFleetReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1100, 760);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.tabReports);
            this.Name = "CrewFleetReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Crew and Fleet Reports";
            this.tabReports.ResumeLayout(false);
            this.tabRosterBySpec.ResumeLayout(false);
            this.tabRosterBySpec.PerformLayout();
            this.tabRoster.ResumeLayout(false);
            this.tabRoster.PerformLayout();
            this.tabFleet.ResumeLayout(false);
            this.tabFleet.PerformLayout();
            this.tabPads.ResumeLayout(false);
            this.tabPads.PerformLayout();
            this.tabSummary.ResumeLayout(false);
            this.tabSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRosterBySpec)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRoster)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFleet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPads)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSummary)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.TabControl tabReports;
        private System.Windows.Forms.TabPage tabRosterBySpec;
        private System.Windows.Forms.DataGridView dgvRosterBySpec;
        private System.Windows.Forms.TabPage tabRoster;
        private System.Windows.Forms.DataGridView dgvRoster;
        private System.Windows.Forms.TabPage tabFleet;
        private System.Windows.Forms.DataGridView dgvFleet;
        private System.Windows.Forms.TabPage tabPads;
        private System.Windows.Forms.DataGridView dgvPads;
        private System.Windows.Forms.TabPage tabSummary;
        private System.Windows.Forms.DataGridView dgvSummary;
    }
}