namespace DBapplication
{
    partial class AstronautForm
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
            this.grpSearch = new System.Windows.Forms.GroupBox();
            this.lblSearchName = new System.Windows.Forms.Label();
            this.txtSearchName = new System.Windows.Forms.TextBox();
            this.lblSearchSpec = new System.Windows.Forms.Label();
            this.cmbSearchSpecialization = new System.Windows.Forms.ComboBox();
            this.lblSearchStatus = new System.Windows.Forms.Label();
            this.cmbSearchStatus = new System.Windows.Forms.ComboBox();
            this.lblSearchExp = new System.Windows.Forms.Label();
            this.nudSearchExperience = new System.Windows.Forms.NumericUpDown();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.grpAstronautInfo = new System.Windows.Forms.GroupBox();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblMiddleInitial = new System.Windows.Forms.Label();
            this.txtMiddleInitial = new System.Windows.Forms.TextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblDOB = new System.Windows.Forms.Label();
            this.dtpDOB = new System.Windows.Forms.DateTimePicker();
            this.lblNationality = new System.Windows.Forms.Label();
            this.txtNationality = new System.Windows.Forms.TextBox();
            this.lblExperience = new System.Windows.Forms.Label();
            this.nudExperience = new System.Windows.Forms.NumericUpDown();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblSpecialization = new System.Windows.Forms.Label();
            this.cmbSpecialization = new System.Windows.Forms.ComboBox();
            this.lblQualifications = new System.Windows.Forms.Label();
            this.txtQualifications = new System.Windows.Forms.TextBox();
            this.lblQualHint = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dgvAstronauts = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.nudSearchExperience)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudExperience)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAstronauts)).BeginInit();
            this.grpSearch.SuspendLayout();
            this.grpAstronautInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(700, 52);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Astronaut Management";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSubtitle.Location = new System.Drawing.Point(32, 72);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(800, 28);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Register, edit and search astronauts and their qualifications";
            // 
            // grpSearch
            // 
            this.grpSearch.Location = new System.Drawing.Point(30, 110);
            this.grpSearch.Name = "grpSearch";
            this.grpSearch.Size = new System.Drawing.Size(1040, 130);
            this.grpSearch.TabIndex = 2;
            this.grpSearch.Text = "Search";
            this.grpSearch.TabStop = false;
            this.grpSearch.Controls.Add(this.lblSearchName);
            this.grpSearch.Controls.Add(this.txtSearchName);
            this.grpSearch.Controls.Add(this.lblSearchSpec);
            this.grpSearch.Controls.Add(this.cmbSearchSpecialization);
            this.grpSearch.Controls.Add(this.lblSearchStatus);
            this.grpSearch.Controls.Add(this.cmbSearchStatus);
            this.grpSearch.Controls.Add(this.lblSearchExp);
            this.grpSearch.Controls.Add(this.nudSearchExperience);
            this.grpSearch.Controls.Add(this.btnSearch);
            this.grpSearch.Controls.Add(this.btnReset);
            // 
            // lblSearchName
            // 
            this.lblSearchName.AutoSize = true;
            this.lblSearchName.Location = new System.Drawing.Point(20, 38);
            this.lblSearchName.Name = "lblSearchName";
            this.lblSearchName.Size = new System.Drawing.Size(120, 20);
            this.lblSearchName.TabIndex = 3;
            this.lblSearchName.Text = "Name";
            // 
            // txtSearchName
            // 
            this.txtSearchName.Location = new System.Drawing.Point(110, 34);
            this.txtSearchName.Name = "txtSearchName";
            this.txtSearchName.Size = new System.Drawing.Size(200, 26);
            this.txtSearchName.TabIndex = 4;
            // 
            // lblSearchSpec
            // 
            this.lblSearchSpec.AutoSize = true;
            this.lblSearchSpec.Location = new System.Drawing.Point(330, 38);
            this.lblSearchSpec.Name = "lblSearchSpec";
            this.lblSearchSpec.Size = new System.Drawing.Size(120, 20);
            this.lblSearchSpec.TabIndex = 5;
            this.lblSearchSpec.Text = "Specialization";
            // 
            // cmbSearchSpecialization
            // 
            this.cmbSearchSpecialization.Location = new System.Drawing.Point(460, 34);
            this.cmbSearchSpecialization.Name = "cmbSearchSpecialization";
            this.cmbSearchSpecialization.Size = new System.Drawing.Size(260, 28);
            this.cmbSearchSpecialization.TabIndex = 6;
            this.cmbSearchSpecialization.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSearchSpecialization.FormattingEnabled = true;
            // 
            // lblSearchStatus
            // 
            this.lblSearchStatus.AutoSize = true;
            this.lblSearchStatus.Location = new System.Drawing.Point(20, 83);
            this.lblSearchStatus.Name = "lblSearchStatus";
            this.lblSearchStatus.Size = new System.Drawing.Size(120, 20);
            this.lblSearchStatus.TabIndex = 7;
            this.lblSearchStatus.Text = "Status";
            // 
            // cmbSearchStatus
            // 
            this.cmbSearchStatus.Location = new System.Drawing.Point(110, 79);
            this.cmbSearchStatus.Name = "cmbSearchStatus";
            this.cmbSearchStatus.Size = new System.Drawing.Size(200, 28);
            this.cmbSearchStatus.TabIndex = 8;
            this.cmbSearchStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSearchStatus.FormattingEnabled = true;
            // 
            // lblSearchExp
            // 
            this.lblSearchExp.AutoSize = true;
            this.lblSearchExp.Location = new System.Drawing.Point(330, 83);
            this.lblSearchExp.Name = "lblSearchExp";
            this.lblSearchExp.Size = new System.Drawing.Size(120, 20);
            this.lblSearchExp.TabIndex = 9;
            this.lblSearchExp.Text = "Min. years of experience";
            // 
            // nudSearchExperience
            // 
            this.nudSearchExperience.Location = new System.Drawing.Point(560, 79);
            this.nudSearchExperience.Name = "nudSearchExperience";
            this.nudSearchExperience.Size = new System.Drawing.Size(80, 26);
            this.nudSearchExperience.TabIndex = 10;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(750, 76);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(120, 40);
            this.btnSearch.TabIndex = 11;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(885, 76);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(120, 40);
            this.btnReset.TabIndex = 12;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // grpAstronautInfo
            // 
            this.grpAstronautInfo.Location = new System.Drawing.Point(30, 255);
            this.grpAstronautInfo.Name = "grpAstronautInfo";
            this.grpAstronautInfo.Size = new System.Drawing.Size(1040, 290);
            this.grpAstronautInfo.TabIndex = 13;
            this.grpAstronautInfo.Text = "Astronaut information";
            this.grpAstronautInfo.TabStop = false;
            this.grpAstronautInfo.Controls.Add(this.lblFirstName);
            this.grpAstronautInfo.Controls.Add(this.txtFirstName);
            this.grpAstronautInfo.Controls.Add(this.lblMiddleInitial);
            this.grpAstronautInfo.Controls.Add(this.txtMiddleInitial);
            this.grpAstronautInfo.Controls.Add(this.lblLastName);
            this.grpAstronautInfo.Controls.Add(this.txtLastName);
            this.grpAstronautInfo.Controls.Add(this.lblDOB);
            this.grpAstronautInfo.Controls.Add(this.dtpDOB);
            this.grpAstronautInfo.Controls.Add(this.lblNationality);
            this.grpAstronautInfo.Controls.Add(this.txtNationality);
            this.grpAstronautInfo.Controls.Add(this.lblExperience);
            this.grpAstronautInfo.Controls.Add(this.nudExperience);
            this.grpAstronautInfo.Controls.Add(this.lblStatus);
            this.grpAstronautInfo.Controls.Add(this.cmbStatus);
            this.grpAstronautInfo.Controls.Add(this.lblSpecialization);
            this.grpAstronautInfo.Controls.Add(this.cmbSpecialization);
            this.grpAstronautInfo.Controls.Add(this.lblQualifications);
            this.grpAstronautInfo.Controls.Add(this.txtQualifications);
            this.grpAstronautInfo.Controls.Add(this.lblQualHint);
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Location = new System.Drawing.Point(20, 42);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(120, 20);
            this.lblFirstName.TabIndex = 14;
            this.lblFirstName.Text = "First name";
            // 
            // txtFirstName
            // 
            this.txtFirstName.Location = new System.Drawing.Point(190, 38);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(280, 26);
            this.txtFirstName.TabIndex = 15;
            // 
            // lblMiddleInitial
            // 
            this.lblMiddleInitial.AutoSize = true;
            this.lblMiddleInitial.Location = new System.Drawing.Point(20, 87);
            this.lblMiddleInitial.Name = "lblMiddleInitial";
            this.lblMiddleInitial.Size = new System.Drawing.Size(120, 20);
            this.lblMiddleInitial.TabIndex = 16;
            this.lblMiddleInitial.Text = "Middle initial";
            // 
            // txtMiddleInitial
            // 
            this.txtMiddleInitial.Location = new System.Drawing.Point(190, 83);
            this.txtMiddleInitial.Name = "txtMiddleInitial";
            this.txtMiddleInitial.Size = new System.Drawing.Size(60, 26);
            this.txtMiddleInitial.TabIndex = 17;
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Location = new System.Drawing.Point(20, 132);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(120, 20);
            this.lblLastName.TabIndex = 18;
            this.lblLastName.Text = "Last name";
            // 
            // txtLastName
            // 
            this.txtLastName.Location = new System.Drawing.Point(190, 128);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(280, 26);
            this.txtLastName.TabIndex = 19;
            // 
            // lblDOB
            // 
            this.lblDOB.AutoSize = true;
            this.lblDOB.Location = new System.Drawing.Point(20, 177);
            this.lblDOB.Name = "lblDOB";
            this.lblDOB.Size = new System.Drawing.Size(120, 20);
            this.lblDOB.TabIndex = 20;
            this.lblDOB.Text = "Date of birth";
            // 
            // dtpDOB
            // 
            this.dtpDOB.Location = new System.Drawing.Point(190, 173);
            this.dtpDOB.Name = "dtpDOB";
            this.dtpDOB.Size = new System.Drawing.Size(280, 26);
            this.dtpDOB.TabIndex = 21;
            this.dtpDOB.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            // 
            // lblNationality
            // 
            this.lblNationality.AutoSize = true;
            this.lblNationality.Location = new System.Drawing.Point(20, 222);
            this.lblNationality.Name = "lblNationality";
            this.lblNationality.Size = new System.Drawing.Size(120, 20);
            this.lblNationality.TabIndex = 22;
            this.lblNationality.Text = "Nationality";
            // 
            // txtNationality
            // 
            this.txtNationality.Location = new System.Drawing.Point(190, 218);
            this.txtNationality.Name = "txtNationality";
            this.txtNationality.Size = new System.Drawing.Size(280, 26);
            this.txtNationality.TabIndex = 23;
            // 
            // lblExperience
            // 
            this.lblExperience.AutoSize = true;
            this.lblExperience.Location = new System.Drawing.Point(520, 42);
            this.lblExperience.Name = "lblExperience";
            this.lblExperience.Size = new System.Drawing.Size(120, 20);
            this.lblExperience.TabIndex = 24;
            this.lblExperience.Text = "Years of experience";
            // 
            // nudExperience
            // 
            this.nudExperience.Location = new System.Drawing.Point(740, 38);
            this.nudExperience.Name = "nudExperience";
            this.nudExperience.Size = new System.Drawing.Size(100, 26);
            this.nudExperience.TabIndex = 25;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(520, 87);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(120, 20);
            this.lblStatus.TabIndex = 26;
            this.lblStatus.Text = "Availability";
            // 
            // cmbStatus
            // 
            this.cmbStatus.Location = new System.Drawing.Point(740, 83);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(270, 28);
            this.cmbStatus.TabIndex = 27;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            // 
            // lblSpecialization
            // 
            this.lblSpecialization.AutoSize = true;
            this.lblSpecialization.Location = new System.Drawing.Point(520, 132);
            this.lblSpecialization.Name = "lblSpecialization";
            this.lblSpecialization.Size = new System.Drawing.Size(120, 20);
            this.lblSpecialization.TabIndex = 28;
            this.lblSpecialization.Text = "Specialization";
            // 
            // cmbSpecialization
            // 
            this.cmbSpecialization.Location = new System.Drawing.Point(740, 128);
            this.cmbSpecialization.Name = "cmbSpecialization";
            this.cmbSpecialization.Size = new System.Drawing.Size(270, 28);
            this.cmbSpecialization.TabIndex = 29;
            this.cmbSpecialization.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSpecialization.FormattingEnabled = true;
            // 
            // lblQualifications
            // 
            this.lblQualifications.AutoSize = true;
            this.lblQualifications.Location = new System.Drawing.Point(520, 177);
            this.lblQualifications.Name = "lblQualifications";
            this.lblQualifications.Size = new System.Drawing.Size(120, 20);
            this.lblQualifications.TabIndex = 30;
            this.lblQualifications.Text = "Qualifications";
            // 
            // txtQualifications
            // 
            this.txtQualifications.Location = new System.Drawing.Point(740, 173);
            this.txtQualifications.Name = "txtQualifications";
            this.txtQualifications.Size = new System.Drawing.Size(270, 80);
            this.txtQualifications.TabIndex = 31;
            this.txtQualifications.Multiline = true;
            this.txtQualifications.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            // 
            // lblQualHint
            // 
            this.lblQualHint.AutoSize = true;
            this.lblQualHint.Location = new System.Drawing.Point(520, 262);
            this.lblQualHint.Name = "lblQualHint";
            this.lblQualHint.Size = new System.Drawing.Size(120, 20);
            this.lblQualHint.TabIndex = 32;
            this.lblQualHint.Text = "Separate qualifications with a semicolon ( ; )";
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(30, 560);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(150, 45);
            this.btnAdd.TabIndex = 33;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(200, 560);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(150, 45);
            this.btnUpdate.TabIndex = 34;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(370, 560);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(150, 45);
            this.btnDelete.TabIndex = 35;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(540, 560);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(150, 45);
            this.btnClear.TabIndex = 36;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // dgvAstronauts
            // 
            this.dgvAstronauts.Location = new System.Drawing.Point(30, 625);
            this.dgvAstronauts.Name = "dgvAstronauts";
            this.dgvAstronauts.Size = new System.Drawing.Size(1040, 330);
            this.dgvAstronauts.TabIndex = 37;
            this.dgvAstronauts.AllowUserToAddRows = false;
            this.dgvAstronauts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAstronauts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAstronauts.MultiSelect = false;
            this.dgvAstronauts.ReadOnly = true;
            this.dgvAstronauts.RowHeadersVisible = false;
            this.dgvAstronauts.RowHeadersWidth = 62;
            this.dgvAstronauts.RowTemplate.Height = 28;
            this.dgvAstronauts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAstronauts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAstronauts_CellClick);
            // 
            // AstronautForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1100, 985);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.grpSearch);
            this.Controls.Add(this.grpAstronautInfo);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.dgvAstronauts);
            this.Name = "AstronautForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Astronaut Form";
            this.grpSearch.ResumeLayout(false);
            this.grpSearch.PerformLayout();
            this.grpAstronautInfo.ResumeLayout(false);
            this.grpAstronautInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSearchExperience)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudExperience)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAstronauts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.GroupBox grpSearch;
        private System.Windows.Forms.Label lblSearchName;
        private System.Windows.Forms.TextBox txtSearchName;
        private System.Windows.Forms.Label lblSearchSpec;
        private System.Windows.Forms.ComboBox cmbSearchSpecialization;
        private System.Windows.Forms.Label lblSearchStatus;
        private System.Windows.Forms.ComboBox cmbSearchStatus;
        private System.Windows.Forms.Label lblSearchExp;
        private System.Windows.Forms.NumericUpDown nudSearchExperience;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.GroupBox grpAstronautInfo;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblMiddleInitial;
        private System.Windows.Forms.TextBox txtMiddleInitial;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblDOB;
        private System.Windows.Forms.DateTimePicker dtpDOB;
        private System.Windows.Forms.Label lblNationality;
        private System.Windows.Forms.TextBox txtNationality;
        private System.Windows.Forms.Label lblExperience;
        private System.Windows.Forms.NumericUpDown nudExperience;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblSpecialization;
        private System.Windows.Forms.ComboBox cmbSpecialization;
        private System.Windows.Forms.Label lblQualifications;
        private System.Windows.Forms.TextBox txtQualifications;
        private System.Windows.Forms.Label lblQualHint;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dgvAstronauts;
    }
}