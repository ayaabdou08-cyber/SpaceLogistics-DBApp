namespace DBapplication
{
    partial class CargoReportForm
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
            this.grpCargoStatistics = new System.Windows.Forms.GroupBox();
            this.lblTotalCargoTypes = new System.Windows.Forms.Label();
            this.lblTotalManifests = new System.Windows.Forms.Label();
            this.lblTotalRequiredQty = new System.Windows.Forms.Label();
            this.lblTotalRecievedQty = new System.Windows.Forms.Label();
            this.lblTotalCargoMass = new System.Windows.Forms.Label();
            this.lblPendingManifests = new System.Windows.Forms.Label();
            this.grpManifestStatus = new System.Windows.Forms.GroupBox();
            this.lblPendingCount = new System.Windows.Forms.Label();
            this.lblLoadedCount = new System.Windows.Forms.Label();
            this.lblInTransitCount = new System.Windows.Forms.Label();
            this.lblPartiallyRecievedCount = new System.Windows.Forms.Label();
            this.lblDeliveredCount = new System.Windows.Forms.Label();
            this.grpCargoBreakdown = new System.Windows.Forms.GroupBox();
            this.dgvCargoByCategory = new System.Windows.Forms.DataGridView();
            this.dgvCargoByStorage = new System.Windows.Forms.DataGridView();
            this.grpCargoFilters = new System.Windows.Forms.GroupBox();
            this.cmbManifestStatus = new System.Windows.Forms.ComboBox();
            this.cmbCargoCategory = new System.Windows.Forms.ComboBox();
            this.cmbStorageRequirement = new System.Windows.Forms.ComboBox();
            this.btnApplyCargoFilter = new System.Windows.Forms.Button();
            this.btnResetcargoFilter = new System.Windows.Forms.Button();
            this.grpCargoRecords = new System.Windows.Forms.GroupBox();
            this.dgvCargoReports = new System.Windows.Forms.DataGridView();
            this.grpCargoStatistics.SuspendLayout();
            this.grpManifestStatus.SuspendLayout();
            this.grpCargoBreakdown.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCargoByCategory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCargoByStorage)).BeginInit();
            this.grpCargoFilters.SuspendLayout();
            this.grpCargoRecords.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCargoReports)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(30, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(270, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "Cargo & Supply Reports";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Gray;
            this.label2.Location = new System.Drawing.Point(32, 65);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(576, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Cargo Inventory, Manifest Statistics and Supply Consumption Overview";
            // 
            // grpCargoStatistics
            // 
            this.grpCargoStatistics.Controls.Add(this.lblPendingManifests);
            this.grpCargoStatistics.Controls.Add(this.lblTotalCargoMass);
            this.grpCargoStatistics.Controls.Add(this.lblTotalRecievedQty);
            this.grpCargoStatistics.Controls.Add(this.lblTotalRequiredQty);
            this.grpCargoStatistics.Controls.Add(this.lblTotalManifests);
            this.grpCargoStatistics.Controls.Add(this.lblTotalCargoTypes);
            this.grpCargoStatistics.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpCargoStatistics.Location = new System.Drawing.Point(30, 105);
            this.grpCargoStatistics.Name = "grpCargoStatistics";
            this.grpCargoStatistics.Size = new System.Drawing.Size(1230, 170);
            this.grpCargoStatistics.TabIndex = 2;
            this.grpCargoStatistics.TabStop = false;
            this.grpCargoStatistics.Text = "Cargo & Supply Statistics";
            // 
            // lblTotalCargoTypes
            // 
            this.lblTotalCargoTypes.AutoSize = true;
            this.lblTotalCargoTypes.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCargoTypes.Location = new System.Drawing.Point(30, 45);
            this.lblTotalCargoTypes.Name = "lblTotalCargoTypes";
            this.lblTotalCargoTypes.Size = new System.Drawing.Size(223, 30);
            this.lblTotalCargoTypes.TabIndex = 0;
            this.lblTotalCargoTypes.Text = "Total Cargo Types: 0";
            // 
            // lblTotalManifests
            // 
            this.lblTotalManifests.AutoSize = true;
            this.lblTotalManifests.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalManifests.Location = new System.Drawing.Point(430, 45);
            this.lblTotalManifests.Name = "lblTotalManifests";
            this.lblTotalManifests.Size = new System.Drawing.Size(196, 30);
            this.lblTotalManifests.TabIndex = 1;
            this.lblTotalManifests.Text = "Total Manifests: 0";
            // 
            // lblTotalRequiredQty
            // 
            this.lblTotalRequiredQty.AutoSize = true;
            this.lblTotalRequiredQty.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRequiredQty.Location = new System.Drawing.Point(830, 45);
            this.lblTotalRequiredQty.Name = "lblTotalRequiredQty";
            this.lblTotalRequiredQty.Size = new System.Drawing.Size(232, 30);
            this.lblTotalRequiredQty.TabIndex = 2;
            this.lblTotalRequiredQty.Text = "Total Required Qty: 0";
            // 
            // lblTotalRecievedQty
            // 
            this.lblTotalRecievedQty.AutoSize = true;
            this.lblTotalRecievedQty.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalRecievedQty.Location = new System.Drawing.Point(30, 105);
            this.lblTotalRecievedQty.Name = "lblTotalRecievedQty";
            this.lblTotalRecievedQty.Size = new System.Drawing.Size(231, 30);
            this.lblTotalRecievedQty.TabIndex = 3;
            this.lblTotalRecievedQty.Text = "Total Received Qty: 0";
            // 
            // lblTotalCargoMass
            // 
            this.lblTotalCargoMass.AutoSize = true;
            this.lblTotalCargoMass.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalCargoMass.Location = new System.Drawing.Point(430, 105);
            this.lblTotalCargoMass.Name = "lblTotalCargoMass";
            this.lblTotalCargoMass.Size = new System.Drawing.Size(216, 30);
            this.lblTotalCargoMass.TabIndex = 4;
            this.lblTotalCargoMass.Text = "Total Cargo Mass: 0";
            // 
            // lblPendingManifests
            // 
            this.lblPendingManifests.AutoSize = true;
            this.lblPendingManifests.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPendingManifests.Location = new System.Drawing.Point(830, 105);
            this.lblPendingManifests.Name = "lblPendingManifests";
            this.lblPendingManifests.Size = new System.Drawing.Size(230, 30);
            this.lblPendingManifests.TabIndex = 5;
            this.lblPendingManifests.Text = "Pending Manifests: 0";
            // 
            // grpManifestStatus
            // 
            this.grpManifestStatus.Controls.Add(this.lblDeliveredCount);
            this.grpManifestStatus.Controls.Add(this.lblPartiallyRecievedCount);
            this.grpManifestStatus.Controls.Add(this.lblInTransitCount);
            this.grpManifestStatus.Controls.Add(this.lblLoadedCount);
            this.grpManifestStatus.Controls.Add(this.lblPendingCount);
            this.grpManifestStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpManifestStatus.Location = new System.Drawing.Point(30, 295);
            this.grpManifestStatus.Name = "grpManifestStatus";
            this.grpManifestStatus.Size = new System.Drawing.Size(600, 220);
            this.grpManifestStatus.TabIndex = 3;
            this.grpManifestStatus.TabStop = false;
            this.grpManifestStatus.Text = "Manifest Status Overview";
            // 
            // lblPendingCount
            // 
            this.lblPendingCount.AutoSize = true;
            this.lblPendingCount.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPendingCount.Location = new System.Drawing.Point(25, 45);
            this.lblPendingCount.Name = "lblPendingCount";
            this.lblPendingCount.Size = new System.Drawing.Size(123, 30);
            this.lblPendingCount.TabIndex = 0;
            this.lblPendingCount.Text = "Pending: 0";
            // 
            // lblLoadedCount
            // 
            this.lblLoadedCount.AutoSize = true;
            this.lblLoadedCount.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblLoadedCount.Location = new System.Drawing.Point(25, 80);
            this.lblLoadedCount.Name = "lblLoadedCount";
            this.lblLoadedCount.Size = new System.Drawing.Size(114, 30);
            this.lblLoadedCount.TabIndex = 1;
            this.lblLoadedCount.Text = "Loaded: 0";
            // 
            // lblInTransitCount
            // 
            this.lblInTransitCount.AutoSize = true;
            this.lblInTransitCount.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblInTransitCount.Location = new System.Drawing.Point(25, 115);
            this.lblInTransitCount.Name = "lblInTransitCount";
            this.lblInTransitCount.Size = new System.Drawing.Size(134, 30);
            this.lblInTransitCount.TabIndex = 2;
            this.lblInTransitCount.Text = "In Transit: 0";
            // 
            // lblPartiallyRecievedCount
            // 
            this.lblPartiallyRecievedCount.AutoSize = true;
            this.lblPartiallyRecievedCount.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPartiallyRecievedCount.Location = new System.Drawing.Point(25, 150);
            this.lblPartiallyRecievedCount.Name = "lblPartiallyRecievedCount";
            this.lblPartiallyRecievedCount.Size = new System.Drawing.Size(222, 30);
            this.lblPartiallyRecievedCount.TabIndex = 3;
            this.lblPartiallyRecievedCount.Text = "Partially Recieved: 0";
            // 
            // lblDeliveredCount
            // 
            this.lblDeliveredCount.AutoSize = true;
            this.lblDeliveredCount.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDeliveredCount.Location = new System.Drawing.Point(300, 45);
            this.lblDeliveredCount.Name = "lblDeliveredCount";
            this.lblDeliveredCount.Size = new System.Drawing.Size(137, 30);
            this.lblDeliveredCount.TabIndex = 4;
            this.lblDeliveredCount.Text = "Delivered: 0";
            // 
            // grpCargoBreakdown
            // 
            this.grpCargoBreakdown.Controls.Add(this.dgvCargoByStorage);
            this.grpCargoBreakdown.Controls.Add(this.dgvCargoByCategory);
            this.grpCargoBreakdown.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpCargoBreakdown.Location = new System.Drawing.Point(650, 295);
            this.grpCargoBreakdown.Name = "grpCargoBreakdown";
            this.grpCargoBreakdown.Size = new System.Drawing.Size(610, 220);
            this.grpCargoBreakdown.TabIndex = 4;
            this.grpCargoBreakdown.TabStop = false;
            this.grpCargoBreakdown.Text = "Cargo Breakdown";
            // 
            // dgvCargoByCategory
            // 
            this.dgvCargoByCategory.AllowUserToAddRows = false;
            this.dgvCargoByCategory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCargoByCategory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCargoByCategory.Location = new System.Drawing.Point(15, 40);
            this.dgvCargoByCategory.MultiSelect = false;
            this.dgvCargoByCategory.Name = "dgvCargoByCategory";
            this.dgvCargoByCategory.ReadOnly = true;
            this.dgvCargoByCategory.RowHeadersVisible = false;
            this.dgvCargoByCategory.RowHeadersWidth = 62;
            this.dgvCargoByCategory.RowTemplate.Height = 28;
            this.dgvCargoByCategory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCargoByCategory.Size = new System.Drawing.Size(280, 160);
            this.dgvCargoByCategory.TabIndex = 0;
            // 
            // dgvCargoByStorage
            // 
            this.dgvCargoByStorage.AllowUserToAddRows = false;
            this.dgvCargoByStorage.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCargoByStorage.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCargoByStorage.Location = new System.Drawing.Point(310, 40);
            this.dgvCargoByStorage.MultiSelect = false;
            this.dgvCargoByStorage.Name = "dgvCargoByStorage";
            this.dgvCargoByStorage.ReadOnly = true;
            this.dgvCargoByStorage.RowHeadersVisible = false;
            this.dgvCargoByStorage.RowHeadersWidth = 62;
            this.dgvCargoByStorage.RowTemplate.Height = 28;
            this.dgvCargoByStorage.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCargoByStorage.Size = new System.Drawing.Size(280, 160);
            this.dgvCargoByStorage.TabIndex = 1;
            // 
            // grpCargoFilters
            // 
            this.grpCargoFilters.Controls.Add(this.btnResetcargoFilter);
            this.grpCargoFilters.Controls.Add(this.btnApplyCargoFilter);
            this.grpCargoFilters.Controls.Add(this.cmbStorageRequirement);
            this.grpCargoFilters.Controls.Add(this.cmbCargoCategory);
            this.grpCargoFilters.Controls.Add(this.cmbManifestStatus);
            this.grpCargoFilters.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpCargoFilters.Location = new System.Drawing.Point(30, 535);
            this.grpCargoFilters.Name = "grpCargoFilters";
            this.grpCargoFilters.Size = new System.Drawing.Size(1230, 125);
            this.grpCargoFilters.TabIndex = 5;
            this.grpCargoFilters.TabStop = false;
            this.grpCargoFilters.Text = "Cargo Report Filters";
            // 
            // cmbManifestStatus
            // 
            this.cmbManifestStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbManifestStatus.FormattingEnabled = true;
            this.cmbManifestStatus.Location = new System.Drawing.Point(25, 50);
            this.cmbManifestStatus.Name = "cmbManifestStatus";
            this.cmbManifestStatus.Size = new System.Drawing.Size(220, 36);
            this.cmbManifestStatus.TabIndex = 0;
            // 
            // cmbCargoCategory
            // 
            this.cmbCargoCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCargoCategory.FormattingEnabled = true;
            this.cmbCargoCategory.Location = new System.Drawing.Point(285, 50);
            this.cmbCargoCategory.Name = "cmbCargoCategory";
            this.cmbCargoCategory.Size = new System.Drawing.Size(220, 36);
            this.cmbCargoCategory.TabIndex = 1;
            // 
            // cmbStorageRequirement
            // 
            this.cmbStorageRequirement.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStorageRequirement.FormattingEnabled = true;
            this.cmbStorageRequirement.Location = new System.Drawing.Point(545, 50);
            this.cmbStorageRequirement.Name = "cmbStorageRequirement";
            this.cmbStorageRequirement.Size = new System.Drawing.Size(220, 36);
            this.cmbStorageRequirement.TabIndex = 2;
            // 
            // btnApplyCargoFilter
            // 
            this.btnApplyCargoFilter.Location = new System.Drawing.Point(820, 45);
            this.btnApplyCargoFilter.Name = "btnApplyCargoFilter";
            this.btnApplyCargoFilter.Size = new System.Drawing.Size(150, 40);
            this.btnApplyCargoFilter.TabIndex = 3;
            this.btnApplyCargoFilter.Text = "Apply Filter";
            this.btnApplyCargoFilter.UseVisualStyleBackColor = true;
            this.btnApplyCargoFilter.Click += new System.EventHandler(this.btnApplyCargoFilter_Click);
            // 
            // btnResetcargoFilter
            // 
            this.btnResetcargoFilter.Location = new System.Drawing.Point(990, 45);
            this.btnResetcargoFilter.Name = "btnResetcargoFilter";
            this.btnResetcargoFilter.Size = new System.Drawing.Size(180, 40);
            this.btnResetcargoFilter.TabIndex = 4;
            this.btnResetcargoFilter.Text = "Reset Filters";
            this.btnResetcargoFilter.UseVisualStyleBackColor = true;
            this.btnResetcargoFilter.Click += new System.EventHandler(this.btnResetcargoFilter_Click);
            // 
            // grpCargoRecords
            // 
            this.grpCargoRecords.Controls.Add(this.dgvCargoReports);
            this.grpCargoRecords.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpCargoRecords.Location = new System.Drawing.Point(30, 680);
            this.grpCargoRecords.Name = "grpCargoRecords";
            this.grpCargoRecords.Size = new System.Drawing.Size(1230, 350);
            this.grpCargoRecords.TabIndex = 6;
            this.grpCargoRecords.TabStop = false;
            this.grpCargoRecords.Text = "Cargo Manifest Records";
            // 
            // dgvCargoReports
            // 
            this.dgvCargoReports.AllowUserToAddRows = false;
            this.dgvCargoReports.AllowUserToDeleteRows = false;
            this.dgvCargoReports.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCargoReports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCargoReports.Location = new System.Drawing.Point(15, 35);
            this.dgvCargoReports.MultiSelect = false;
            this.dgvCargoReports.Name = "dgvCargoReports";
            this.dgvCargoReports.ReadOnly = true;
            this.dgvCargoReports.RowHeadersVisible = false;
            this.dgvCargoReports.RowHeadersWidth = 62;
            this.dgvCargoReports.RowTemplate.Height = 28;
            this.dgvCargoReports.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCargoReports.Size = new System.Drawing.Size(1200, 295);
            this.dgvCargoReports.TabIndex = 0;
            // 
            // CargoReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1420, 1170);
            this.Controls.Add(this.grpCargoRecords);
            this.Controls.Add(this.grpCargoFilters);
            this.Controls.Add(this.grpCargoBreakdown);
            this.Controls.Add(this.grpManifestStatus);
            this.Controls.Add(this.grpCargoStatistics);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "CargoReportForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cargo Report";
            this.grpCargoStatistics.ResumeLayout(false);
            this.grpCargoStatistics.PerformLayout();
            this.grpManifestStatus.ResumeLayout(false);
            this.grpManifestStatus.PerformLayout();
            this.grpCargoBreakdown.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCargoByCategory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCargoByStorage)).EndInit();
            this.grpCargoFilters.ResumeLayout(false);
            this.grpCargoRecords.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCargoReports)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox grpCargoStatistics;
        private System.Windows.Forms.Label lblTotalCargoTypes;
        private System.Windows.Forms.Label lblPendingManifests;
        private System.Windows.Forms.Label lblTotalCargoMass;
        private System.Windows.Forms.Label lblTotalRecievedQty;
        private System.Windows.Forms.Label lblTotalRequiredQty;
        private System.Windows.Forms.Label lblTotalManifests;
        private System.Windows.Forms.GroupBox grpManifestStatus;
        private System.Windows.Forms.Label lblLoadedCount;
        private System.Windows.Forms.Label lblPendingCount;
        private System.Windows.Forms.Label lblDeliveredCount;
        private System.Windows.Forms.Label lblPartiallyRecievedCount;
        private System.Windows.Forms.Label lblInTransitCount;
        private System.Windows.Forms.GroupBox grpCargoBreakdown;
        private System.Windows.Forms.DataGridView dgvCargoByStorage;
        private System.Windows.Forms.DataGridView dgvCargoByCategory;
        private System.Windows.Forms.GroupBox grpCargoFilters;
        private System.Windows.Forms.ComboBox cmbStorageRequirement;
        private System.Windows.Forms.ComboBox cmbCargoCategory;
        private System.Windows.Forms.ComboBox cmbManifestStatus;
        private System.Windows.Forms.Button btnResetcargoFilter;
        private System.Windows.Forms.Button btnApplyCargoFilter;
        private System.Windows.Forms.GroupBox grpCargoRecords;
        private System.Windows.Forms.DataGridView dgvCargoReports;
    }
}