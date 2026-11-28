namespace DVLD.Applications.Local_Driving_License
{
    partial class frmManageLocalDrivingLicApp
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblRecordsCount = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cmsMnageLocalApps = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem6 = new System.Windows.Forms.ToolStripSeparator();
            this.tbFilterValue = new System.Windows.Forms.TextBox();
            this.cbFilterBy = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbIsActive = new System.Windows.Forms.ComboBox();
            this.bigLabel1 = new ReaLTaiizor.Controls.BigLabel();
            this.btnAddNewLocalApp = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.cmsShowAppDetails = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsAddNewLocalApp = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsEditApp = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsDeleteApp = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsCancelApp = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsScheduleTests = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsScheduleVisionTest = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsScheduleWrittenTest = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsScheduleStreetTest = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsIssueDrivingLicenseFirstTime = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsShowLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsShowPersonLicenseHistory = new System.Windows.Forms.ToolStripMenuItem();
            this.dgvAllLocalApps = new ReaLTaiizor.Controls.PoisonDataGridView();
            this.cmsMnageLocalApps.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllLocalApps)).BeginInit();
            this.SuspendLayout();
            // 
            // lblRecordsCount
            // 
            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordsCount.Location = new System.Drawing.Point(130, 659);
            this.lblRecordsCount.Name = "lblRecordsCount";
            this.lblRecordsCount.Size = new System.Drawing.Size(18, 20);
            this.lblRecordsCount.TabIndex = 25;
            this.lblRecordsCount.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(23, 659);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 20);
            this.label3.TabIndex = 24;
            this.label3.Text = "# Records:";
            // 
            // cmsMnageLocalApps
            // 
            this.cmsMnageLocalApps.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsMnageLocalApps.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cmsShowAppDetails,
            this.toolStripMenuItem1,
            this.cmsAddNewLocalApp,
            this.cmsEditApp,
            this.cmsDeleteApp,
            this.toolStripMenuItem2,
            this.cmsCancelApp,
            this.toolStripMenuItem3,
            this.cmsScheduleTests,
            this.toolStripMenuItem4,
            this.cmsIssueDrivingLicenseFirstTime,
            this.toolStripMenuItem5,
            this.cmsShowLicense,
            this.toolStripMenuItem6,
            this.cmsShowPersonLicenseHistory});
            this.cmsMnageLocalApps.Name = "cmsMnageLocalApps";
            this.cmsMnageLocalApps.Size = new System.Drawing.Size(317, 454);
            this.cmsMnageLocalApps.Opening += new System.ComponentModel.CancelEventHandler(this.cmsMnageLocalApps_Opening);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(313, 6);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(313, 6);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(313, 6);
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(313, 6);
            // 
            // toolStripMenuItem5
            // 
            this.toolStripMenuItem5.Name = "toolStripMenuItem5";
            this.toolStripMenuItem5.Size = new System.Drawing.Size(313, 6);
            // 
            // toolStripMenuItem6
            // 
            this.toolStripMenuItem6.Name = "toolStripMenuItem6";
            this.toolStripMenuItem6.Size = new System.Drawing.Size(313, 6);
            // 
            // tbFilterValue
            // 
            this.tbFilterValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbFilterValue.Location = new System.Drawing.Point(317, 241);
            this.tbFilterValue.Name = "tbFilterValue";
            this.tbFilterValue.Size = new System.Drawing.Size(239, 27);
            this.tbFilterValue.TabIndex = 22;
            this.tbFilterValue.Visible = false;
            this.tbFilterValue.TextChanged += new System.EventHandler(this.tbFilterValue_TextChanged);
            this.tbFilterValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbFilterValue_KeyPress);
            // 
            // cbFilterBy
            // 
            this.cbFilterBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterBy.FormattingEnabled = true;
            this.cbFilterBy.Items.AddRange(new object[] {
            "None",
            "L.D.L App ID",
            "National Number",
            "Full Name",
            "Status"});
            this.cbFilterBy.Location = new System.Drawing.Point(116, 241);
            this.cbFilterBy.Name = "cbFilterBy";
            this.cbFilterBy.Size = new System.Drawing.Size(185, 24);
            this.cbFilterBy.TabIndex = 21;
            this.cbFilterBy.SelectedIndexChanged += new System.EventHandler(this.cbFilterBy_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(23, 241);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 20);
            this.label2.TabIndex = 19;
            this.label2.Text = "Filter By:";
            // 
            // cbIsActive
            // 
            this.cbIsActive.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbIsActive.FormattingEnabled = true;
            this.cbIsActive.Items.AddRange(new object[] {
            "None",
            "L.D.L App ID",
            "National Number",
            "Full Name",
            "Status"});
            this.cbIsActive.Location = new System.Drawing.Point(317, 244);
            this.cbIsActive.Name = "cbIsActive";
            this.cbIsActive.Size = new System.Drawing.Size(185, 24);
            this.cbIsActive.TabIndex = 21;
            this.cbIsActive.SelectedIndexChanged += new System.EventHandler(this.cbFilterBy_SelectedIndexChanged);
            // 
            // bigLabel1
            // 
            this.bigLabel1.AutoSize = true;
            this.bigLabel1.BackColor = System.Drawing.Color.Transparent;
            this.bigLabel1.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bigLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(165)))), ((int)(((byte)(123)))));
            this.bigLabel1.Location = new System.Drawing.Point(336, 175);
            this.bigLabel1.Name = "bigLabel1";
            this.bigLabel1.Size = new System.Drawing.Size(600, 50);
            this.bigLabel1.TabIndex = 29;
            this.bigLabel1.Text = "Local Driving License Applicaiton";
            // 
            // btnAddNewLocalApp
            // 
            this.btnAddNewLocalApp.Image = global::DVLD.Properties.Resources.Application_Types_64;
            this.btnAddNewLocalApp.Location = new System.Drawing.Point(1202, 183);
            this.btnAddNewLocalApp.Name = "btnAddNewLocalApp";
            this.btnAddNewLocalApp.Size = new System.Drawing.Size(93, 82);
            this.btnAddNewLocalApp.TabIndex = 26;
            this.btnAddNewLocalApp.UseVisualStyleBackColor = true;
            this.btnAddNewLocalApp.Click += new System.EventHandler(this.btnAddNewLocalApp_Click);
            // 
            // btnClose
            // 
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Image = global::DVLD.Properties.Resources.Close_32;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(1180, 659);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(108, 42);
            this.btnClose.TabIndex = 27;
            this.btnClose.Text = "     Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::DVLD.Properties.Resources.Application_Types_512;
            this.pictureBox1.Location = new System.Drawing.Point(545, -8);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(176, 180);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 17;
            this.pictureBox1.TabStop = false;
            // 
            // cmsShowAppDetails
            // 
            this.cmsShowAppDetails.Image = global::DVLD.Properties.Resources.Person_32;
            this.cmsShowAppDetails.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.cmsShowAppDetails.Name = "cmsShowAppDetails";
            this.cmsShowAppDetails.Size = new System.Drawing.Size(316, 46);
            this.cmsShowAppDetails.Text = "Show Application Details";
            this.cmsShowAppDetails.Click += new System.EventHandler(this.cmsShowAppDetails_Click);
            // 
            // cmsAddNewLocalApp
            // 
            this.cmsAddNewLocalApp.Image = global::DVLD.Properties.Resources.Manage_Applications_32;
            this.cmsAddNewLocalApp.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.cmsAddNewLocalApp.Name = "cmsAddNewLocalApp";
            this.cmsAddNewLocalApp.Size = new System.Drawing.Size(316, 46);
            this.cmsAddNewLocalApp.Text = "Add New Local App";
            this.cmsAddNewLocalApp.Click += new System.EventHandler(this.addNewLocalAppToolStripMenuItem_Click);
            // 
            // cmsEditApp
            // 
            this.cmsEditApp.Image = global::DVLD.Properties.Resources.edit_32;
            this.cmsEditApp.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.cmsEditApp.Name = "cmsEditApp";
            this.cmsEditApp.Size = new System.Drawing.Size(316, 46);
            this.cmsEditApp.Text = "Edit Application";
            this.cmsEditApp.Click += new System.EventHandler(this.editLocalAppToolStripMenuItem_Click);
            // 
            // cmsDeleteApp
            // 
            this.cmsDeleteApp.Image = global::DVLD.Properties.Resources.Delete_32_2;
            this.cmsDeleteApp.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.cmsDeleteApp.Name = "cmsDeleteApp";
            this.cmsDeleteApp.Size = new System.Drawing.Size(316, 46);
            this.cmsDeleteApp.Text = "Delete Application";
            this.cmsDeleteApp.Click += new System.EventHandler(this.cmsDeleteApp_Click);
            // 
            // cmsCancelApp
            // 
            this.cmsCancelApp.Image = global::DVLD.Properties.Resources.Delete_32;
            this.cmsCancelApp.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.cmsCancelApp.Name = "cmsCancelApp";
            this.cmsCancelApp.Size = new System.Drawing.Size(316, 46);
            this.cmsCancelApp.Text = "Cancel Application";
            this.cmsCancelApp.Click += new System.EventHandler(this.cmsCancelApp_Click);
            // 
            // cmsScheduleTests
            // 
            this.cmsScheduleTests.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cmsScheduleVisionTest,
            this.cmsScheduleWrittenTest,
            this.cmsScheduleStreetTest});
            this.cmsScheduleTests.Image = global::DVLD.Properties.Resources.Schedule_Test_32;
            this.cmsScheduleTests.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.cmsScheduleTests.Name = "cmsScheduleTests";
            this.cmsScheduleTests.Size = new System.Drawing.Size(316, 46);
            this.cmsScheduleTests.Text = "Schedule Tests";
            // 
            // cmsScheduleVisionTest
            // 
            this.cmsScheduleVisionTest.Image = global::DVLD.Properties.Resources.Vision_Test_32;
            this.cmsScheduleVisionTest.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.cmsScheduleVisionTest.Name = "cmsScheduleVisionTest";
            this.cmsScheduleVisionTest.Size = new System.Drawing.Size(247, 38);
            this.cmsScheduleVisionTest.Text = "Schedule Vision Test";
            this.cmsScheduleVisionTest.Click += new System.EventHandler(this.cmsScheduleVisionTest_Click);
            // 
            // cmsScheduleWrittenTest
            // 
            this.cmsScheduleWrittenTest.Image = global::DVLD.Properties.Resources.Written_Test_32;
            this.cmsScheduleWrittenTest.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.cmsScheduleWrittenTest.Name = "cmsScheduleWrittenTest";
            this.cmsScheduleWrittenTest.Size = new System.Drawing.Size(247, 38);
            this.cmsScheduleWrittenTest.Text = "Schedule Written Test";
            this.cmsScheduleWrittenTest.Click += new System.EventHandler(this.cmsScheduleWrittenTest_Click);
            // 
            // cmsScheduleStreetTest
            // 
            this.cmsScheduleStreetTest.Image = global::DVLD.Properties.Resources.Street_Test_32;
            this.cmsScheduleStreetTest.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.cmsScheduleStreetTest.Name = "cmsScheduleStreetTest";
            this.cmsScheduleStreetTest.Size = new System.Drawing.Size(247, 38);
            this.cmsScheduleStreetTest.Text = "Schedule Street Test";
            this.cmsScheduleStreetTest.Click += new System.EventHandler(this.cmsScheduleStreetTest_Click);
            // 
            // cmsIssueDrivingLicenseFirstTime
            // 
            this.cmsIssueDrivingLicenseFirstTime.Image = global::DVLD.Properties.Resources.IssueDrivingLicense_32;
            this.cmsIssueDrivingLicenseFirstTime.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.cmsIssueDrivingLicenseFirstTime.Name = "cmsIssueDrivingLicenseFirstTime";
            this.cmsIssueDrivingLicenseFirstTime.Size = new System.Drawing.Size(316, 46);
            this.cmsIssueDrivingLicenseFirstTime.Text = "Issue Driving License (First Time)";
            this.cmsIssueDrivingLicenseFirstTime.Click += new System.EventHandler(this.cmsIssueDrivingLicenseFirstTime_Click);
            // 
            // cmsShowLicense
            // 
            this.cmsShowLicense.Image = global::DVLD.Properties.Resources.LocalDriving_License;
            this.cmsShowLicense.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.cmsShowLicense.Name = "cmsShowLicense";
            this.cmsShowLicense.Size = new System.Drawing.Size(316, 46);
            this.cmsShowLicense.Text = "Show License";
            this.cmsShowLicense.Click += new System.EventHandler(this.cmsShowLicense_Click);
            // 
            // cmsShowPersonLicenseHistory
            // 
            this.cmsShowPersonLicenseHistory.Image = global::DVLD.Properties.Resources.Person_32;
            this.cmsShowPersonLicenseHistory.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.cmsShowPersonLicenseHistory.Name = "cmsShowPersonLicenseHistory";
            this.cmsShowPersonLicenseHistory.Size = new System.Drawing.Size(316, 46);
            this.cmsShowPersonLicenseHistory.Text = "Show Person License History";
            this.cmsShowPersonLicenseHistory.Click += new System.EventHandler(this.cmsShowPersonLicenseHistory_Click);
            // 
            // dgvAllLocalApps
            // 
            this.dgvAllLocalApps.AllowUserToAddRows = false;
            this.dgvAllLocalApps.AllowUserToDeleteRows = false;
            this.dgvAllLocalApps.AllowUserToOrderColumns = true;
            this.dgvAllLocalApps.AllowUserToResizeRows = false;
            this.dgvAllLocalApps.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvAllLocalApps.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvAllLocalApps.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgvAllLocalApps.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(138)))), ((int)(((byte)(101)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(154)))), ((int)(((byte)(108)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAllLocalApps.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvAllLocalApps.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllLocalApps.ContextMenuStrip = this.cmsMnageLocalApps;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(154)))), ((int)(((byte)(108)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAllLocalApps.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvAllLocalApps.EnableHeadersVisualStyles = false;
            this.dgvAllLocalApps.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.dgvAllLocalApps.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvAllLocalApps.Location = new System.Drawing.Point(12, 274);
            this.dgvAllLocalApps.Name = "dgvAllLocalApps";
            this.dgvAllLocalApps.ReadOnly = true;
            this.dgvAllLocalApps.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(138)))), ((int)(((byte)(101)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(154)))), ((int)(((byte)(108)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAllLocalApps.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvAllLocalApps.RowHeadersWidth = 51;
            this.dgvAllLocalApps.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvAllLocalApps.RowTemplate.Height = 24;
            this.dgvAllLocalApps.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAllLocalApps.Size = new System.Drawing.Size(1283, 379);
            this.dgvAllLocalApps.TabIndex = 30;
            // 
            // frmManageLocalDrivingLicApp
            // 
            this.AcceptButton = this.btnAddNewLocalApp;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1307, 706);
            this.Controls.Add(this.dgvAllLocalApps);
            this.Controls.Add(this.bigLabel1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblRecordsCount);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnAddNewLocalApp);
            this.Controls.Add(this.tbFilterValue);
            this.Controls.Add(this.cbIsActive);
            this.Controls.Add(this.cbFilterBy);
            this.Controls.Add(this.label2);
            this.Name = "frmManageLocalDrivingLicApp";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmManageLocalDrivingLicApp";
            this.Load += new System.EventHandler(this.frmManageLocalDrivingLicApp_Load);
            this.cmsMnageLocalApps.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllLocalApps)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnAddNewLocalApp;
        private System.Windows.Forms.TextBox tbFilterValue;
        private System.Windows.Forms.ComboBox cbFilterBy;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ContextMenuStrip cmsMnageLocalApps;
        private System.Windows.Forms.ToolStripMenuItem cmsAddNewLocalApp;
        private System.Windows.Forms.ToolStripMenuItem cmsEditApp;
        private System.Windows.Forms.ToolStripMenuItem cmsShowAppDetails;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem cmsDeleteApp;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem cmsCancelApp;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem cmsScheduleTests;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem4;
        private System.Windows.Forms.ToolStripMenuItem cmsIssueDrivingLicenseFirstTime;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem5;
        private System.Windows.Forms.ToolStripMenuItem cmsShowLicense;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem6;
        private System.Windows.Forms.ToolStripMenuItem cmsShowPersonLicenseHistory;
        private System.Windows.Forms.ToolStripMenuItem cmsScheduleVisionTest;
        private System.Windows.Forms.ToolStripMenuItem cmsScheduleWrittenTest;
        private System.Windows.Forms.ToolStripMenuItem cmsScheduleStreetTest;
        private System.Windows.Forms.ComboBox cbIsActive;
        private ReaLTaiizor.Controls.BigLabel bigLabel1;
        private ReaLTaiizor.Controls.PoisonDataGridView dgvAllLocalApps;
    }
}