namespace DBapplication
{
    partial class LifeSupportForm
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
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.lblFilterOutpost = new System.Windows.Forms.Label();
            this.cmbFilterOutpost = new System.Windows.Forms.ComboBox();
            this.chkAlertsOnly = new System.Windows.Forms.CheckBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.grpReading = new System.Windows.Forms.GroupBox();
            this.lblOutpost = new System.Windows.Forms.Label();
            this.cmbOutpost = new System.Windows.Forms.ComboBox();
            this.lblOxygen = new System.Windows.Forms.Label();
            this.nudOxygen = new System.Windows.Forms.NumericUpDown();
            this.lblPressure = new System.Windows.Forms.Label();
            this.nudPressure = new System.Windows.Forms.NumericUpDown();
            this.lblTemperature = new System.Windows.Forms.Label();
            this.nudTemperature = new System.Windows.Forms.NumericUpDown();
            this.lblWater = new System.Windows.Forms.Label();
            this.nudWater = new System.Windows.Forms.NumericUpDown();
            this.lblRanges = new System.Windows.Forms.Label();
            this.btnAddReading = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblSummary = new System.Windows.Forms.Label();
            this.dgvLogs = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.nudOxygen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPressure)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTemperature)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWater)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLogs)).BeginInit();
            this.grpFilter.SuspendLayout();
            this.grpReading.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(700, 52);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Life-Support Monitoring";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSubtitle.Location = new System.Drawing.Point(32, 72);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(800, 28);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Record life-support readings; the database raises the alert flag automatically";
            // 
            // grpFilter
            // 
            this.grpFilter.Location = new System.Drawing.Point(30, 110);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Size = new System.Drawing.Size(1040, 90);
            this.grpFilter.TabIndex = 2;
            this.grpFilter.Text = "Show readings";
            this.grpFilter.TabStop = false;
            this.grpFilter.Controls.Add(this.lblFilterOutpost);
            this.grpFilter.Controls.Add(this.cmbFilterOutpost);
            this.grpFilter.Controls.Add(this.chkAlertsOnly);
            this.grpFilter.Controls.Add(this.btnSearch);
            this.grpFilter.Controls.Add(this.btnReset);
            // 
            // lblFilterOutpost
            // 
            this.lblFilterOutpost.AutoSize = true;
            this.lblFilterOutpost.Location = new System.Drawing.Point(20, 38);
            this.lblFilterOutpost.Name = "lblFilterOutpost";
            this.lblFilterOutpost.Size = new System.Drawing.Size(120, 20);
            this.lblFilterOutpost.TabIndex = 3;
            this.lblFilterOutpost.Text = "Outpost";
            // 
            // cmbFilterOutpost
            // 
            this.cmbFilterOutpost.Location = new System.Drawing.Point(110, 34);
            this.cmbFilterOutpost.Name = "cmbFilterOutpost";
            this.cmbFilterOutpost.Size = new System.Drawing.Size(340, 28);
            this.cmbFilterOutpost.TabIndex = 4;
            this.cmbFilterOutpost.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterOutpost.FormattingEnabled = true;
            // 
            // chkAlertsOnly
            // 
            this.chkAlertsOnly.AutoSize = true;
            this.chkAlertsOnly.Location = new System.Drawing.Point(480, 36);
            this.chkAlertsOnly.Name = "chkAlertsOnly";
            this.chkAlertsOnly.Size = new System.Drawing.Size(200, 24);
            this.chkAlertsOnly.TabIndex = 5;
            this.chkAlertsOnly.Text = "Alerts only";
            this.chkAlertsOnly.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(750, 24);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(120, 40);
            this.btnSearch.TabIndex = 6;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(890, 24);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(120, 40);
            this.btnReset.TabIndex = 7;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // grpReading
            // 
            this.grpReading.Location = new System.Drawing.Point(30, 215);
            this.grpReading.Name = "grpReading";
            this.grpReading.Size = new System.Drawing.Size(1040, 230);
            this.grpReading.TabIndex = 8;
            this.grpReading.Text = "New reading";
            this.grpReading.TabStop = false;
            this.grpReading.Controls.Add(this.lblOutpost);
            this.grpReading.Controls.Add(this.cmbOutpost);
            this.grpReading.Controls.Add(this.lblOxygen);
            this.grpReading.Controls.Add(this.nudOxygen);
            this.grpReading.Controls.Add(this.lblPressure);
            this.grpReading.Controls.Add(this.nudPressure);
            this.grpReading.Controls.Add(this.lblTemperature);
            this.grpReading.Controls.Add(this.nudTemperature);
            this.grpReading.Controls.Add(this.lblWater);
            this.grpReading.Controls.Add(this.nudWater);
            this.grpReading.Controls.Add(this.lblRanges);
            // 
            // lblOutpost
            // 
            this.lblOutpost.AutoSize = true;
            this.lblOutpost.Location = new System.Drawing.Point(20, 38);
            this.lblOutpost.Name = "lblOutpost";
            this.lblOutpost.Size = new System.Drawing.Size(120, 20);
            this.lblOutpost.TabIndex = 9;
            this.lblOutpost.Text = "Outpost";
            // 
            // cmbOutpost
            // 
            this.cmbOutpost.Location = new System.Drawing.Point(190, 34);
            this.cmbOutpost.Name = "cmbOutpost";
            this.cmbOutpost.Size = new System.Drawing.Size(300, 28);
            this.cmbOutpost.TabIndex = 10;
            this.cmbOutpost.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOutpost.FormattingEnabled = true;
            // 
            // lblOxygen
            // 
            this.lblOxygen.AutoSize = true;
            this.lblOxygen.Location = new System.Drawing.Point(20, 83);
            this.lblOxygen.Name = "lblOxygen";
            this.lblOxygen.Size = new System.Drawing.Size(120, 20);
            this.lblOxygen.TabIndex = 11;
            this.lblOxygen.Text = "Oxygen level (%)";
            // 
            // nudOxygen
            // 
            this.nudOxygen.Location = new System.Drawing.Point(190, 79);
            this.nudOxygen.Name = "nudOxygen";
            this.nudOxygen.Size = new System.Drawing.Size(120, 26);
            this.nudOxygen.TabIndex = 12;
            this.nudOxygen.DecimalPlaces = 2;
            // 
            // lblPressure
            // 
            this.lblPressure.AutoSize = true;
            this.lblPressure.Location = new System.Drawing.Point(20, 128);
            this.lblPressure.Name = "lblPressure";
            this.lblPressure.Size = new System.Drawing.Size(120, 20);
            this.lblPressure.TabIndex = 13;
            this.lblPressure.Text = "Pressure (kPa)";
            // 
            // nudPressure
            // 
            this.nudPressure.Location = new System.Drawing.Point(190, 124);
            this.nudPressure.Name = "nudPressure";
            this.nudPressure.Size = new System.Drawing.Size(120, 26);
            this.nudPressure.TabIndex = 14;
            this.nudPressure.DecimalPlaces = 2;
            // 
            // lblTemperature
            // 
            this.lblTemperature.AutoSize = true;
            this.lblTemperature.Location = new System.Drawing.Point(540, 38);
            this.lblTemperature.Name = "lblTemperature";
            this.lblTemperature.Size = new System.Drawing.Size(120, 20);
            this.lblTemperature.TabIndex = 15;
            this.lblTemperature.Text = "Temperature (C)";
            // 
            // nudTemperature
            // 
            this.nudTemperature.Location = new System.Drawing.Point(740, 34);
            this.nudTemperature.Name = "nudTemperature";
            this.nudTemperature.Size = new System.Drawing.Size(120, 26);
            this.nudTemperature.TabIndex = 16;
            this.nudTemperature.DecimalPlaces = 2;
            // 
            // lblWater
            // 
            this.lblWater.AutoSize = true;
            this.lblWater.Location = new System.Drawing.Point(540, 83);
            this.lblWater.Name = "lblWater";
            this.lblWater.Size = new System.Drawing.Size(120, 20);
            this.lblWater.TabIndex = 17;
            this.lblWater.Text = "Water (liters)";
            // 
            // nudWater
            // 
            this.nudWater.Location = new System.Drawing.Point(740, 79);
            this.nudWater.Name = "nudWater";
            this.nudWater.Size = new System.Drawing.Size(160, 26);
            this.nudWater.TabIndex = 18;
            this.nudWater.DecimalPlaces = 2;
            this.nudWater.ThousandsSeparator = true;
            // 
            // lblRanges
            // 
            this.lblRanges.AutoSize = true;
            this.lblRanges.Location = new System.Drawing.Point(20, 173);
            this.lblRanges.Name = "lblRanges";
            this.lblRanges.Size = new System.Drawing.Size(120, 20);
            this.lblRanges.TabIndex = 19;
            this.lblRanges.Text = "Safe range: oxygen 19.5 - 23.5 %, pressure 95 - 106 kPa, temperature 18 - 27 C, water at least 500 L";
            // 
            // btnAddReading
            // 
            this.btnAddReading.Location = new System.Drawing.Point(30, 460);
            this.btnAddReading.Name = "btnAddReading";
            this.btnAddReading.Size = new System.Drawing.Size(200, 45);
            this.btnAddReading.TabIndex = 20;
            this.btnAddReading.Text = "Add reading";
            this.btnAddReading.UseVisualStyleBackColor = true;
            this.btnAddReading.Click += new System.EventHandler(this.btnAddReading_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(250, 460);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(150, 45);
            this.btnClear.TabIndex = 21;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblSummary
            // 
            this.lblSummary.AutoSize = true;
            this.lblSummary.Location = new System.Drawing.Point(430, 472);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(400, 20);
            this.lblSummary.TabIndex = 22;
            this.lblSummary.Text = "";
            // 
            // dgvLogs
            // 
            this.dgvLogs.Location = new System.Drawing.Point(30, 525);
            this.dgvLogs.Name = "dgvLogs";
            this.dgvLogs.Size = new System.Drawing.Size(1040, 330);
            this.dgvLogs.TabIndex = 23;
            this.dgvLogs.AllowUserToAddRows = false;
            this.dgvLogs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLogs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLogs.MultiSelect = false;
            this.dgvLogs.ReadOnly = true;
            this.dgvLogs.RowHeadersVisible = false;
            this.dgvLogs.RowHeadersWidth = 62;
            this.dgvLogs.RowTemplate.Height = 28;
            this.dgvLogs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLogs.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvLogs_DataBindingComplete);
            // 
            // LifeSupportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1100, 870);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.grpFilter);
            this.Controls.Add(this.grpReading);
            this.Controls.Add(this.btnAddReading);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.dgvLogs);
            this.Name = "LifeSupportForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Life Support Form";
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            this.grpReading.ResumeLayout(false);
            this.grpReading.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudOxygen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPressure)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTemperature)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWater)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLogs)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.GroupBox grpFilter;
        private System.Windows.Forms.Label lblFilterOutpost;
        private System.Windows.Forms.ComboBox cmbFilterOutpost;
        private System.Windows.Forms.CheckBox chkAlertsOnly;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.GroupBox grpReading;
        private System.Windows.Forms.Label lblOutpost;
        private System.Windows.Forms.ComboBox cmbOutpost;
        private System.Windows.Forms.Label lblOxygen;
        private System.Windows.Forms.NumericUpDown nudOxygen;
        private System.Windows.Forms.Label lblPressure;
        private System.Windows.Forms.NumericUpDown nudPressure;
        private System.Windows.Forms.Label lblTemperature;
        private System.Windows.Forms.NumericUpDown nudTemperature;
        private System.Windows.Forms.Label lblWater;
        private System.Windows.Forms.NumericUpDown nudWater;
        private System.Windows.Forms.Label lblRanges;
        private System.Windows.Forms.Button btnAddReading;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.DataGridView dgvLogs;
    }
}