namespace DBapplication
{
    partial class HarvestedResourceForm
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
            this.lblSearchOutpost = new System.Windows.Forms.Label();
            this.cmbSearchOutpost = new System.Windows.Forms.ComboBox();
            this.lblSearchType = new System.Windows.Forms.Label();
            this.cmbSearchType = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.grpResourceInfo = new System.Windows.Forms.GroupBox();
            this.lblOutpost = new System.Windows.Forms.Label();
            this.cmbOutpost = new System.Windows.Forms.ComboBox();
            this.lblResourceType = new System.Windows.Forms.Label();
            this.cmbResourceType = new System.Windows.Forms.ComboBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.nudQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblUnit = new System.Windows.Forms.Label();
            this.cmbUnit = new System.Windows.Forms.ComboBox();
            this.lblSite = new System.Windows.Forms.Label();
            this.txtSite = new System.Windows.Forms.TextBox();
            this.lblCollected = new System.Windows.Forms.Label();
            this.dtpCollected = new System.Windows.Forms.DateTimePicker();
            this.lblRecordedBy = new System.Windows.Forms.Label();
            this.cmbRecordedBy = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dgvResources = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResources)).BeginInit();
            this.grpSearch.SuspendLayout();
            this.grpResourceInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(700, 52);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Harvested Resources";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSubtitle.Location = new System.Drawing.Point(32, 72);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(800, 28);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Record the resources collected at each outpost and who recorded them";
            // 
            // grpSearch
            // 
            this.grpSearch.Location = new System.Drawing.Point(30, 110);
            this.grpSearch.Name = "grpSearch";
            this.grpSearch.Size = new System.Drawing.Size(1040, 130);
            this.grpSearch.TabIndex = 2;
            this.grpSearch.Text = "Search";
            this.grpSearch.TabStop = false;
            this.grpSearch.Controls.Add(this.lblSearchOutpost);
            this.grpSearch.Controls.Add(this.cmbSearchOutpost);
            this.grpSearch.Controls.Add(this.lblSearchType);
            this.grpSearch.Controls.Add(this.cmbSearchType);
            this.grpSearch.Controls.Add(this.btnSearch);
            this.grpSearch.Controls.Add(this.btnReset);
            // 
            // lblSearchOutpost
            // 
            this.lblSearchOutpost.AutoSize = true;
            this.lblSearchOutpost.Location = new System.Drawing.Point(20, 38);
            this.lblSearchOutpost.Name = "lblSearchOutpost";
            this.lblSearchOutpost.Size = new System.Drawing.Size(120, 20);
            this.lblSearchOutpost.TabIndex = 3;
            this.lblSearchOutpost.Text = "Outpost";
            // 
            // cmbSearchOutpost
            // 
            this.cmbSearchOutpost.Location = new System.Drawing.Point(110, 34);
            this.cmbSearchOutpost.Name = "cmbSearchOutpost";
            this.cmbSearchOutpost.Size = new System.Drawing.Size(300, 28);
            this.cmbSearchOutpost.TabIndex = 4;
            this.cmbSearchOutpost.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSearchOutpost.FormattingEnabled = true;
            // 
            // lblSearchType
            // 
            this.lblSearchType.AutoSize = true;
            this.lblSearchType.Location = new System.Drawing.Point(430, 38);
            this.lblSearchType.Name = "lblSearchType";
            this.lblSearchType.Size = new System.Drawing.Size(120, 20);
            this.lblSearchType.TabIndex = 5;
            this.lblSearchType.Text = "Resource type";
            // 
            // cmbSearchType
            // 
            this.cmbSearchType.Location = new System.Drawing.Point(560, 34);
            this.cmbSearchType.Name = "cmbSearchType";
            this.cmbSearchType.Size = new System.Drawing.Size(240, 28);
            this.cmbSearchType.TabIndex = 6;
            this.cmbSearchType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSearchType.FormattingEnabled = true;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(750, 76);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(120, 40);
            this.btnSearch.TabIndex = 7;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(890, 76);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(120, 40);
            this.btnReset.TabIndex = 8;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // grpResourceInfo
            // 
            this.grpResourceInfo.Location = new System.Drawing.Point(30, 255);
            this.grpResourceInfo.Name = "grpResourceInfo";
            this.grpResourceInfo.Size = new System.Drawing.Size(1040, 220);
            this.grpResourceInfo.TabIndex = 9;
            this.grpResourceInfo.Text = "Resource record";
            this.grpResourceInfo.TabStop = false;
            this.grpResourceInfo.Controls.Add(this.lblOutpost);
            this.grpResourceInfo.Controls.Add(this.cmbOutpost);
            this.grpResourceInfo.Controls.Add(this.lblResourceType);
            this.grpResourceInfo.Controls.Add(this.cmbResourceType);
            this.grpResourceInfo.Controls.Add(this.lblQuantity);
            this.grpResourceInfo.Controls.Add(this.nudQuantity);
            this.grpResourceInfo.Controls.Add(this.lblUnit);
            this.grpResourceInfo.Controls.Add(this.cmbUnit);
            this.grpResourceInfo.Controls.Add(this.lblSite);
            this.grpResourceInfo.Controls.Add(this.txtSite);
            this.grpResourceInfo.Controls.Add(this.lblCollected);
            this.grpResourceInfo.Controls.Add(this.dtpCollected);
            this.grpResourceInfo.Controls.Add(this.lblRecordedBy);
            this.grpResourceInfo.Controls.Add(this.cmbRecordedBy);
            // 
            // lblOutpost
            // 
            this.lblOutpost.AutoSize = true;
            this.lblOutpost.Location = new System.Drawing.Point(20, 38);
            this.lblOutpost.Name = "lblOutpost";
            this.lblOutpost.Size = new System.Drawing.Size(120, 20);
            this.lblOutpost.TabIndex = 10;
            this.lblOutpost.Text = "Outpost";
            // 
            // cmbOutpost
            // 
            this.cmbOutpost.Location = new System.Drawing.Point(190, 34);
            this.cmbOutpost.Name = "cmbOutpost";
            this.cmbOutpost.Size = new System.Drawing.Size(300, 28);
            this.cmbOutpost.TabIndex = 11;
            this.cmbOutpost.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOutpost.FormattingEnabled = true;
            // 
            // lblResourceType
            // 
            this.lblResourceType.AutoSize = true;
            this.lblResourceType.Location = new System.Drawing.Point(20, 83);
            this.lblResourceType.Name = "lblResourceType";
            this.lblResourceType.Size = new System.Drawing.Size(120, 20);
            this.lblResourceType.TabIndex = 12;
            this.lblResourceType.Text = "Resource type";
            // 
            // cmbResourceType
            // 
            this.cmbResourceType.Location = new System.Drawing.Point(190, 79);
            this.cmbResourceType.Name = "cmbResourceType";
            this.cmbResourceType.Size = new System.Drawing.Size(300, 28);
            this.cmbResourceType.TabIndex = 13;
            this.cmbResourceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbResourceType.FormattingEnabled = true;
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(20, 128);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(120, 20);
            this.lblQuantity.TabIndex = 14;
            this.lblQuantity.Text = "Quantity";
            // 
            // nudQuantity
            // 
            this.nudQuantity.Location = new System.Drawing.Point(190, 124);
            this.nudQuantity.Name = "nudQuantity";
            this.nudQuantity.Size = new System.Drawing.Size(160, 26);
            this.nudQuantity.TabIndex = 15;
            this.nudQuantity.DecimalPlaces = 2;
            this.nudQuantity.ThousandsSeparator = true;
            // 
            // lblUnit
            // 
            this.lblUnit.AutoSize = true;
            this.lblUnit.Location = new System.Drawing.Point(20, 173);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new System.Drawing.Size(120, 20);
            this.lblUnit.TabIndex = 16;
            this.lblUnit.Text = "Unit";
            // 
            // cmbUnit
            // 
            this.cmbUnit.Location = new System.Drawing.Point(190, 169);
            this.cmbUnit.Name = "cmbUnit";
            this.cmbUnit.Size = new System.Drawing.Size(120, 28);
            this.cmbUnit.TabIndex = 17;
            this.cmbUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUnit.FormattingEnabled = true;
            // 
            // lblSite
            // 
            this.lblSite.AutoSize = true;
            this.lblSite.Location = new System.Drawing.Point(540, 38);
            this.lblSite.Name = "lblSite";
            this.lblSite.Size = new System.Drawing.Size(120, 20);
            this.lblSite.TabIndex = 18;
            this.lblSite.Text = "Collection site";
            // 
            // txtSite
            // 
            this.txtSite.Location = new System.Drawing.Point(740, 34);
            this.txtSite.Name = "txtSite";
            this.txtSite.Size = new System.Drawing.Size(270, 26);
            this.txtSite.TabIndex = 19;
            // 
            // lblCollected
            // 
            this.lblCollected.AutoSize = true;
            this.lblCollected.Location = new System.Drawing.Point(540, 83);
            this.lblCollected.Name = "lblCollected";
            this.lblCollected.Size = new System.Drawing.Size(120, 20);
            this.lblCollected.TabIndex = 20;
            this.lblCollected.Text = "Collected on";
            // 
            // dtpCollected
            // 
            this.dtpCollected.Location = new System.Drawing.Point(740, 79);
            this.dtpCollected.Name = "dtpCollected";
            this.dtpCollected.Size = new System.Drawing.Size(270, 26);
            this.dtpCollected.TabIndex = 21;
            this.dtpCollected.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCollected.CustomFormat = "yyyy-MM-dd HH:mm";
            // 
            // lblRecordedBy
            // 
            this.lblRecordedBy.AutoSize = true;
            this.lblRecordedBy.Location = new System.Drawing.Point(540, 128);
            this.lblRecordedBy.Name = "lblRecordedBy";
            this.lblRecordedBy.Size = new System.Drawing.Size(120, 20);
            this.lblRecordedBy.TabIndex = 22;
            this.lblRecordedBy.Text = "Recorded by";
            // 
            // cmbRecordedBy
            // 
            this.cmbRecordedBy.Location = new System.Drawing.Point(740, 124);
            this.cmbRecordedBy.Name = "cmbRecordedBy";
            this.cmbRecordedBy.Size = new System.Drawing.Size(270, 28);
            this.cmbRecordedBy.TabIndex = 23;
            this.cmbRecordedBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRecordedBy.FormattingEnabled = true;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(30, 490);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(150, 45);
            this.btnAdd.TabIndex = 24;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(200, 490);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(150, 45);
            this.btnUpdate.TabIndex = 25;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(370, 490);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(150, 45);
            this.btnDelete.TabIndex = 26;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(540, 490);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(150, 45);
            this.btnClear.TabIndex = 27;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // dgvResources
            // 
            this.dgvResources.Location = new System.Drawing.Point(30, 555);
            this.dgvResources.Name = "dgvResources";
            this.dgvResources.Size = new System.Drawing.Size(1040, 330);
            this.dgvResources.TabIndex = 28;
            this.dgvResources.AllowUserToAddRows = false;
            this.dgvResources.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvResources.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResources.MultiSelect = false;
            this.dgvResources.ReadOnly = true;
            this.dgvResources.RowHeadersVisible = false;
            this.dgvResources.RowHeadersWidth = 62;
            this.dgvResources.RowTemplate.Height = 28;
            this.dgvResources.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvResources.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvResources_CellClick);
            // 
            // HarvestedResourceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1100, 910);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.grpSearch);
            this.Controls.Add(this.grpResourceInfo);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.dgvResources);
            this.Name = "HarvestedResourceForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Harvested Resource Form";
            this.grpSearch.ResumeLayout(false);
            this.grpSearch.PerformLayout();
            this.grpResourceInfo.ResumeLayout(false);
            this.grpResourceInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResources)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.GroupBox grpSearch;
        private System.Windows.Forms.Label lblSearchOutpost;
        private System.Windows.Forms.ComboBox cmbSearchOutpost;
        private System.Windows.Forms.Label lblSearchType;
        private System.Windows.Forms.ComboBox cmbSearchType;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.GroupBox grpResourceInfo;
        private System.Windows.Forms.Label lblOutpost;
        private System.Windows.Forms.ComboBox cmbOutpost;
        private System.Windows.Forms.Label lblResourceType;
        private System.Windows.Forms.ComboBox cmbResourceType;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown nudQuantity;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.ComboBox cmbUnit;
        private System.Windows.Forms.Label lblSite;
        private System.Windows.Forms.TextBox txtSite;
        private System.Windows.Forms.Label lblCollected;
        private System.Windows.Forms.DateTimePicker dtpCollected;
        private System.Windows.Forms.Label lblRecordedBy;
        private System.Windows.Forms.ComboBox cmbRecordedBy;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dgvResources;
    }
}