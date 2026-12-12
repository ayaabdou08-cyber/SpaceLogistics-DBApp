namespace DBapplication
{
    partial class SpacecraftForm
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
            this.lblSearchStatus = new System.Windows.Forms.Label();
            this.cmbSearchStatus = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.grpSpacecraftInfo = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblModelType = new System.Windows.Forms.Label();
            this.cmbModelType = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblCrew = new System.Windows.Forms.Label();
            this.nudCrewCapacity = new System.Windows.Forms.NumericUpDown();
            this.lblCargo = new System.Windows.Forms.Label();
            this.nudCargoCapacity = new System.Windows.Forms.NumericUpDown();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dgvSpacecraft = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.nudCrewCapacity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCargoCapacity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSpacecraft)).BeginInit();
            this.grpSearch.SuspendLayout();
            this.grpSpacecraftInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(700, 52);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Spacecraft Management";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSubtitle.Location = new System.Drawing.Point(32, 72);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(800, 28);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Register and update the fleet";
            // 
            // grpSearch
            // 
            this.grpSearch.Location = new System.Drawing.Point(30, 110);
            this.grpSearch.Name = "grpSearch";
            this.grpSearch.Size = new System.Drawing.Size(1040, 90);
            this.grpSearch.TabIndex = 2;
            this.grpSearch.Text = "Search";
            this.grpSearch.TabStop = false;
            this.grpSearch.Controls.Add(this.lblSearchName);
            this.grpSearch.Controls.Add(this.txtSearchName);
            this.grpSearch.Controls.Add(this.lblSearchStatus);
            this.grpSearch.Controls.Add(this.cmbSearchStatus);
            this.grpSearch.Controls.Add(this.btnSearch);
            this.grpSearch.Controls.Add(this.btnReset);
            // 
            // lblSearchName
            // 
            this.lblSearchName.AutoSize = true;
            this.lblSearchName.Location = new System.Drawing.Point(20, 42);
            this.lblSearchName.Name = "lblSearchName";
            this.lblSearchName.Size = new System.Drawing.Size(120, 20);
            this.lblSearchName.TabIndex = 3;
            this.lblSearchName.Text = "Name";
            // 
            // txtSearchName
            // 
            this.txtSearchName.Location = new System.Drawing.Point(90, 38);
            this.txtSearchName.Name = "txtSearchName";
            this.txtSearchName.Size = new System.Drawing.Size(260, 26);
            this.txtSearchName.TabIndex = 4;
            // 
            // lblSearchStatus
            // 
            this.lblSearchStatus.AutoSize = true;
            this.lblSearchStatus.Location = new System.Drawing.Point(380, 42);
            this.lblSearchStatus.Name = "lblSearchStatus";
            this.lblSearchStatus.Size = new System.Drawing.Size(120, 20);
            this.lblSearchStatus.TabIndex = 5;
            this.lblSearchStatus.Text = "Status";
            // 
            // cmbSearchStatus
            // 
            this.cmbSearchStatus.Location = new System.Drawing.Point(460, 38);
            this.cmbSearchStatus.Name = "cmbSearchStatus";
            this.cmbSearchStatus.Size = new System.Drawing.Size(200, 28);
            this.cmbSearchStatus.TabIndex = 6;
            this.cmbSearchStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSearchStatus.FormattingEnabled = true;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(700, 30);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(120, 40);
            this.btnSearch.TabIndex = 7;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(835, 30);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(120, 40);
            this.btnReset.TabIndex = 8;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // grpSpacecraftInfo
            // 
            this.grpSpacecraftInfo.Location = new System.Drawing.Point(30, 215);
            this.grpSpacecraftInfo.Name = "grpSpacecraftInfo";
            this.grpSpacecraftInfo.Size = new System.Drawing.Size(1040, 215);
            this.grpSpacecraftInfo.TabIndex = 9;
            this.grpSpacecraftInfo.Text = "Spacecraft information";
            this.grpSpacecraftInfo.TabStop = false;
            this.grpSpacecraftInfo.Controls.Add(this.lblName);
            this.grpSpacecraftInfo.Controls.Add(this.txtName);
            this.grpSpacecraftInfo.Controls.Add(this.lblModelType);
            this.grpSpacecraftInfo.Controls.Add(this.cmbModelType);
            this.grpSpacecraftInfo.Controls.Add(this.lblStatus);
            this.grpSpacecraftInfo.Controls.Add(this.cmbStatus);
            this.grpSpacecraftInfo.Controls.Add(this.lblCrew);
            this.grpSpacecraftInfo.Controls.Add(this.nudCrewCapacity);
            this.grpSpacecraftInfo.Controls.Add(this.lblCargo);
            this.grpSpacecraftInfo.Controls.Add(this.nudCargoCapacity);
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(20, 42);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(120, 20);
            this.lblName.TabIndex = 10;
            this.lblName.Text = "Spacecraft name";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(210, 38);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(290, 26);
            this.txtName.TabIndex = 11;
            // 
            // lblModelType
            // 
            this.lblModelType.AutoSize = true;
            this.lblModelType.Location = new System.Drawing.Point(20, 92);
            this.lblModelType.Name = "lblModelType";
            this.lblModelType.Size = new System.Drawing.Size(120, 20);
            this.lblModelType.TabIndex = 12;
            this.lblModelType.Text = "Model type";
            // 
            // cmbModelType
            // 
            this.cmbModelType.Location = new System.Drawing.Point(210, 88);
            this.cmbModelType.Name = "cmbModelType";
            this.cmbModelType.Size = new System.Drawing.Size(290, 28);
            this.cmbModelType.TabIndex = 13;
            this.cmbModelType.FormattingEnabled = true;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(20, 142);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(120, 20);
            this.lblStatus.TabIndex = 14;
            this.lblStatus.Text = "Operational status";
            // 
            // cmbStatus
            // 
            this.cmbStatus.Location = new System.Drawing.Point(210, 138);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(290, 28);
            this.cmbStatus.TabIndex = 15;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            // 
            // lblCrew
            // 
            this.lblCrew.AutoSize = true;
            this.lblCrew.Location = new System.Drawing.Point(560, 42);
            this.lblCrew.Name = "lblCrew";
            this.lblCrew.Size = new System.Drawing.Size(120, 20);
            this.lblCrew.TabIndex = 16;
            this.lblCrew.Text = "Crew capacity";
            // 
            // nudCrewCapacity
            // 
            this.nudCrewCapacity.Location = new System.Drawing.Point(760, 38);
            this.nudCrewCapacity.Name = "nudCrewCapacity";
            this.nudCrewCapacity.Size = new System.Drawing.Size(120, 26);
            this.nudCrewCapacity.TabIndex = 17;
            // 
            // lblCargo
            // 
            this.lblCargo.AutoSize = true;
            this.lblCargo.Location = new System.Drawing.Point(560, 92);
            this.lblCargo.Name = "lblCargo";
            this.lblCargo.Size = new System.Drawing.Size(120, 20);
            this.lblCargo.TabIndex = 18;
            this.lblCargo.Text = "Cargo capacity (kg)";
            // 
            // nudCargoCapacity
            // 
            this.nudCargoCapacity.Location = new System.Drawing.Point(760, 88);
            this.nudCargoCapacity.Name = "nudCargoCapacity";
            this.nudCargoCapacity.Size = new System.Drawing.Size(160, 26);
            this.nudCargoCapacity.TabIndex = 19;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(30, 445);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(150, 45);
            this.btnAdd.TabIndex = 20;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(200, 445);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(150, 45);
            this.btnUpdate.TabIndex = 21;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(370, 445);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(150, 45);
            this.btnDelete.TabIndex = 22;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(540, 445);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(150, 45);
            this.btnClear.TabIndex = 23;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // dgvSpacecraft
            // 
            this.dgvSpacecraft.Location = new System.Drawing.Point(30, 510);
            this.dgvSpacecraft.Name = "dgvSpacecraft";
            this.dgvSpacecraft.Size = new System.Drawing.Size(1040, 330);
            this.dgvSpacecraft.TabIndex = 24;
            this.dgvSpacecraft.AllowUserToAddRows = false;
            this.dgvSpacecraft.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSpacecraft.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSpacecraft.MultiSelect = false;
            this.dgvSpacecraft.ReadOnly = true;
            this.dgvSpacecraft.RowHeadersVisible = false;
            this.dgvSpacecraft.RowHeadersWidth = 62;
            this.dgvSpacecraft.RowTemplate.Height = 28;
            this.dgvSpacecraft.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSpacecraft.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSpacecraft_CellClick);
            // 
            // SpacecraftForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1100, 870);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.grpSearch);
            this.Controls.Add(this.grpSpacecraftInfo);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.dgvSpacecraft);
            this.Name = "SpacecraftForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Spacecraft Form";
            this.grpSearch.ResumeLayout(false);
            this.grpSearch.PerformLayout();
            this.grpSpacecraftInfo.ResumeLayout(false);
            this.grpSpacecraftInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCrewCapacity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCargoCapacity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSpacecraft)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.GroupBox grpSearch;
        private System.Windows.Forms.Label lblSearchName;
        private System.Windows.Forms.TextBox txtSearchName;
        private System.Windows.Forms.Label lblSearchStatus;
        private System.Windows.Forms.ComboBox cmbSearchStatus;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.GroupBox grpSpacecraftInfo;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblModelType;
        private System.Windows.Forms.ComboBox cmbModelType;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblCrew;
        private System.Windows.Forms.NumericUpDown nudCrewCapacity;
        private System.Windows.Forms.Label lblCargo;
        private System.Windows.Forms.NumericUpDown nudCargoCapacity;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dgvSpacecraft;
    }
}