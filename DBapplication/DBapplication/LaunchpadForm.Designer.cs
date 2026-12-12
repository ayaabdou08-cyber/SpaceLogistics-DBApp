namespace DBapplication
{
    partial class LaunchpadForm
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
            this.grpLaunchpadInfo = new System.Windows.Forms.GroupBox();
            this.lblPadName = new System.Windows.Forms.Label();
            this.txtPadName = new System.Windows.Forms.TextBox();
            this.lblLocation = new System.Windows.Forms.Label();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.lblPayload = new System.Windows.Forms.Label();
            this.cmbPayloadClass = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dgvLaunchpads = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLaunchpads)).BeginInit();
            this.grpSearch.SuspendLayout();
            this.grpLaunchpadInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(700, 52);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Launchpad Management";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSubtitle.Location = new System.Drawing.Point(32, 72);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(800, 28);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Manage launchpads and their availability";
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
            this.lblSearchName.Text = "Name or location";
            // 
            // txtSearchName
            // 
            this.txtSearchName.Location = new System.Drawing.Point(200, 38);
            this.txtSearchName.Name = "txtSearchName";
            this.txtSearchName.Size = new System.Drawing.Size(260, 26);
            this.txtSearchName.TabIndex = 4;
            // 
            // lblSearchStatus
            // 
            this.lblSearchStatus.AutoSize = true;
            this.lblSearchStatus.Location = new System.Drawing.Point(490, 42);
            this.lblSearchStatus.Name = "lblSearchStatus";
            this.lblSearchStatus.Size = new System.Drawing.Size(120, 20);
            this.lblSearchStatus.TabIndex = 5;
            this.lblSearchStatus.Text = "Status";
            // 
            // cmbSearchStatus
            // 
            this.cmbSearchStatus.Location = new System.Drawing.Point(570, 38);
            this.cmbSearchStatus.Name = "cmbSearchStatus";
            this.cmbSearchStatus.Size = new System.Drawing.Size(190, 28);
            this.cmbSearchStatus.TabIndex = 6;
            this.cmbSearchStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSearchStatus.FormattingEnabled = true;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(790, 30);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(110, 40);
            this.btnSearch.TabIndex = 7;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(915, 30);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(110, 40);
            this.btnReset.TabIndex = 8;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // grpLaunchpadInfo
            // 
            this.grpLaunchpadInfo.Location = new System.Drawing.Point(30, 215);
            this.grpLaunchpadInfo.Name = "grpLaunchpadInfo";
            this.grpLaunchpadInfo.Size = new System.Drawing.Size(1040, 215);
            this.grpLaunchpadInfo.TabIndex = 9;
            this.grpLaunchpadInfo.Text = "Launchpad information";
            this.grpLaunchpadInfo.TabStop = false;
            this.grpLaunchpadInfo.Controls.Add(this.lblPadName);
            this.grpLaunchpadInfo.Controls.Add(this.txtPadName);
            this.grpLaunchpadInfo.Controls.Add(this.lblLocation);
            this.grpLaunchpadInfo.Controls.Add(this.txtLocation);
            this.grpLaunchpadInfo.Controls.Add(this.lblPayload);
            this.grpLaunchpadInfo.Controls.Add(this.cmbPayloadClass);
            this.grpLaunchpadInfo.Controls.Add(this.lblStatus);
            this.grpLaunchpadInfo.Controls.Add(this.cmbStatus);
            // 
            // lblPadName
            // 
            this.lblPadName.AutoSize = true;
            this.lblPadName.Location = new System.Drawing.Point(20, 42);
            this.lblPadName.Name = "lblPadName";
            this.lblPadName.Size = new System.Drawing.Size(120, 20);
            this.lblPadName.TabIndex = 10;
            this.lblPadName.Text = "Launchpad name";
            // 
            // txtPadName
            // 
            this.txtPadName.Location = new System.Drawing.Point(210, 38);
            this.txtPadName.Name = "txtPadName";
            this.txtPadName.Size = new System.Drawing.Size(290, 26);
            this.txtPadName.TabIndex = 11;
            // 
            // lblLocation
            // 
            this.lblLocation.AutoSize = true;
            this.lblLocation.Location = new System.Drawing.Point(20, 92);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new System.Drawing.Size(120, 20);
            this.lblLocation.TabIndex = 12;
            this.lblLocation.Text = "Spaceport location";
            // 
            // txtLocation
            // 
            this.txtLocation.Location = new System.Drawing.Point(210, 88);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new System.Drawing.Size(290, 26);
            this.txtLocation.TabIndex = 13;
            // 
            // lblPayload
            // 
            this.lblPayload.AutoSize = true;
            this.lblPayload.Location = new System.Drawing.Point(560, 42);
            this.lblPayload.Name = "lblPayload";
            this.lblPayload.Size = new System.Drawing.Size(120, 20);
            this.lblPayload.TabIndex = 14;
            this.lblPayload.Text = "Max payload class";
            // 
            // cmbPayloadClass
            // 
            this.cmbPayloadClass.Location = new System.Drawing.Point(770, 38);
            this.cmbPayloadClass.Name = "cmbPayloadClass";
            this.cmbPayloadClass.Size = new System.Drawing.Size(230, 28);
            this.cmbPayloadClass.TabIndex = 15;
            this.cmbPayloadClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPayloadClass.FormattingEnabled = true;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(560, 92);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(120, 20);
            this.lblStatus.TabIndex = 16;
            this.lblStatus.Text = "Availability";
            // 
            // cmbStatus
            // 
            this.cmbStatus.Location = new System.Drawing.Point(770, 88);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(230, 28);
            this.cmbStatus.TabIndex = 17;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(30, 445);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(150, 45);
            this.btnAdd.TabIndex = 18;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(200, 445);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(150, 45);
            this.btnUpdate.TabIndex = 19;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(370, 445);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(150, 45);
            this.btnDelete.TabIndex = 20;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(540, 445);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(150, 45);
            this.btnClear.TabIndex = 21;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // dgvLaunchpads
            // 
            this.dgvLaunchpads.Location = new System.Drawing.Point(30, 510);
            this.dgvLaunchpads.Name = "dgvLaunchpads";
            this.dgvLaunchpads.Size = new System.Drawing.Size(1040, 330);
            this.dgvLaunchpads.TabIndex = 22;
            this.dgvLaunchpads.AllowUserToAddRows = false;
            this.dgvLaunchpads.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLaunchpads.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLaunchpads.MultiSelect = false;
            this.dgvLaunchpads.ReadOnly = true;
            this.dgvLaunchpads.RowHeadersVisible = false;
            this.dgvLaunchpads.RowHeadersWidth = 62;
            this.dgvLaunchpads.RowTemplate.Height = 28;
            this.dgvLaunchpads.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLaunchpads.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLaunchpads_CellClick);
            // 
            // LaunchpadForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1100, 870);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.grpSearch);
            this.Controls.Add(this.grpLaunchpadInfo);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.dgvLaunchpads);
            this.Name = "LaunchpadForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Launchpad Form";
            this.grpSearch.ResumeLayout(false);
            this.grpSearch.PerformLayout();
            this.grpLaunchpadInfo.ResumeLayout(false);
            this.grpLaunchpadInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLaunchpads)).EndInit();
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
        private System.Windows.Forms.GroupBox grpLaunchpadInfo;
        private System.Windows.Forms.Label lblPadName;
        private System.Windows.Forms.TextBox txtPadName;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.Label lblPayload;
        private System.Windows.Forms.ComboBox cmbPayloadClass;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dgvLaunchpads;
    }
}