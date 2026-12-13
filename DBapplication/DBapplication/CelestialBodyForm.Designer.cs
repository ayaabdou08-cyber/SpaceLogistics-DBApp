namespace DBapplication
{
    partial class CelestialBodyForm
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
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearchType = new System.Windows.Forms.Label();
            this.cmbSearchType = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.grpBodyInfo = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.lblDistance = new System.Windows.Forms.Label();
            this.nudDistance = new System.Windows.Forms.NumericUpDown();
            this.lblGravity = new System.Windows.Forms.Label();
            this.nudGravity = new System.Windows.Forms.NumericUpDown();
            this.lblAtmosphere = new System.Windows.Forms.Label();
            this.txtAtmosphere = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dgvBodies = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.nudDistance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGravity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBodies)).BeginInit();
            this.grpSearch.SuspendLayout();
            this.grpBodyInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(600, 52);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Celestial Bodies";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSubtitle.Location = new System.Drawing.Point(32, 72);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(800, 28);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Planets, moons, dwarf planets and asteroids that missions can target";
            // 
            // grpSearch
            // 
            this.grpSearch.Location = new System.Drawing.Point(30, 110);
            this.grpSearch.Name = "grpSearch";
            this.grpSearch.Size = new System.Drawing.Size(1040, 90);
            this.grpSearch.TabIndex = 2;
            this.grpSearch.Text = "Search";
            this.grpSearch.TabStop = false;
            this.grpSearch.Controls.Add(this.lblSearch);
            this.grpSearch.Controls.Add(this.txtSearch);
            this.grpSearch.Controls.Add(this.lblSearchType);
            this.grpSearch.Controls.Add(this.cmbSearchType);
            this.grpSearch.Controls.Add(this.btnSearch);
            this.grpSearch.Controls.Add(this.btnReset);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(20, 40);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(120, 20);
            this.lblSearch.TabIndex = 3;
            this.lblSearch.Text = "Name contains";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(170, 36);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(280, 26);
            this.txtSearch.TabIndex = 4;
            // 
            // lblSearchType
            // 
            this.lblSearchType.AutoSize = true;
            this.lblSearchType.Location = new System.Drawing.Point(480, 40);
            this.lblSearchType.Name = "lblSearchType";
            this.lblSearchType.Size = new System.Drawing.Size(120, 20);
            this.lblSearchType.TabIndex = 5;
            this.lblSearchType.Text = "Type";
            // 
            // cmbSearchType
            // 
            this.cmbSearchType.Location = new System.Drawing.Point(540, 36);
            this.cmbSearchType.Name = "cmbSearchType";
            this.cmbSearchType.Size = new System.Drawing.Size(200, 28);
            this.cmbSearchType.TabIndex = 6;
            this.cmbSearchType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSearchType.FormattingEnabled = true;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(780, 28);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(110, 40);
            this.btnSearch.TabIndex = 7;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(905, 28);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(110, 40);
            this.btnReset.TabIndex = 8;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // grpBodyInfo
            // 
            this.grpBodyInfo.Location = new System.Drawing.Point(30, 215);
            this.grpBodyInfo.Name = "grpBodyInfo";
            this.grpBodyInfo.Size = new System.Drawing.Size(1040, 190);
            this.grpBodyInfo.TabIndex = 9;
            this.grpBodyInfo.Text = "Celestial body information";
            this.grpBodyInfo.TabStop = false;
            this.grpBodyInfo.Controls.Add(this.lblName);
            this.grpBodyInfo.Controls.Add(this.txtName);
            this.grpBodyInfo.Controls.Add(this.lblType);
            this.grpBodyInfo.Controls.Add(this.cmbType);
            this.grpBodyInfo.Controls.Add(this.lblDistance);
            this.grpBodyInfo.Controls.Add(this.nudDistance);
            this.grpBodyInfo.Controls.Add(this.lblGravity);
            this.grpBodyInfo.Controls.Add(this.nudGravity);
            this.grpBodyInfo.Controls.Add(this.lblAtmosphere);
            this.grpBodyInfo.Controls.Add(this.txtAtmosphere);
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(20, 42);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(120, 20);
            this.lblName.TabIndex = 10;
            this.lblName.Text = "Name";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(190, 38);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(300, 26);
            this.txtName.TabIndex = 11;
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(540, 42);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(120, 20);
            this.lblType.TabIndex = 12;
            this.lblType.Text = "Type";
            // 
            // cmbType
            // 
            this.cmbType.Location = new System.Drawing.Point(700, 38);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(300, 28);
            this.cmbType.TabIndex = 13;
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.FormattingEnabled = true;
            // 
            // lblDistance
            // 
            this.lblDistance.AutoSize = true;
            this.lblDistance.Location = new System.Drawing.Point(20, 92);
            this.lblDistance.Name = "lblDistance";
            this.lblDistance.Size = new System.Drawing.Size(120, 20);
            this.lblDistance.TabIndex = 14;
            this.lblDistance.Text = "Distance from the Sun (AU)";
            // 
            // nudDistance
            // 
            this.nudDistance.Location = new System.Drawing.Point(290, 88);
            this.nudDistance.Name = "nudDistance";
            this.nudDistance.Size = new System.Drawing.Size(200, 26);
            this.nudDistance.TabIndex = 15;
            // 
            // lblGravity
            // 
            this.lblGravity.AutoSize = true;
            this.lblGravity.Location = new System.Drawing.Point(540, 92);
            this.lblGravity.Name = "lblGravity";
            this.lblGravity.Size = new System.Drawing.Size(120, 20);
            this.lblGravity.TabIndex = 16;
            this.lblGravity.Text = "Surface gravity (m/s2)";
            // 
            // nudGravity
            // 
            this.nudGravity.Location = new System.Drawing.Point(790, 88);
            this.nudGravity.Name = "nudGravity";
            this.nudGravity.Size = new System.Drawing.Size(210, 26);
            this.nudGravity.TabIndex = 17;
            // 
            // lblAtmosphere
            // 
            this.lblAtmosphere.AutoSize = true;
            this.lblAtmosphere.Location = new System.Drawing.Point(20, 142);
            this.lblAtmosphere.Name = "lblAtmosphere";
            this.lblAtmosphere.Size = new System.Drawing.Size(120, 20);
            this.lblAtmosphere.TabIndex = 18;
            this.lblAtmosphere.Text = "Atmosphere";
            // 
            // txtAtmosphere
            // 
            this.txtAtmosphere.Location = new System.Drawing.Point(190, 138);
            this.txtAtmosphere.Name = "txtAtmosphere";
            this.txtAtmosphere.Size = new System.Drawing.Size(810, 26);
            this.txtAtmosphere.TabIndex = 19;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(30, 420);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(150, 45);
            this.btnAdd.TabIndex = 20;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(200, 420);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(150, 45);
            this.btnUpdate.TabIndex = 21;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(370, 420);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(150, 45);
            this.btnDelete.TabIndex = 22;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(540, 420);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(150, 45);
            this.btnClear.TabIndex = 23;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // dgvBodies
            // 
            this.dgvBodies.Location = new System.Drawing.Point(30, 485);
            this.dgvBodies.Name = "dgvBodies";
            this.dgvBodies.Size = new System.Drawing.Size(1040, 340);
            this.dgvBodies.TabIndex = 24;
            this.dgvBodies.AllowUserToAddRows = false;
            this.dgvBodies.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBodies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBodies.MultiSelect = false;
            this.dgvBodies.ReadOnly = true;
            this.dgvBodies.RowHeadersVisible = false;
            this.dgvBodies.RowHeadersWidth = 62;
            this.dgvBodies.RowTemplate.Height = 28;
            this.dgvBodies.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBodies.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBodies_CellClick);
            // 
            // CelestialBodyForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1100, 850);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.grpSearch);
            this.Controls.Add(this.grpBodyInfo);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.dgvBodies);
            this.Name = "CelestialBodyForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Celestial Bodies";
            this.grpSearch.ResumeLayout(false);
            this.grpSearch.PerformLayout();
            this.grpBodyInfo.ResumeLayout(false);
            this.grpBodyInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDistance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGravity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBodies)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.GroupBox grpSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearchType;
        private System.Windows.Forms.ComboBox cmbSearchType;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.GroupBox grpBodyInfo;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Label lblDistance;
        private System.Windows.Forms.NumericUpDown nudDistance;
        private System.Windows.Forms.Label lblGravity;
        private System.Windows.Forms.NumericUpDown nudGravity;
        private System.Windows.Forms.Label lblAtmosphere;
        private System.Windows.Forms.TextBox txtAtmosphere;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dgvBodies;
    }
}
