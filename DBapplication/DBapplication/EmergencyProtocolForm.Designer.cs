namespace DBapplication
{
    partial class EmergencyProtocolForm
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
            this.grpOutpost = new System.Windows.Forms.GroupBox();
            this.lblOutpost = new System.Windows.Forms.Label();
            this.cmbOutpost = new System.Windows.Forms.ComboBox();
            this.lblOutpostStatus = new System.Windows.Forms.Label();
            this.lblAssigned = new System.Windows.Forms.Label();
            this.dgvAssigned = new System.Windows.Forms.DataGridView();
            this.btnActivate = new System.Windows.Forms.Button();
            this.btnStandby = new System.Windows.Forms.Button();
            this.btnResolve = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.grpLibrary = new System.Windows.Forms.GroupBox();
            this.lblHazard = new System.Windows.Forms.Label();
            this.cmbHazard = new System.Windows.Forms.ComboBox();
            this.lblSeverity = new System.Windows.Forms.Label();
            this.cmbSeverity = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.dgvLibrary = new System.Windows.Forms.DataGridView();
            this.btnAssign = new System.Windows.Forms.Button();
            this.lblStepsTitle = new System.Windows.Forms.Label();
            this.txtSteps = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssigned)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLibrary)).BeginInit();
            this.grpOutpost.SuspendLayout();
            this.grpLibrary.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(700, 52);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Emergency Protocols";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSubtitle.Location = new System.Drawing.Point(32, 72);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(800, 28);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Look up protocols, assign them to an outpost and activate them when needed";
            // 
            // grpOutpost
            // 
            this.grpOutpost.Location = new System.Drawing.Point(30, 110);
            this.grpOutpost.Name = "grpOutpost";
            this.grpOutpost.Size = new System.Drawing.Size(1040, 90);
            this.grpOutpost.TabIndex = 2;
            this.grpOutpost.Text = "Outpost";
            this.grpOutpost.TabStop = false;
            this.grpOutpost.Controls.Add(this.lblOutpost);
            this.grpOutpost.Controls.Add(this.cmbOutpost);
            this.grpOutpost.Controls.Add(this.lblOutpostStatus);
            // 
            // lblOutpost
            // 
            this.lblOutpost.AutoSize = true;
            this.lblOutpost.Location = new System.Drawing.Point(20, 38);
            this.lblOutpost.Name = "lblOutpost";
            this.lblOutpost.Size = new System.Drawing.Size(120, 20);
            this.lblOutpost.TabIndex = 3;
            this.lblOutpost.Text = "Outpost";
            // 
            // cmbOutpost
            // 
            this.cmbOutpost.Location = new System.Drawing.Point(110, 34);
            this.cmbOutpost.Name = "cmbOutpost";
            this.cmbOutpost.Size = new System.Drawing.Size(380, 28);
            this.cmbOutpost.TabIndex = 4;
            this.cmbOutpost.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOutpost.FormattingEnabled = true;
            // 
            // lblOutpostStatus
            // 
            this.lblOutpostStatus.AutoSize = true;
            this.lblOutpostStatus.Location = new System.Drawing.Point(540, 38);
            this.lblOutpostStatus.Name = "lblOutpostStatus";
            this.lblOutpostStatus.Size = new System.Drawing.Size(120, 20);
            this.lblOutpostStatus.TabIndex = 5;
            this.lblOutpostStatus.Text = "Outpost status: -";
            // 
            // lblAssigned
            // 
            this.lblAssigned.AutoSize = true;
            this.lblAssigned.Location = new System.Drawing.Point(30, 213);
            this.lblAssigned.Name = "lblAssigned";
            this.lblAssigned.Size = new System.Drawing.Size(120, 20);
            this.lblAssigned.TabIndex = 6;
            this.lblAssigned.Text = "Protocols assigned to this outpost";
            // 
            // dgvAssigned
            // 
            this.dgvAssigned.Location = new System.Drawing.Point(30, 243);
            this.dgvAssigned.Name = "dgvAssigned";
            this.dgvAssigned.Size = new System.Drawing.Size(1040, 200);
            this.dgvAssigned.TabIndex = 7;
            this.dgvAssigned.AllowUserToAddRows = false;
            this.dgvAssigned.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAssigned.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAssigned.MultiSelect = false;
            this.dgvAssigned.ReadOnly = true;
            this.dgvAssigned.RowHeadersVisible = false;
            this.dgvAssigned.RowHeadersWidth = 62;
            this.dgvAssigned.RowTemplate.Height = 28;
            this.dgvAssigned.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAssigned.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAssigned_CellClick);
            this.dgvAssigned.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvAssigned_DataBindingComplete);
            // 
            // btnActivate
            // 
            this.btnActivate.Location = new System.Drawing.Point(30, 458);
            this.btnActivate.Name = "btnActivate";
            this.btnActivate.Size = new System.Drawing.Size(200, 45);
            this.btnActivate.TabIndex = 8;
            this.btnActivate.Text = "Activate";
            this.btnActivate.UseVisualStyleBackColor = true;
            this.btnActivate.Click += new System.EventHandler(this.btnActivate_Click);
            // 
            // btnStandby
            // 
            this.btnStandby.Location = new System.Drawing.Point(250, 458);
            this.btnStandby.Name = "btnStandby";
            this.btnStandby.Size = new System.Drawing.Size(200, 45);
            this.btnStandby.TabIndex = 9;
            this.btnStandby.Text = "Set to Standby";
            this.btnStandby.UseVisualStyleBackColor = true;
            this.btnStandby.Click += new System.EventHandler(this.btnStandby_Click);
            // 
            // btnResolve
            // 
            this.btnResolve.Location = new System.Drawing.Point(470, 458);
            this.btnResolve.Name = "btnResolve";
            this.btnResolve.Size = new System.Drawing.Size(200, 45);
            this.btnResolve.TabIndex = 10;
            this.btnResolve.Text = "Mark Resolved";
            this.btnResolve.UseVisualStyleBackColor = true;
            this.btnResolve.Click += new System.EventHandler(this.btnResolve_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.Location = new System.Drawing.Point(690, 458);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(220, 45);
            this.btnRemove.TabIndex = 11;
            this.btnRemove.Text = "Remove from outpost";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // grpLibrary
            // 
            this.grpLibrary.Location = new System.Drawing.Point(30, 520);
            this.grpLibrary.Name = "grpLibrary";
            this.grpLibrary.Size = new System.Drawing.Size(1040, 90);
            this.grpLibrary.TabIndex = 12;
            this.grpLibrary.Text = "Protocol library";
            this.grpLibrary.TabStop = false;
            this.grpLibrary.Controls.Add(this.lblHazard);
            this.grpLibrary.Controls.Add(this.cmbHazard);
            this.grpLibrary.Controls.Add(this.lblSeverity);
            this.grpLibrary.Controls.Add(this.cmbSeverity);
            this.grpLibrary.Controls.Add(this.btnSearch);
            this.grpLibrary.Controls.Add(this.btnReset);
            // 
            // lblHazard
            // 
            this.lblHazard.AutoSize = true;
            this.lblHazard.Location = new System.Drawing.Point(20, 38);
            this.lblHazard.Name = "lblHazard";
            this.lblHazard.Size = new System.Drawing.Size(120, 20);
            this.lblHazard.TabIndex = 13;
            this.lblHazard.Text = "Hazard";
            // 
            // cmbHazard
            // 
            this.cmbHazard.Location = new System.Drawing.Point(110, 34);
            this.cmbHazard.Name = "cmbHazard";
            this.cmbHazard.Size = new System.Drawing.Size(260, 28);
            this.cmbHazard.TabIndex = 14;
            this.cmbHazard.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHazard.FormattingEnabled = true;
            // 
            // lblSeverity
            // 
            this.lblSeverity.AutoSize = true;
            this.lblSeverity.Location = new System.Drawing.Point(390, 38);
            this.lblSeverity.Name = "lblSeverity";
            this.lblSeverity.Size = new System.Drawing.Size(120, 20);
            this.lblSeverity.TabIndex = 15;
            this.lblSeverity.Text = "Severity";
            // 
            // cmbSeverity
            // 
            this.cmbSeverity.Location = new System.Drawing.Point(480, 34);
            this.cmbSeverity.Name = "cmbSeverity";
            this.cmbSeverity.Size = new System.Drawing.Size(180, 28);
            this.cmbSeverity.TabIndex = 16;
            this.cmbSeverity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSeverity.FormattingEnabled = true;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(750, 24);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(120, 40);
            this.btnSearch.TabIndex = 17;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(890, 24);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(120, 40);
            this.btnReset.TabIndex = 18;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // dgvLibrary
            // 
            this.dgvLibrary.Location = new System.Drawing.Point(30, 625);
            this.dgvLibrary.Name = "dgvLibrary";
            this.dgvLibrary.Size = new System.Drawing.Size(1040, 200);
            this.dgvLibrary.TabIndex = 19;
            this.dgvLibrary.AllowUserToAddRows = false;
            this.dgvLibrary.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLibrary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLibrary.MultiSelect = false;
            this.dgvLibrary.ReadOnly = true;
            this.dgvLibrary.RowHeadersVisible = false;
            this.dgvLibrary.RowHeadersWidth = 62;
            this.dgvLibrary.RowTemplate.Height = 28;
            this.dgvLibrary.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLibrary.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLibrary_CellClick);
            // 
            // btnAssign
            // 
            this.btnAssign.Location = new System.Drawing.Point(30, 840);
            this.btnAssign.Name = "btnAssign";
            this.btnAssign.Size = new System.Drawing.Size(380, 45);
            this.btnAssign.TabIndex = 20;
            this.btnAssign.Text = "Assign selected protocol to outpost";
            this.btnAssign.UseVisualStyleBackColor = true;
            this.btnAssign.Click += new System.EventHandler(this.btnAssign_Click);
            // 
            // lblStepsTitle
            // 
            this.lblStepsTitle.AutoSize = true;
            this.lblStepsTitle.Location = new System.Drawing.Point(30, 900);
            this.lblStepsTitle.Name = "lblStepsTitle";
            this.lblStepsTitle.Size = new System.Drawing.Size(120, 20);
            this.lblStepsTitle.TabIndex = 21;
            this.lblStepsTitle.Text = "Response steps of the selected protocol";
            // 
            // txtSteps
            // 
            this.txtSteps.Location = new System.Drawing.Point(30, 925);
            this.txtSteps.Name = "txtSteps";
            this.txtSteps.Size = new System.Drawing.Size(1040, 110);
            this.txtSteps.TabIndex = 22;
            this.txtSteps.Multiline = true;
            this.txtSteps.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSteps.ReadOnly = true;
            // 
            // EmergencyProtocolForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1100, 1060);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.grpOutpost);
            this.Controls.Add(this.lblAssigned);
            this.Controls.Add(this.dgvAssigned);
            this.Controls.Add(this.btnActivate);
            this.Controls.Add(this.btnStandby);
            this.Controls.Add(this.btnResolve);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.grpLibrary);
            this.Controls.Add(this.dgvLibrary);
            this.Controls.Add(this.btnAssign);
            this.Controls.Add(this.lblStepsTitle);
            this.Controls.Add(this.txtSteps);
            this.Name = "EmergencyProtocolForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Emergency Protocol Form";
            this.grpOutpost.ResumeLayout(false);
            this.grpOutpost.PerformLayout();
            this.grpLibrary.ResumeLayout(false);
            this.grpLibrary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssigned)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLibrary)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.GroupBox grpOutpost;
        private System.Windows.Forms.Label lblOutpost;
        private System.Windows.Forms.ComboBox cmbOutpost;
        private System.Windows.Forms.Label lblOutpostStatus;
        private System.Windows.Forms.Label lblAssigned;
        private System.Windows.Forms.DataGridView dgvAssigned;
        private System.Windows.Forms.Button btnActivate;
        private System.Windows.Forms.Button btnStandby;
        private System.Windows.Forms.Button btnResolve;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.GroupBox grpLibrary;
        private System.Windows.Forms.Label lblHazard;
        private System.Windows.Forms.ComboBox cmbHazard;
        private System.Windows.Forms.Label lblSeverity;
        private System.Windows.Forms.ComboBox cmbSeverity;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.DataGridView dgvLibrary;
        private System.Windows.Forms.Button btnAssign;
        private System.Windows.Forms.Label lblStepsTitle;
        private System.Windows.Forms.TextBox txtSteps;
    }
}