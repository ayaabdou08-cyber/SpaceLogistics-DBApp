namespace DBapplication
{
    partial class ReceiveCargoForm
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
            this.grpSelect = new System.Windows.Forms.GroupBox();
            this.lblOutpost = new System.Windows.Forms.Label();
            this.cmbOutpost = new System.Windows.Forms.ComboBox();
            this.chkOpenOnly = new System.Windows.Forms.CheckBox();
            this.btnShow = new System.Windows.Forms.Button();
            this.dgvCargo = new System.Windows.Forms.DataGridView();
            this.grpReceive = new System.Windows.Forms.GroupBox();
            this.lblSelected = new System.Windows.Forms.Label();
            this.lblQty = new System.Windows.Forms.Label();
            this.nudReceiveQty = new System.Windows.Forms.NumericUpDown();
            this.btnReceive = new System.Windows.Forms.Button();
            this.btnReceiveAll = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCargo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudReceiveQty)).BeginInit();
            this.grpSelect.SuspendLayout();
            this.grpReceive.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(700, 52);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Receive Incoming Cargo";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblSubtitle.Location = new System.Drawing.Point(32, 72);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(800, 28);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Record the cargo that arrived at an outpost (updates Received_Qty of the manifest)";
            // 
            // grpSelect
            // 
            this.grpSelect.Location = new System.Drawing.Point(30, 110);
            this.grpSelect.Name = "grpSelect";
            this.grpSelect.Size = new System.Drawing.Size(1040, 90);
            this.grpSelect.TabIndex = 2;
            this.grpSelect.Text = "Outpost";
            this.grpSelect.TabStop = false;
            this.grpSelect.Controls.Add(this.lblOutpost);
            this.grpSelect.Controls.Add(this.cmbOutpost);
            this.grpSelect.Controls.Add(this.chkOpenOnly);
            this.grpSelect.Controls.Add(this.btnShow);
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
            this.cmbOutpost.Size = new System.Drawing.Size(340, 28);
            this.cmbOutpost.TabIndex = 4;
            this.cmbOutpost.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOutpost.FormattingEnabled = true;
            // 
            // chkOpenOnly
            // 
            this.chkOpenOnly.AutoSize = true;
            this.chkOpenOnly.Location = new System.Drawing.Point(480, 36);
            this.chkOpenOnly.Name = "chkOpenOnly";
            this.chkOpenOnly.Size = new System.Drawing.Size(330, 24);
            this.chkOpenOnly.TabIndex = 5;
            this.chkOpenOnly.Text = "Show only items still expected";
            this.chkOpenOnly.UseVisualStyleBackColor = true;
            this.chkOpenOnly.Checked = true;
            this.chkOpenOnly.CheckState = System.Windows.Forms.CheckState.Checked;
            // 
            // btnShow
            // 
            this.btnShow.Location = new System.Drawing.Point(850, 24);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(160, 40);
            this.btnShow.TabIndex = 6;
            this.btnShow.Text = "Show cargo";
            this.btnShow.UseVisualStyleBackColor = true;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // dgvCargo
            // 
            this.dgvCargo.Location = new System.Drawing.Point(30, 215);
            this.dgvCargo.Name = "dgvCargo";
            this.dgvCargo.Size = new System.Drawing.Size(1040, 340);
            this.dgvCargo.TabIndex = 7;
            this.dgvCargo.AllowUserToAddRows = false;
            this.dgvCargo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCargo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCargo.MultiSelect = false;
            this.dgvCargo.ReadOnly = true;
            this.dgvCargo.RowHeadersVisible = false;
            this.dgvCargo.RowHeadersWidth = 62;
            this.dgvCargo.RowTemplate.Height = 28;
            this.dgvCargo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCargo.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCargo_CellClick);
            this.dgvCargo.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvCargo_DataBindingComplete);
            // 
            // grpReceive
            // 
            this.grpReceive.Location = new System.Drawing.Point(30, 570);
            this.grpReceive.Name = "grpReceive";
            this.grpReceive.Size = new System.Drawing.Size(1040, 150);
            this.grpReceive.TabIndex = 8;
            this.grpReceive.Text = "Receive";
            this.grpReceive.TabStop = false;
            this.grpReceive.Controls.Add(this.lblSelected);
            this.grpReceive.Controls.Add(this.lblQty);
            this.grpReceive.Controls.Add(this.nudReceiveQty);
            this.grpReceive.Controls.Add(this.btnReceive);
            this.grpReceive.Controls.Add(this.btnReceiveAll);
            // 
            // lblSelected
            // 
            this.lblSelected.AutoSize = true;
            this.lblSelected.Location = new System.Drawing.Point(20, 34);
            this.lblSelected.Name = "lblSelected";
            this.lblSelected.Size = new System.Drawing.Size(120, 20);
            this.lblSelected.TabIndex = 9;
            this.lblSelected.Text = "Selected: choose a cargo line in the table above";
            // 
            // lblQty
            // 
            this.lblQty.AutoSize = true;
            this.lblQty.Location = new System.Drawing.Point(20, 88);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(120, 20);
            this.lblQty.TabIndex = 10;
            this.lblQty.Text = "Quantity received now";
            // 
            // nudReceiveQty
            // 
            this.nudReceiveQty.Location = new System.Drawing.Point(230, 84);
            this.nudReceiveQty.Name = "nudReceiveQty";
            this.nudReceiveQty.Size = new System.Drawing.Size(120, 26);
            this.nudReceiveQty.TabIndex = 11;
            // 
            // btnReceive
            // 
            this.btnReceive.Location = new System.Drawing.Point(380, 76);
            this.btnReceive.Name = "btnReceive";
            this.btnReceive.Size = new System.Drawing.Size(200, 45);
            this.btnReceive.TabIndex = 12;
            this.btnReceive.Text = "Receive";
            this.btnReceive.UseVisualStyleBackColor = true;
            this.btnReceive.Click += new System.EventHandler(this.btnReceive_Click);
            // 
            // btnReceiveAll
            // 
            this.btnReceiveAll.Location = new System.Drawing.Point(600, 76);
            this.btnReceiveAll.Name = "btnReceiveAll";
            this.btnReceiveAll.Size = new System.Drawing.Size(260, 45);
            this.btnReceiveAll.TabIndex = 13;
            this.btnReceiveAll.Text = "Receive all remaining";
            this.btnReceiveAll.UseVisualStyleBackColor = true;
            this.btnReceiveAll.Click += new System.EventHandler(this.btnReceiveAll_Click);
            // 
            // ReceiveCargoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1100, 740);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.grpSelect);
            this.Controls.Add(this.dgvCargo);
            this.Controls.Add(this.grpReceive);
            this.Name = "ReceiveCargoForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Receive Cargo Form";
            this.grpSelect.ResumeLayout(false);
            this.grpSelect.PerformLayout();
            this.grpReceive.ResumeLayout(false);
            this.grpReceive.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCargo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudReceiveQty)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.GroupBox grpSelect;
        private System.Windows.Forms.Label lblOutpost;
        private System.Windows.Forms.ComboBox cmbOutpost;
        private System.Windows.Forms.CheckBox chkOpenOnly;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.DataGridView dgvCargo;
        private System.Windows.Forms.GroupBox grpReceive;
        private System.Windows.Forms.Label lblSelected;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.NumericUpDown nudReceiveQty;
        private System.Windows.Forms.Button btnReceive;
        private System.Windows.Forms.Button btnReceiveAll;
    }
}