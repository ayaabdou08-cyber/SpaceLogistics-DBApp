namespace DBapplication
{
    partial class AvailabilityForm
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
            this.grpDates = new System.Windows.Forms.GroupBox();
            this.lblStart = new System.Windows.Forms.Label();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.lblEnd = new System.Windows.Forms.Label();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.chkOnlyAvailable = new System.Windows.Forms.CheckBox();
            this.btnCheck = new System.Windows.Forms.Button();
            this.tabAvailability = new System.Windows.Forms.TabControl();
            this.tabAstronauts = new System.Windows.Forms.TabPage();
            this.lblFilterSpec = new System.Windows.Forms.Label();
            this.cmbFilterSpecialization = new System.Windows.Forms.ComboBox();
            this.dgvAstronauts = new System.Windows.Forms.DataGridView();
            this.tabSpacecraft = new System.Windows.Forms.TabPage();
            this.lblFilterCrew = new System.Windows.Forms.Label();
            this.nudMinCrew = new System.Windows.Forms.NumericUpDown();
            this.lblFilterCargo = new System.Windows.Forms.Label();
            this.nudMinCargo = new System.Windows.Forms.NumericUpDown();
            this.dgvSpacecraft = new System.Windows.Forms.DataGridView();
            this.tabLaunchpads = new System.Windows.Forms.TabPage();
            this.lblFilterPayload = new System.Windows.Forms.Label();
            this.cmbFilterPayload = new System.Windows.Forms.ComboBox();
            this.dgvLaunchpads = new System.Windows.Forms.DataGridView();
            this.lblSummary = new System.Windows.Forms.Label();
            this.lblLegend = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAstronauts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinCrew)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinCargo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSpacecraft)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLaunchpads)).BeginInit();
            this.grpDates.SuspendLayout();
            this.tabAvailability.SuspendLayout();
            this.tabAstronauts.SuspendLayout();
            this.tabSpacecraft.SuspendLayout();
            this.tabLaunchpads.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(700, 52);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Availability Checker";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSubtitle.Location = new System.Drawing.Point(32, 72);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(800, 28);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Find which astronauts, spacecraft and launchpads are free for a period";
            // 
            // grpDates
            // 
            this.grpDates.Location = new System.Drawing.Point(30, 110);
            this.grpDates.Name = "grpDates";
            this.grpDates.Size = new System.Drawing.Size(1040, 90);
            this.grpDates.TabIndex = 2;
            this.grpDates.Text = "Dates to check";
            this.grpDates.TabStop = false;
            this.grpDates.Controls.Add(this.lblStart);
            this.grpDates.Controls.Add(this.dtpStart);
            this.grpDates.Controls.Add(this.lblEnd);
            this.grpDates.Controls.Add(this.dtpEnd);
            this.grpDates.Controls.Add(this.chkOnlyAvailable);
            this.grpDates.Controls.Add(this.btnCheck);
            // 
            // lblStart
            // 
            this.lblStart.AutoSize = true;
            this.lblStart.Location = new System.Drawing.Point(20, 42);
            this.lblStart.Name = "lblStart";
            this.lblStart.Size = new System.Drawing.Size(120, 20);
            this.lblStart.TabIndex = 3;
            this.lblStart.Text = "From";
            // 
            // dtpStart
            // 
            this.dtpStart.Location = new System.Drawing.Point(80, 38);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(170, 26);
            this.dtpStart.TabIndex = 4;
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            // 
            // lblEnd
            // 
            this.lblEnd.AutoSize = true;
            this.lblEnd.Location = new System.Drawing.Point(280, 42);
            this.lblEnd.Name = "lblEnd";
            this.lblEnd.Size = new System.Drawing.Size(120, 20);
            this.lblEnd.TabIndex = 5;
            this.lblEnd.Text = "To";
            // 
            // dtpEnd
            // 
            this.dtpEnd.Location = new System.Drawing.Point(320, 38);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Size = new System.Drawing.Size(170, 26);
            this.dtpEnd.TabIndex = 6;
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            // 
            // chkOnlyAvailable
            // 
            this.chkOnlyAvailable.Location = new System.Drawing.Point(520, 38);
            this.chkOnlyAvailable.Name = "chkOnlyAvailable";
            this.chkOnlyAvailable.Size = new System.Drawing.Size(220, 24);
            this.chkOnlyAvailable.TabIndex = 7;
            this.chkOnlyAvailable.Text = "Show only available";
            this.chkOnlyAvailable.AutoSize = true;
            this.chkOnlyAvailable.UseVisualStyleBackColor = true;
            // 
            // btnCheck
            // 
            this.btnCheck.Location = new System.Drawing.Point(780, 28);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(230, 45);
            this.btnCheck.TabIndex = 8;
            this.btnCheck.Text = "Check availability";
            this.btnCheck.UseVisualStyleBackColor = true;
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            // 
            // tabAvailability
            // 
            this.tabAvailability.Location = new System.Drawing.Point(30, 215);
            this.tabAvailability.Name = "tabAvailability";
            this.tabAvailability.Size = new System.Drawing.Size(1026, 411);
            this.tabAvailability.TabIndex = 9;
            this.tabAvailability.SelectedIndex = 0;
            this.tabAvailability.Controls.Add(this.tabAstronauts);
            this.tabAvailability.Controls.Add(this.tabSpacecraft);
            this.tabAvailability.Controls.Add(this.tabLaunchpads);
            // 
            // tabAstronauts
            // 
            this.tabAstronauts.Location = new System.Drawing.Point(4, 29);
            this.tabAstronauts.Name = "tabAstronauts";
            this.tabAstronauts.Padding = new System.Windows.Forms.Padding(3);
            this.tabAstronauts.Size = new System.Drawing.Size(1018, 374);
            this.tabAstronauts.TabIndex = 10;
            this.tabAstronauts.Text = "Astronauts";
            this.tabAstronauts.UseVisualStyleBackColor = true;
            this.tabAstronauts.Controls.Add(this.lblFilterSpec);
            this.tabAstronauts.Controls.Add(this.cmbFilterSpecialization);
            this.tabAstronauts.Controls.Add(this.dgvAstronauts);
            // 
            // lblFilterSpec
            // 
            this.lblFilterSpec.AutoSize = true;
            this.lblFilterSpec.Location = new System.Drawing.Point(15, 18);
            this.lblFilterSpec.Name = "lblFilterSpec";
            this.lblFilterSpec.Size = new System.Drawing.Size(120, 20);
            this.lblFilterSpec.TabIndex = 11;
            this.lblFilterSpec.Text = "Specialization";
            // 
            // cmbFilterSpecialization
            // 
            this.cmbFilterSpecialization.Location = new System.Drawing.Point(150, 14);
            this.cmbFilterSpecialization.Name = "cmbFilterSpecialization";
            this.cmbFilterSpecialization.Size = new System.Drawing.Size(280, 28);
            this.cmbFilterSpecialization.TabIndex = 12;
            this.cmbFilterSpecialization.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterSpecialization.FormattingEnabled = true;
            // 
            // dgvAstronauts
            // 
            this.dgvAstronauts.Location = new System.Drawing.Point(15, 60);
            this.dgvAstronauts.Name = "dgvAstronauts";
            this.dgvAstronauts.Size = new System.Drawing.Size(990, 300);
            this.dgvAstronauts.TabIndex = 13;
            this.dgvAstronauts.AllowUserToAddRows = false;
            this.dgvAstronauts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAstronauts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAstronauts.MultiSelect = false;
            this.dgvAstronauts.ReadOnly = true;
            this.dgvAstronauts.RowHeadersVisible = false;
            this.dgvAstronauts.RowHeadersWidth = 62;
            this.dgvAstronauts.RowTemplate.Height = 28;
            this.dgvAstronauts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAstronauts.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvAstronauts_DataBindingComplete);
            // 
            // tabSpacecraft
            // 
            this.tabSpacecraft.Location = new System.Drawing.Point(4, 29);
            this.tabSpacecraft.Name = "tabSpacecraft";
            this.tabSpacecraft.Padding = new System.Windows.Forms.Padding(3);
            this.tabSpacecraft.Size = new System.Drawing.Size(1018, 374);
            this.tabSpacecraft.TabIndex = 14;
            this.tabSpacecraft.Text = "Spacecraft";
            this.tabSpacecraft.UseVisualStyleBackColor = true;
            this.tabSpacecraft.Controls.Add(this.lblFilterCrew);
            this.tabSpacecraft.Controls.Add(this.nudMinCrew);
            this.tabSpacecraft.Controls.Add(this.lblFilterCargo);
            this.tabSpacecraft.Controls.Add(this.nudMinCargo);
            this.tabSpacecraft.Controls.Add(this.dgvSpacecraft);
            // 
            // lblFilterCrew
            // 
            this.lblFilterCrew.AutoSize = true;
            this.lblFilterCrew.Location = new System.Drawing.Point(15, 18);
            this.lblFilterCrew.Name = "lblFilterCrew";
            this.lblFilterCrew.Size = new System.Drawing.Size(120, 20);
            this.lblFilterCrew.TabIndex = 15;
            this.lblFilterCrew.Text = "Min. crew seats";
            // 
            // nudMinCrew
            // 
            this.nudMinCrew.Location = new System.Drawing.Point(165, 14);
            this.nudMinCrew.Name = "nudMinCrew";
            this.nudMinCrew.Size = new System.Drawing.Size(90, 26);
            this.nudMinCrew.TabIndex = 16;
            // 
            // lblFilterCargo
            // 
            this.lblFilterCargo.AutoSize = true;
            this.lblFilterCargo.Location = new System.Drawing.Point(300, 18);
            this.lblFilterCargo.Name = "lblFilterCargo";
            this.lblFilterCargo.Size = new System.Drawing.Size(120, 20);
            this.lblFilterCargo.TabIndex = 17;
            this.lblFilterCargo.Text = "Min. cargo (kg)";
            // 
            // nudMinCargo
            // 
            this.nudMinCargo.Location = new System.Drawing.Point(445, 14);
            this.nudMinCargo.Name = "nudMinCargo";
            this.nudMinCargo.Size = new System.Drawing.Size(140, 26);
            this.nudMinCargo.TabIndex = 18;
            // 
            // dgvSpacecraft
            // 
            this.dgvSpacecraft.Location = new System.Drawing.Point(15, 60);
            this.dgvSpacecraft.Name = "dgvSpacecraft";
            this.dgvSpacecraft.Size = new System.Drawing.Size(990, 300);
            this.dgvSpacecraft.TabIndex = 19;
            this.dgvSpacecraft.AllowUserToAddRows = false;
            this.dgvSpacecraft.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSpacecraft.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSpacecraft.MultiSelect = false;
            this.dgvSpacecraft.ReadOnly = true;
            this.dgvSpacecraft.RowHeadersVisible = false;
            this.dgvSpacecraft.RowHeadersWidth = 62;
            this.dgvSpacecraft.RowTemplate.Height = 28;
            this.dgvSpacecraft.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSpacecraft.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvSpacecraft_DataBindingComplete);
            // 
            // tabLaunchpads
            // 
            this.tabLaunchpads.Location = new System.Drawing.Point(4, 29);
            this.tabLaunchpads.Name = "tabLaunchpads";
            this.tabLaunchpads.Padding = new System.Windows.Forms.Padding(3);
            this.tabLaunchpads.Size = new System.Drawing.Size(1018, 374);
            this.tabLaunchpads.TabIndex = 20;
            this.tabLaunchpads.Text = "Launchpads";
            this.tabLaunchpads.UseVisualStyleBackColor = true;
            this.tabLaunchpads.Controls.Add(this.lblFilterPayload);
            this.tabLaunchpads.Controls.Add(this.cmbFilterPayload);
            this.tabLaunchpads.Controls.Add(this.dgvLaunchpads);
            // 
            // lblFilterPayload
            // 
            this.lblFilterPayload.AutoSize = true;
            this.lblFilterPayload.Location = new System.Drawing.Point(15, 18);
            this.lblFilterPayload.Name = "lblFilterPayload";
            this.lblFilterPayload.Size = new System.Drawing.Size(120, 20);
            this.lblFilterPayload.TabIndex = 21;
            this.lblFilterPayload.Text = "Min. payload class";
            // 
            // cmbFilterPayload
            // 
            this.cmbFilterPayload.Location = new System.Drawing.Point(190, 14);
            this.cmbFilterPayload.Name = "cmbFilterPayload";
            this.cmbFilterPayload.Size = new System.Drawing.Size(220, 28);
            this.cmbFilterPayload.TabIndex = 22;
            this.cmbFilterPayload.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterPayload.FormattingEnabled = true;
            // 
            // dgvLaunchpads
            // 
            this.dgvLaunchpads.Location = new System.Drawing.Point(15, 60);
            this.dgvLaunchpads.Name = "dgvLaunchpads";
            this.dgvLaunchpads.Size = new System.Drawing.Size(990, 300);
            this.dgvLaunchpads.TabIndex = 23;
            this.dgvLaunchpads.AllowUserToAddRows = false;
            this.dgvLaunchpads.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLaunchpads.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLaunchpads.MultiSelect = false;
            this.dgvLaunchpads.ReadOnly = true;
            this.dgvLaunchpads.RowHeadersVisible = false;
            this.dgvLaunchpads.RowHeadersWidth = 62;
            this.dgvLaunchpads.RowTemplate.Height = 28;
            this.dgvLaunchpads.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLaunchpads.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvLaunchpads_DataBindingComplete);
            // 
            // lblSummary
            // 
            this.lblSummary.AutoSize = true;
            this.lblSummary.Location = new System.Drawing.Point(30, 640);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(120, 20);
            this.lblSummary.TabIndex = 24;
            this.lblSummary.Text = "";
            // 
            // lblLegend
            // 
            this.lblLegend.AutoSize = true;
            this.lblLegend.Location = new System.Drawing.Point(30, 670);
            this.lblLegend.Name = "lblLegend";
            this.lblLegend.Size = new System.Drawing.Size(120, 20);
            this.lblLegend.TabIndex = 25;
            this.lblLegend.Text = "Green = available for these dates     Red = not available (the reason is shown)";
            // 
            // AvailabilityForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1100, 720);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.grpDates);
            this.Controls.Add(this.tabAvailability);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.lblLegend);
            this.Name = "AvailabilityForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Availability Form";
            this.grpDates.ResumeLayout(false);
            this.grpDates.PerformLayout();
            this.tabAvailability.ResumeLayout(false);
            this.tabAstronauts.ResumeLayout(false);
            this.tabAstronauts.PerformLayout();
            this.tabSpacecraft.ResumeLayout(false);
            this.tabSpacecraft.PerformLayout();
            this.tabLaunchpads.ResumeLayout(false);
            this.tabLaunchpads.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAstronauts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinCrew)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinCargo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSpacecraft)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLaunchpads)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.GroupBox grpDates;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.CheckBox chkOnlyAvailable;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.TabControl tabAvailability;
        private System.Windows.Forms.TabPage tabAstronauts;
        private System.Windows.Forms.Label lblFilterSpec;
        private System.Windows.Forms.ComboBox cmbFilterSpecialization;
        private System.Windows.Forms.DataGridView dgvAstronauts;
        private System.Windows.Forms.TabPage tabSpacecraft;
        private System.Windows.Forms.Label lblFilterCrew;
        private System.Windows.Forms.NumericUpDown nudMinCrew;
        private System.Windows.Forms.Label lblFilterCargo;
        private System.Windows.Forms.NumericUpDown nudMinCargo;
        private System.Windows.Forms.DataGridView dgvSpacecraft;
        private System.Windows.Forms.TabPage tabLaunchpads;
        private System.Windows.Forms.Label lblFilterPayload;
        private System.Windows.Forms.ComboBox cmbFilterPayload;
        private System.Windows.Forms.DataGridView dgvLaunchpads;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.Label lblLegend;
    }
}