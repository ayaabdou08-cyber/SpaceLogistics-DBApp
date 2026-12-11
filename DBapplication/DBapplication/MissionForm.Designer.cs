namespace DBapplication
{
    partial class MissionForm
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
            this.grpMissionInfo = new System.Windows.Forms.GroupBox();
            this.txtObjective = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbClassification = new System.Windows.Forms.ComboBox();
            this.txtMissionName = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtMissionCode = new System.Windows.Forms.TextBox();
            this.txtMissionID = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.grpSchedule = new System.Windows.Forms.GroupBox();
            this.cmbMissionStatus = new System.Windows.Forms.ComboBox();
            this.dtpActualLaunch = new System.Windows.Forms.DateTimePicker();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.dtpPlannedReturn = new System.Windows.Forms.DateTimePicker();
            this.dtpPlannedLaunch = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.dgvMissions = new System.Windows.Forms.DataGridView();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.grpAllocation = new System.Windows.Forms.GroupBox();
            this.txtLaunchWindow = new System.Windows.Forms.TextBox();
            this.cmbOutpost = new System.Windows.Forms.ComboBox();
            this.cmbPlanner = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.cmbCelestialBody = new System.Windows.Forms.ComboBox();
            this.cmbLaunchpad = new System.Windows.Forms.ComboBox();
            this.cmbSpacecraft = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.grpMissionInfo.SuspendLayout();
            this.grpSchedule.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMissions)).BeginInit();
            this.grpAllocation.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(440, 48);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "MISSION MANAGEMENT";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitle.Location = new System.Drawing.Point(33, 68);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(431, 25);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Create, manage and track space exploration missions";
            // 
            // grpMissionInfo
            // 
            this.grpMissionInfo.Controls.Add(this.txtObjective);
            this.grpMissionInfo.Controls.Add(this.label5);
            this.grpMissionInfo.Controls.Add(this.cmbClassification);
            this.grpMissionInfo.Controls.Add(this.txtMissionName);
            this.grpMissionInfo.Controls.Add(this.label4);
            this.grpMissionInfo.Controls.Add(this.label3);
            this.grpMissionInfo.Controls.Add(this.txtMissionCode);
            this.grpMissionInfo.Controls.Add(this.txtMissionID);
            this.grpMissionInfo.Controls.Add(this.label2);
            this.grpMissionInfo.Controls.Add(this.label1);
            this.grpMissionInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpMissionInfo.Location = new System.Drawing.Point(30, 100);
            this.grpMissionInfo.Name = "grpMissionInfo";
            this.grpMissionInfo.Size = new System.Drawing.Size(500, 250);
            this.grpMissionInfo.TabIndex = 2;
            this.grpMissionInfo.TabStop = false;
            this.grpMissionInfo.Text = "Mission Information";
            // 
            // txtObjective
            // 
            this.txtObjective.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtObjective.Location = new System.Drawing.Point(8, 197);
            this.txtObjective.Name = "txtObjective";
            this.txtObjective.Size = new System.Drawing.Size(410, 28);
            this.txtObjective.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(6, 172);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(150, 22);
            this.label5.TabIndex = 8;
            this.label5.Text = "Mission Objective";
            // 
            // cmbClassification
            // 
            this.cmbClassification.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClassification.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbClassification.FormattingEnabled = true;
            this.cmbClassification.Location = new System.Drawing.Point(240, 124);
            this.cmbClassification.Name = "cmbClassification";
            this.cmbClassification.Size = new System.Drawing.Size(178, 30);
            this.cmbClassification.TabIndex = 7;
            // 
            // txtMissionName
            // 
            this.txtMissionName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMissionName.Location = new System.Drawing.Point(10, 124);
            this.txtMissionName.Name = "txtMissionName";
            this.txtMissionName.Size = new System.Drawing.Size(152, 28);
            this.txtMissionName.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(243, 99);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(116, 22);
            this.label4.TabIndex = 5;
            this.label4.Text = "Classification";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 99);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(122, 22);
            this.label3.TabIndex = 4;
            this.label3.Text = "Mission Name";
            // 
            // txtMissionCode
            // 
            this.txtMissionCode.Location = new System.Drawing.Point(247, 56);
            this.txtMissionCode.Name = "txtMissionCode";
            this.txtMissionCode.Size = new System.Drawing.Size(171, 35);
            this.txtMissionCode.TabIndex = 3;
            // 
            // txtMissionID
            // 
            this.txtMissionID.Location = new System.Drawing.Point(10, 56);
            this.txtMissionID.Multiline = true;
            this.txtMissionID.Name = "txtMissionID";
            this.txtMissionID.ReadOnly = true;
            this.txtMissionID.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMissionID.Size = new System.Drawing.Size(100, 26);
            this.txtMissionID.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(243, 31);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(118, 22);
            this.label2.TabIndex = 1;
            this.label2.Text = "Mission Code";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mission ID";
            // 
            // grpSchedule
            // 
            this.grpSchedule.Controls.Add(this.cmbMissionStatus);
            this.grpSchedule.Controls.Add(this.dtpActualLaunch);
            this.grpSchedule.Controls.Add(this.label9);
            this.grpSchedule.Controls.Add(this.label8);
            this.grpSchedule.Controls.Add(this.dtpPlannedReturn);
            this.grpSchedule.Controls.Add(this.dtpPlannedLaunch);
            this.grpSchedule.Controls.Add(this.label7);
            this.grpSchedule.Controls.Add(this.label6);
            this.grpSchedule.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpSchedule.Location = new System.Drawing.Point(550, 100);
            this.grpSchedule.Name = "grpSchedule";
            this.grpSchedule.Size = new System.Drawing.Size(500, 250);
            this.grpSchedule.TabIndex = 3;
            this.grpSchedule.TabStop = false;
            this.grpSchedule.Text = "Mission Schedule";
            // 
            // cmbMissionStatus
            // 
            this.cmbMissionStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMissionStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMissionStatus.FormattingEnabled = true;
            this.cmbMissionStatus.Location = new System.Drawing.Point(260, 162);
            this.cmbMissionStatus.Name = "cmbMissionStatus";
            this.cmbMissionStatus.Size = new System.Drawing.Size(199, 30);
            this.cmbMissionStatus.TabIndex = 7;
            // 
            // dtpActualLaunch
            // 
            this.dtpActualLaunch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpActualLaunch.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpActualLaunch.Location = new System.Drawing.Point(19, 166);
            this.dtpActualLaunch.Name = "dtpActualLaunch";
            this.dtpActualLaunch.ShowCheckBox = true;
            this.dtpActualLaunch.Size = new System.Drawing.Size(200, 28);
            this.dtpActualLaunch.TabIndex = 6;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(255, 137);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(126, 22);
            this.label9.TabIndex = 5;
            this.label9.Text = "Mission Status";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(15, 137);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(124, 22);
            this.label8.TabIndex = 4;
            this.label8.Text = "Actual Launch";
            // 
            // dtpPlannedReturn
            // 
            this.dtpPlannedReturn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpPlannedReturn.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPlannedReturn.Location = new System.Drawing.Point(259, 59);
            this.dtpPlannedReturn.Name = "dtpPlannedReturn";
            this.dtpPlannedReturn.Size = new System.Drawing.Size(200, 28);
            this.dtpPlannedReturn.TabIndex = 3;
            // 
            // dtpPlannedLaunch
            // 
            this.dtpPlannedLaunch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpPlannedLaunch.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPlannedLaunch.Location = new System.Drawing.Point(19, 59);
            this.dtpPlannedLaunch.Name = "dtpPlannedLaunch";
            this.dtpPlannedLaunch.Size = new System.Drawing.Size(200, 28);
            this.dtpPlannedLaunch.TabIndex = 2;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(255, 31);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(135, 22);
            this.label7.TabIndex = 1;
            this.label7.Text = "Planned Return";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(15, 31);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(140, 22);
            this.label6.TabIndex = 0;
            this.label6.Text = "Planned Launch";
            // 
            // dgvMissions
            // 
            this.dgvMissions.AllowUserToAddRows = false;
            this.dgvMissions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMissions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMissions.Location = new System.Drawing.Point(30, 603);
            this.dgvMissions.MultiSelect = false;
            this.dgvMissions.Name = "dgvMissions";
            this.dgvMissions.ReadOnly = true;
            this.dgvMissions.RowHeadersWidth = 62;
            this.dgvMissions.RowTemplate.Height = 28;
            this.dgvMissions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMissions.Size = new System.Drawing.Size(1020, 250);
            this.dgvMissions.TabIndex = 4;
            this.dgvMissions.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMissions_CellClick);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.Green;
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(85, 557);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(190, 40);
            this.btnAdd.TabIndex = 5;
            this.btnAdd.Text = "Add Mission";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.SteelBlue;
            this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Location = new System.Drawing.Point(316, 557);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(190, 40);
            this.btnUpdate.TabIndex = 6;
            this.btnUpdate.Text = "Update Mission";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.IndianRed;
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Location = new System.Drawing.Point(550, 557);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(190, 40);
            this.btnDelete.TabIndex = 7;
            this.btnDelete.Text = "Delete Mission";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(790, 557);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(190, 40);
            this.btnClear.TabIndex = 8;
            this.btnClear.Text = "Clear Fields";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // grpAllocation
            // 
            this.grpAllocation.Controls.Add(this.txtLaunchWindow);
            this.grpAllocation.Controls.Add(this.cmbOutpost);
            this.grpAllocation.Controls.Add(this.cmbPlanner);
            this.grpAllocation.Controls.Add(this.label15);
            this.grpAllocation.Controls.Add(this.label14);
            this.grpAllocation.Controls.Add(this.label13);
            this.grpAllocation.Controls.Add(this.cmbCelestialBody);
            this.grpAllocation.Controls.Add(this.cmbLaunchpad);
            this.grpAllocation.Controls.Add(this.cmbSpacecraft);
            this.grpAllocation.Controls.Add(this.label12);
            this.grpAllocation.Controls.Add(this.label11);
            this.grpAllocation.Controls.Add(this.label10);
            this.grpAllocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpAllocation.Location = new System.Drawing.Point(220, 356);
            this.grpAllocation.Name = "grpAllocation";
            this.grpAllocation.Size = new System.Drawing.Size(659, 195);
            this.grpAllocation.TabIndex = 9;
            this.grpAllocation.TabStop = false;
            this.grpAllocation.Text = "Mission Allocation";
            // 
            // txtLaunchWindow
            // 
            this.txtLaunchWindow.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLaunchWindow.Location = new System.Drawing.Point(428, 138);
            this.txtLaunchWindow.MaxLength = 50;
            this.txtLaunchWindow.Name = "txtLaunchWindow";
            this.txtLaunchWindow.Size = new System.Drawing.Size(168, 28);
            this.txtLaunchWindow.TabIndex = 11;
            // 
            // cmbOutpost
            // 
            this.cmbOutpost.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOutpost.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbOutpost.FormattingEnabled = true;
            this.cmbOutpost.Location = new System.Drawing.Point(231, 136);
            this.cmbOutpost.Name = "cmbOutpost";
            this.cmbOutpost.Size = new System.Drawing.Size(158, 30);
            this.cmbOutpost.TabIndex = 10;
            // 
            // cmbPlanner
            // 
            this.cmbPlanner.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPlanner.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbPlanner.FormattingEnabled = true;
            this.cmbPlanner.Location = new System.Drawing.Point(10, 136);
            this.cmbPlanner.Name = "cmbPlanner";
            this.cmbPlanner.Size = new System.Drawing.Size(171, 30);
            this.cmbPlanner.TabIndex = 9;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(424, 111);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(138, 22);
            this.label15.TabIndex = 8;
            this.label15.Text = "Launch Window";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(227, 111);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(168, 22);
            this.label14.TabIndex = 7;
            this.label14.Text = "Destination Outpost";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(6, 111);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(72, 22);
            this.label13.TabIndex = 6;
            this.label13.Text = "Plannar";
            // 
            // cmbCelestialBody
            // 
            this.cmbCelestialBody.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCelestialBody.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCelestialBody.FormattingEnabled = true;
            this.cmbCelestialBody.Location = new System.Drawing.Point(428, 56);
            this.cmbCelestialBody.Name = "cmbCelestialBody";
            this.cmbCelestialBody.Size = new System.Drawing.Size(168, 30);
            this.cmbCelestialBody.TabIndex = 5;
            // 
            // cmbLaunchpad
            // 
            this.cmbLaunchpad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLaunchpad.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbLaunchpad.FormattingEnabled = true;
            this.cmbLaunchpad.Location = new System.Drawing.Point(231, 56);
            this.cmbLaunchpad.Name = "cmbLaunchpad";
            this.cmbLaunchpad.Size = new System.Drawing.Size(158, 30);
            this.cmbLaunchpad.TabIndex = 4;
            // 
            // cmbSpacecraft
            // 
            this.cmbSpacecraft.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSpacecraft.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSpacecraft.FormattingEnabled = true;
            this.cmbSpacecraft.Location = new System.Drawing.Point(10, 56);
            this.cmbSpacecraft.Name = "cmbSpacecraft";
            this.cmbSpacecraft.Size = new System.Drawing.Size(171, 30);
            this.cmbSpacecraft.TabIndex = 3;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(424, 31);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(125, 22);
            this.label12.TabIndex = 2;
            this.label12.Text = "Celestial Body";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(227, 31);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(99, 22);
            this.label11.TabIndex = 1;
            this.label11.Text = "Launchpad";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(6, 31);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(96, 22);
            this.label10.TabIndex = 0;
            this.label10.Text = "Spacecraft";
            // 
            // MissionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1178, 894);
            this.Controls.Add(this.grpAllocation);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dgvMissions);
            this.Controls.Add(this.grpSchedule);
            this.Controls.Add(this.grpMissionInfo);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1200, 950);
            this.Name = "MissionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mission Management";
            this.grpMissionInfo.ResumeLayout(false);
            this.grpMissionInfo.PerformLayout();
            this.grpSchedule.ResumeLayout(false);
            this.grpSchedule.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMissions)).EndInit();
            this.grpAllocation.ResumeLayout(false);
            this.grpAllocation.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.GroupBox grpMissionInfo;
        private System.Windows.Forms.TextBox txtMissionCode;
        private System.Windows.Forms.TextBox txtMissionID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtObjective;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbClassification;
        private System.Windows.Forms.TextBox txtMissionName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox grpSchedule;
        private System.Windows.Forms.DateTimePicker dtpPlannedReturn;
        private System.Windows.Forms.DateTimePicker dtpPlannedLaunch;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbMissionStatus;
        private System.Windows.Forms.DateTimePicker dtpActualLaunch;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView dgvMissions;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.GroupBox grpAllocation;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cmbCelestialBody;
        private System.Windows.Forms.ComboBox cmbLaunchpad;
        private System.Windows.Forms.ComboBox cmbSpacecraft;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtLaunchWindow;
        private System.Windows.Forms.ComboBox cmbOutpost;
        private System.Windows.Forms.ComboBox cmbPlanner;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
    }
}