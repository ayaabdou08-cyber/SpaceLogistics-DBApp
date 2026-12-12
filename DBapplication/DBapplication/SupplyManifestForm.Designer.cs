namespace DBapplication
{
    partial class SupplyManifestForm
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
            this.grpManifestInfo = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtManifestID = new System.Windows.Forms.TextBox();
            this.txtManifestCode = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbMission = new System.Windows.Forms.ComboBox();
            this.dtpIssueDate = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.cmbShipmentStatus = new System.Windows.Forms.ComboBox();
            this.txtTotalMass = new System.Windows.Forms.TextBox();
            this.grpCargoItems = new System.Windows.Forms.GroupBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.cmbCargoItem = new System.Windows.Forms.ComboBox();
            this.nudRequiredQty = new System.Windows.Forms.NumericUpDown();
            this.nudRecievedQty = new System.Windows.Forms.NumericUpDown();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.btnUpdateItem = new System.Windows.Forms.Button();
            this.btnRemoveItm = new System.Windows.Forms.Button();
            this.btnClearItem = new System.Windows.Forms.Button();
            this.dgvManifestCargo = new System.Windows.Forms.DataGridView();
            this.btnAddManifest = new System.Windows.Forms.Button();
            this.btnUpdateManifest = new System.Windows.Forms.Button();
            this.btnDeleteManifest = new System.Windows.Forms.Button();
            this.btnClearManifest = new System.Windows.Forms.Button();
            this.dgvManifests = new System.Windows.Forms.DataGridView();
            this.grpManifestInfo.SuspendLayout();
            this.grpCargoItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRequiredQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRecievedQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvManifestCargo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvManifests)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(30, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(526, 48);
            this.label1.TabIndex = 0;
            this.label1.Text = "Supply Manifest Management";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Gray;
            this.label2.Location = new System.Drawing.Point(33, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(521, 28);
            this.label2.TabIndex = 1;
            this.label2.Text = "Create and manage supply manifests for assigned missions";
            // 
            // grpManifestInfo
            // 
            this.grpManifestInfo.Controls.Add(this.txtTotalMass);
            this.grpManifestInfo.Controls.Add(this.cmbShipmentStatus);
            this.grpManifestInfo.Controls.Add(this.label8);
            this.grpManifestInfo.Controls.Add(this.label7);
            this.grpManifestInfo.Controls.Add(this.dtpIssueDate);
            this.grpManifestInfo.Controls.Add(this.cmbMission);
            this.grpManifestInfo.Controls.Add(this.label6);
            this.grpManifestInfo.Controls.Add(this.label5);
            this.grpManifestInfo.Controls.Add(this.txtManifestCode);
            this.grpManifestInfo.Controls.Add(this.txtManifestID);
            this.grpManifestInfo.Controls.Add(this.label4);
            this.grpManifestInfo.Controls.Add(this.label3);
            this.grpManifestInfo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpManifestInfo.Location = new System.Drawing.Point(30, 105);
            this.grpManifestInfo.Name = "grpManifestInfo";
            this.grpManifestInfo.Size = new System.Drawing.Size(1180, 220);
            this.grpManifestInfo.TabIndex = 2;
            this.grpManifestInfo.TabStop = false;
            this.grpManifestInfo.Text = "Manifest Information";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(49, 35);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(103, 25);
            this.label3.TabIndex = 0;
            this.label3.Text = "Manifest ID";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(555, 35);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(127, 25);
            this.label4.TabIndex = 1;
            this.label4.Text = "Manifest Code";
            // 
            // txtManifestID
            // 
            this.txtManifestID.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtManifestID.Location = new System.Drawing.Point(54, 63);
            this.txtManifestID.Name = "txtManifestID";
            this.txtManifestID.ReadOnly = true;
            this.txtManifestID.Size = new System.Drawing.Size(187, 31);
            this.txtManifestID.TabIndex = 2;
            // 
            // txtManifestCode
            // 
            this.txtManifestCode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtManifestCode.Location = new System.Drawing.Point(560, 63);
            this.txtManifestCode.Name = "txtManifestCode";
            this.txtManifestCode.Size = new System.Drawing.Size(199, 31);
            this.txtManifestCode.TabIndex = 3;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(49, 97);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(73, 25);
            this.label5.TabIndex = 4;
            this.label5.Text = "Mission";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(555, 97);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(94, 25);
            this.label6.TabIndex = 5;
            this.label6.Text = "Issue Date";
            // 
            // cmbMission
            // 
            this.cmbMission.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMission.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMission.FormattingEnabled = true;
            this.cmbMission.Location = new System.Drawing.Point(54, 123);
            this.cmbMission.Name = "cmbMission";
            this.cmbMission.Size = new System.Drawing.Size(187, 33);
            this.cmbMission.TabIndex = 6;
            // 
            // dtpIssueDate
            // 
            this.dtpIssueDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpIssueDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpIssueDate.Location = new System.Drawing.Point(560, 125);
            this.dtpIssueDate.Name = "dtpIssueDate";
            this.dtpIssueDate.Size = new System.Drawing.Size(199, 31);
            this.dtpIssueDate.TabIndex = 7;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(49, 159);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(141, 25);
            this.label7.TabIndex = 8;
            this.label7.Text = "Shipment Status";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(555, 159);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(130, 25);
            this.label8.TabIndex = 9;
            this.label8.Text = "Total Mass (kg)";
            // 
            // cmbShipmentStatus
            // 
            this.cmbShipmentStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbShipmentStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbShipmentStatus.FormattingEnabled = true;
            this.cmbShipmentStatus.Location = new System.Drawing.Point(54, 181);
            this.cmbShipmentStatus.Name = "cmbShipmentStatus";
            this.cmbShipmentStatus.Size = new System.Drawing.Size(187, 33);
            this.cmbShipmentStatus.TabIndex = 10;
            // 
            // txtTotalMass
            // 
            this.txtTotalMass.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalMass.Location = new System.Drawing.Point(560, 181);
            this.txtTotalMass.Name = "txtTotalMass";
            this.txtTotalMass.ReadOnly = true;
            this.txtTotalMass.Size = new System.Drawing.Size(199, 31);
            this.txtTotalMass.TabIndex = 11;
            // 
            // grpCargoItems
            // 
            this.grpCargoItems.Controls.Add(this.dgvManifestCargo);
            this.grpCargoItems.Controls.Add(this.btnClearItem);
            this.grpCargoItems.Controls.Add(this.btnRemoveItm);
            this.grpCargoItems.Controls.Add(this.btnUpdateItem);
            this.grpCargoItems.Controls.Add(this.btnAddItem);
            this.grpCargoItems.Controls.Add(this.nudRecievedQty);
            this.grpCargoItems.Controls.Add(this.nudRequiredQty);
            this.grpCargoItems.Controls.Add(this.cmbCargoItem);
            this.grpCargoItems.Controls.Add(this.label11);
            this.grpCargoItems.Controls.Add(this.label10);
            this.grpCargoItems.Controls.Add(this.label9);
            this.grpCargoItems.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpCargoItems.Location = new System.Drawing.Point(30, 344);
            this.grpCargoItems.Name = "grpCargoItems";
            this.grpCargoItems.Size = new System.Drawing.Size(1180, 305);
            this.grpCargoItems.TabIndex = 3;
            this.grpCargoItems.TabStop = false;
            this.grpCargoItems.Text = "Manifest Cargo Items";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(21, 46);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(101, 25);
            this.label9.TabIndex = 0;
            this.label9.Text = "Cargo Item";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(408, 46);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(116, 25);
            this.label10.TabIndex = 1;
            this.label10.Text = "Required Qty";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(767, 46);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(115, 25);
            this.label11.TabIndex = 2;
            this.label11.Text = "Recieved Qty";
            // 
            // cmbCargoItem
            // 
            this.cmbCargoItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCargoItem.FormattingEnabled = true;
            this.cmbCargoItem.Location = new System.Drawing.Point(26, 74);
            this.cmbCargoItem.Name = "cmbCargoItem";
            this.cmbCargoItem.Size = new System.Drawing.Size(215, 33);
            this.cmbCargoItem.TabIndex = 3;
            // 
            // nudRequiredQty
            // 
            this.nudRequiredQty.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudRequiredQty.Location = new System.Drawing.Point(413, 76);
            this.nudRequiredQty.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudRequiredQty.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudRequiredQty.Name = "nudRequiredQty";
            this.nudRequiredQty.Size = new System.Drawing.Size(203, 31);
            this.nudRequiredQty.TabIndex = 4;
            this.nudRequiredQty.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // nudRecievedQty
            // 
            this.nudRecievedQty.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudRecievedQty.Location = new System.Drawing.Point(762, 76);
            this.nudRecievedQty.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudRecievedQty.Name = "nudRecievedQty";
            this.nudRecievedQty.Size = new System.Drawing.Size(208, 31);
            this.nudRecievedQty.TabIndex = 5;
            this.nudRecievedQty.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnAddItem
            // 
            this.btnAddItem.BackColor = System.Drawing.Color.SeaGreen;
            this.btnAddItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddItem.Location = new System.Drawing.Point(121, 133);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(140, 40);
            this.btnAddItem.TabIndex = 6;
            this.btnAddItem.Text = "Add Item";
            this.btnAddItem.UseVisualStyleBackColor = false;
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // btnUpdateItem
            // 
            this.btnUpdateItem.BackColor = System.Drawing.Color.SteelBlue;
            this.btnUpdateItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateItem.Location = new System.Drawing.Point(320, 133);
            this.btnUpdateItem.Name = "btnUpdateItem";
            this.btnUpdateItem.Size = new System.Drawing.Size(155, 40);
            this.btnUpdateItem.TabIndex = 7;
            this.btnUpdateItem.Text = "Update Item";
            this.btnUpdateItem.UseVisualStyleBackColor = false;
            this.btnUpdateItem.Click += new System.EventHandler(this.btnUpdateItem_Click);
            // 
            // btnRemoveItm
            // 
            this.btnRemoveItm.BackColor = System.Drawing.Color.IndianRed;
            this.btnRemoveItm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveItm.Location = new System.Drawing.Point(527, 133);
            this.btnRemoveItm.Name = "btnRemoveItm";
            this.btnRemoveItm.Size = new System.Drawing.Size(155, 40);
            this.btnRemoveItm.TabIndex = 8;
            this.btnRemoveItm.Text = "Remove Item";
            this.btnRemoveItm.UseVisualStyleBackColor = false;
            this.btnRemoveItm.Click += new System.EventHandler(this.btnRemoveItm_Click);
            // 
            // btnClearItem
            // 
            this.btnClearItem.BackColor = System.Drawing.Color.DimGray;
            this.btnClearItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearItem.Location = new System.Drawing.Point(736, 133);
            this.btnClearItem.Name = "btnClearItem";
            this.btnClearItem.Size = new System.Drawing.Size(130, 40);
            this.btnClearItem.TabIndex = 9;
            this.btnClearItem.Text = "Clear Item";
            this.btnClearItem.UseVisualStyleBackColor = false;
            this.btnClearItem.Click += new System.EventHandler(this.btnClearItem_Click);
            // 
            // dgvManifestCargo
            // 
            this.dgvManifestCargo.AllowUserToAddRows = false;
            this.dgvManifestCargo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvManifestCargo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvManifestCargo.Location = new System.Drawing.Point(26, 198);
            this.dgvManifestCargo.MultiSelect = false;
            this.dgvManifestCargo.Name = "dgvManifestCargo";
            this.dgvManifestCargo.ReadOnly = true;
            this.dgvManifestCargo.RowHeadersVisible = false;
            this.dgvManifestCargo.RowHeadersWidth = 62;
            this.dgvManifestCargo.RowTemplate.Height = 28;
            this.dgvManifestCargo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvManifestCargo.Size = new System.Drawing.Size(1120, 86);
            this.dgvManifestCargo.TabIndex = 4;
            this.dgvManifestCargo.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvManifestCargo_CellClick);
            // 
            // btnAddManifest
            // 
            this.btnAddManifest.BackColor = System.Drawing.Color.SeaGreen;
            this.btnAddManifest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddManifest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddManifest.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddManifest.Location = new System.Drawing.Point(151, 666);
            this.btnAddManifest.Name = "btnAddManifest";
            this.btnAddManifest.Size = new System.Drawing.Size(140, 40);
            this.btnAddManifest.TabIndex = 7;
            this.btnAddManifest.Text = "Add Manifest";
            this.btnAddManifest.UseVisualStyleBackColor = false;
            this.btnAddManifest.Click += new System.EventHandler(this.btnAddManifest_Click);
            // 
            // btnUpdateManifest
            // 
            this.btnUpdateManifest.BackColor = System.Drawing.Color.SteelBlue;
            this.btnUpdateManifest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateManifest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateManifest.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateManifest.Location = new System.Drawing.Point(339, 666);
            this.btnUpdateManifest.Name = "btnUpdateManifest";
            this.btnUpdateManifest.Size = new System.Drawing.Size(166, 40);
            this.btnUpdateManifest.TabIndex = 8;
            this.btnUpdateManifest.Text = "Update Manifest";
            this.btnUpdateManifest.UseVisualStyleBackColor = false;
            this.btnUpdateManifest.Click += new System.EventHandler(this.btnUpdateManifest_Click);
            // 
            // btnDeleteManifest
            // 
            this.btnDeleteManifest.BackColor = System.Drawing.Color.IndianRed;
            this.btnDeleteManifest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteManifest.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteManifest.Location = new System.Drawing.Point(557, 666);
            this.btnDeleteManifest.Name = "btnDeleteManifest";
            this.btnDeleteManifest.Size = new System.Drawing.Size(173, 40);
            this.btnDeleteManifest.TabIndex = 9;
            this.btnDeleteManifest.Text = "Remove Manifest";
            this.btnDeleteManifest.UseVisualStyleBackColor = false;
            this.btnDeleteManifest.Click += new System.EventHandler(this.btnDeleteManifest_Click);
            // 
            // btnClearManifest
            // 
            this.btnClearManifest.BackColor = System.Drawing.Color.DimGray;
            this.btnClearManifest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearManifest.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearManifest.Location = new System.Drawing.Point(766, 666);
            this.btnClearManifest.Name = "btnClearManifest";
            this.btnClearManifest.Size = new System.Drawing.Size(130, 40);
            this.btnClearManifest.TabIndex = 10;
            this.btnClearManifest.Text = "Clear";
            this.btnClearManifest.UseVisualStyleBackColor = false;
            this.btnClearManifest.Click += new System.EventHandler(this.btnClearManifest_Click);
            // 
            // dgvManifests
            // 
            this.dgvManifests.AllowUserToAddRows = false;
            this.dgvManifests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvManifests.Location = new System.Drawing.Point(30, 737);
            this.dgvManifests.MultiSelect = false;
            this.dgvManifests.Name = "dgvManifests";
            this.dgvManifests.ReadOnly = true;
            this.dgvManifests.RowHeadersWidth = 62;
            this.dgvManifests.RowTemplate.Height = 28;
            this.dgvManifests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvManifests.Size = new System.Drawing.Size(1180, 258);
            this.dgvManifests.TabIndex = 11;
            this.dgvManifests.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvManifests_CellClick);
            // 
            // SupplyManifestForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1309, 1055);
            this.Controls.Add(this.dgvManifests);
            this.Controls.Add(this.btnClearManifest);
            this.Controls.Add(this.btnDeleteManifest);
            this.Controls.Add(this.btnUpdateManifest);
            this.Controls.Add(this.btnAddManifest);
            this.Controls.Add(this.grpCargoItems);
            this.Controls.Add(this.grpManifestInfo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "SupplyManifestForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Supply Manifest Management";
            this.grpManifestInfo.ResumeLayout(false);
            this.grpManifestInfo.PerformLayout();
            this.grpCargoItems.ResumeLayout(false);
            this.grpCargoItems.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRequiredQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRecievedQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvManifestCargo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvManifests)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox grpManifestInfo;
        private System.Windows.Forms.TextBox txtManifestID;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpIssueDate;
        private System.Windows.Forms.ComboBox cmbMission;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtManifestCode;
        private System.Windows.Forms.TextBox txtTotalMass;
        private System.Windows.Forms.ComboBox cmbShipmentStatus;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox grpCargoItems;
        private System.Windows.Forms.NumericUpDown nudRequiredQty;
        private System.Windows.Forms.ComboBox cmbCargoItem;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnUpdateItem;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.NumericUpDown nudRecievedQty;
        private System.Windows.Forms.Button btnClearItem;
        private System.Windows.Forms.Button btnRemoveItm;
        private System.Windows.Forms.DataGridView dgvManifestCargo;
        private System.Windows.Forms.Button btnAddManifest;
        private System.Windows.Forms.Button btnUpdateManifest;
        private System.Windows.Forms.Button btnDeleteManifest;
        private System.Windows.Forms.Button btnClearManifest;
        private System.Windows.Forms.DataGridView dgvManifests;
    }
}