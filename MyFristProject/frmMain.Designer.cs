namespace MyFristProject
{
    partial class frmMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.applicationsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.drivingLicenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nawDrivingLicensesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.localLicensesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.internationalLicensesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.renweDrivingLicensesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.repleasmentForLostOrDamageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.releaseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.relatToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manageApplicationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.localDrivingLicenseApplicationListToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.internationalDrivingLicenseApplicationListToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.detainLicensesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmManageDetainedList = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmDetainLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmReleaseDetainedLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.mangeApplicationsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manageTestTypesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.peopleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.lgoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.curentUserInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.changePasswordToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.signOutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.applicationsToolStripMenuItem,
            this.peopleToolStripMenuItem,
            this.toolStripMenuItem1,
            this.toolStripMenuItem2,
            this.lgoutToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1346, 72);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // applicationsToolStripMenuItem
            // 
            this.applicationsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.drivingLicenToolStripMenuItem,
            this.manageApplicationToolStripMenuItem,
            this.detainLicensesToolStripMenuItem,
            this.mangeApplicationsToolStripMenuItem,
            this.manageTestTypesToolStripMenuItem});
            this.applicationsToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.applicationsToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("applicationsToolStripMenuItem.Image")));
            this.applicationsToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.applicationsToolStripMenuItem.Name = "applicationsToolStripMenuItem";
            this.applicationsToolStripMenuItem.Size = new System.Drawing.Size(182, 68);
            this.applicationsToolStripMenuItem.Text = "Applications";
            this.applicationsToolStripMenuItem.Click += new System.EventHandler(this.applicationsToolStripMenuItem_Click);
            // 
            // drivingLicenToolStripMenuItem
            // 
            this.drivingLicenToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.nawDrivingLicensesToolStripMenuItem,
            this.renweDrivingLicensesToolStripMenuItem,
            this.repleasmentForLostOrDamageToolStripMenuItem,
            this.releaseToolStripMenuItem,
            this.relatToolStripMenuItem});
            this.drivingLicenToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("drivingLicenToolStripMenuItem.Image")));
            this.drivingLicenToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.drivingLicenToolStripMenuItem.Name = "drivingLicenToolStripMenuItem";
            this.drivingLicenToolStripMenuItem.Size = new System.Drawing.Size(324, 70);
            this.drivingLicenToolStripMenuItem.Text = "Driving Licenses Services ";
            this.drivingLicenToolStripMenuItem.Click += new System.EventHandler(this.drivingLicenToolStripMenuItem_Click);
            // 
            // nawDrivingLicensesToolStripMenuItem
            // 
            this.nawDrivingLicensesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.localLicensesToolStripMenuItem,
            this.internationalLicensesToolStripMenuItem});
            this.nawDrivingLicensesToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("nawDrivingLicensesToolStripMenuItem.Image")));
            this.nawDrivingLicensesToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.nawDrivingLicensesToolStripMenuItem.Name = "nawDrivingLicensesToolStripMenuItem";
            this.nawDrivingLicensesToolStripMenuItem.Size = new System.Drawing.Size(415, 38);
            this.nawDrivingLicensesToolStripMenuItem.Text = "Naw Driving Licenses";
            // 
            // localLicensesToolStripMenuItem
            // 
            this.localLicensesToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("localLicensesToolStripMenuItem.Image")));
            this.localLicensesToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.localLicensesToolStripMenuItem.Name = "localLicensesToolStripMenuItem";
            this.localLicensesToolStripMenuItem.Size = new System.Drawing.Size(263, 38);
            this.localLicensesToolStripMenuItem.Text = "Local Licenses";
            this.localLicensesToolStripMenuItem.Click += new System.EventHandler(this.localLicensesToolStripMenuItem_Click);
            // 
            // internationalLicensesToolStripMenuItem
            // 
            this.internationalLicensesToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("internationalLicensesToolStripMenuItem.Image")));
            this.internationalLicensesToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.internationalLicensesToolStripMenuItem.Name = "internationalLicensesToolStripMenuItem";
            this.internationalLicensesToolStripMenuItem.Size = new System.Drawing.Size(263, 38);
            this.internationalLicensesToolStripMenuItem.Text = "International Licenses";
            this.internationalLicensesToolStripMenuItem.Click += new System.EventHandler(this.internationalLicensesToolStripMenuItem_Click);
            // 
            // renweDrivingLicensesToolStripMenuItem
            // 
            this.renweDrivingLicensesToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("renweDrivingLicensesToolStripMenuItem.Image")));
            this.renweDrivingLicensesToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.renweDrivingLicensesToolStripMenuItem.Name = "renweDrivingLicensesToolStripMenuItem";
            this.renweDrivingLicensesToolStripMenuItem.Size = new System.Drawing.Size(415, 38);
            this.renweDrivingLicensesToolStripMenuItem.Text = "Renwe Driving Licenses";
            this.renweDrivingLicensesToolStripMenuItem.Click += new System.EventHandler(this.renweDrivingLicensesToolStripMenuItem_Click);
            // 
            // repleasmentForLostOrDamageToolStripMenuItem
            // 
            this.repleasmentForLostOrDamageToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("repleasmentForLostOrDamageToolStripMenuItem.Image")));
            this.repleasmentForLostOrDamageToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.repleasmentForLostOrDamageToolStripMenuItem.Name = "repleasmentForLostOrDamageToolStripMenuItem";
            this.repleasmentForLostOrDamageToolStripMenuItem.Size = new System.Drawing.Size(415, 38);
            this.repleasmentForLostOrDamageToolStripMenuItem.Text = "Repleasment for Lost or Damage Licenses ";
            this.repleasmentForLostOrDamageToolStripMenuItem.Click += new System.EventHandler(this.repleasmentForLostOrDamageToolStripMenuItem_Click);
            // 
            // releaseToolStripMenuItem
            // 
            this.releaseToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("releaseToolStripMenuItem.Image")));
            this.releaseToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.releaseToolStripMenuItem.Name = "releaseToolStripMenuItem";
            this.releaseToolStripMenuItem.Size = new System.Drawing.Size(415, 38);
            this.releaseToolStripMenuItem.Text = "Release Detain Driving Licenses";
            this.releaseToolStripMenuItem.Click += new System.EventHandler(this.releaseToolStripMenuItem_Click);
            // 
            // relatToolStripMenuItem
            // 
            this.relatToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("relatToolStripMenuItem.Image")));
            this.relatToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.relatToolStripMenuItem.Name = "relatToolStripMenuItem";
            this.relatToolStripMenuItem.Size = new System.Drawing.Size(415, 38);
            this.relatToolStripMenuItem.Text = "Retake Test";
            this.relatToolStripMenuItem.Click += new System.EventHandler(this.relatToolStripMenuItem_Click);
            // 
            // manageApplicationToolStripMenuItem
            // 
            this.manageApplicationToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.localDrivingLicenseApplicationListToolStripMenuItem,
            this.internationalDrivingLicenseApplicationListToolStripMenuItem});
            this.manageApplicationToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("manageApplicationToolStripMenuItem.Image")));
            this.manageApplicationToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.manageApplicationToolStripMenuItem.Name = "manageApplicationToolStripMenuItem";
            this.manageApplicationToolStripMenuItem.Size = new System.Drawing.Size(324, 70);
            this.manageApplicationToolStripMenuItem.Text = "Manage Applications";
            this.manageApplicationToolStripMenuItem.Click += new System.EventHandler(this.manageApplicationToolStripMenuItem_Click);
            // 
            // localDrivingLicenseApplicationListToolStripMenuItem
            // 
            this.localDrivingLicenseApplicationListToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("localDrivingLicenseApplicationListToolStripMenuItem.Image")));
            this.localDrivingLicenseApplicationListToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.localDrivingLicenseApplicationListToolStripMenuItem.Name = "localDrivingLicenseApplicationListToolStripMenuItem";
            this.localDrivingLicenseApplicationListToolStripMenuItem.Size = new System.Drawing.Size(428, 38);
            this.localDrivingLicenseApplicationListToolStripMenuItem.Text = "Local DrivingLicenseApplicationList";
            this.localDrivingLicenseApplicationListToolStripMenuItem.Click += new System.EventHandler(this.localDrivingLicenseApplicationListToolStripMenuItem_Click);
            // 
            // internationalDrivingLicenseApplicationListToolStripMenuItem
            // 
            this.internationalDrivingLicenseApplicationListToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("internationalDrivingLicenseApplicationListToolStripMenuItem.Image")));
            this.internationalDrivingLicenseApplicationListToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.internationalDrivingLicenseApplicationListToolStripMenuItem.Name = "internationalDrivingLicenseApplicationListToolStripMenuItem";
            this.internationalDrivingLicenseApplicationListToolStripMenuItem.Size = new System.Drawing.Size(428, 38);
            this.internationalDrivingLicenseApplicationListToolStripMenuItem.Text = "International DrivingLicenseApplicationList";
            this.internationalDrivingLicenseApplicationListToolStripMenuItem.Click += new System.EventHandler(this.internationalDrivingLicenseApplicationListToolStripMenuItem_Click);
            // 
            // detainLicensesToolStripMenuItem
            // 
            this.detainLicensesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmManageDetainedList,
            this.tsmDetainLicense,
            this.tsmReleaseDetainedLicense});
            this.detainLicensesToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("detainLicensesToolStripMenuItem.Image")));
            this.detainLicensesToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.detainLicensesToolStripMenuItem.Name = "detainLicensesToolStripMenuItem";
            this.detainLicensesToolStripMenuItem.Size = new System.Drawing.Size(324, 70);
            this.detainLicensesToolStripMenuItem.Text = "Detain Licenses";
            // 
            // tsmManageDetainedList
            // 
            this.tsmManageDetainedList.Image = ((System.Drawing.Image)(resources.GetObject("tsmManageDetainedList.Image")));
            this.tsmManageDetainedList.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsmManageDetainedList.Name = "tsmManageDetainedList";
            this.tsmManageDetainedList.Size = new System.Drawing.Size(289, 38);
            this.tsmManageDetainedList.Text = "Manage Detained List";
            this.tsmManageDetainedList.Click += new System.EventHandler(this.tsmManageDetainedList_Click);
            // 
            // tsmDetainLicense
            // 
            this.tsmDetainLicense.Image = ((System.Drawing.Image)(resources.GetObject("tsmDetainLicense.Image")));
            this.tsmDetainLicense.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsmDetainLicense.Name = "tsmDetainLicense";
            this.tsmDetainLicense.Size = new System.Drawing.Size(289, 38);
            this.tsmDetainLicense.Text = "Detain License";
            this.tsmDetainLicense.Click += new System.EventHandler(this.detainLicenseToolStripMenuItem_Click);
            // 
            // tsmReleaseDetainedLicense
            // 
            this.tsmReleaseDetainedLicense.Image = ((System.Drawing.Image)(resources.GetObject("tsmReleaseDetainedLicense.Image")));
            this.tsmReleaseDetainedLicense.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsmReleaseDetainedLicense.Name = "tsmReleaseDetainedLicense";
            this.tsmReleaseDetainedLicense.Size = new System.Drawing.Size(289, 38);
            this.tsmReleaseDetainedLicense.Text = "Release Detained License";
            this.tsmReleaseDetainedLicense.Click += new System.EventHandler(this.releaseLicenseToolStripMenuItem_Click);
            // 
            // mangeApplicationsToolStripMenuItem
            // 
            this.mangeApplicationsToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("mangeApplicationsToolStripMenuItem.Image")));
            this.mangeApplicationsToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.mangeApplicationsToolStripMenuItem.Name = "mangeApplicationsToolStripMenuItem";
            this.mangeApplicationsToolStripMenuItem.Size = new System.Drawing.Size(324, 70);
            this.mangeApplicationsToolStripMenuItem.Text = "Mange Application Types";
            this.mangeApplicationsToolStripMenuItem.Click += new System.EventHandler(this.mangeApplicationsToolStripMenuItem_Click);
            // 
            // manageTestTypesToolStripMenuItem
            // 
            this.manageTestTypesToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("manageTestTypesToolStripMenuItem.Image")));
            this.manageTestTypesToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.manageTestTypesToolStripMenuItem.Name = "manageTestTypesToolStripMenuItem";
            this.manageTestTypesToolStripMenuItem.Size = new System.Drawing.Size(324, 70);
            this.manageTestTypesToolStripMenuItem.Text = "Manage Test Types";
            this.manageTestTypesToolStripMenuItem.Click += new System.EventHandler(this.manageTestTypesToolStripMenuItem_Click);
            // 
            // peopleToolStripMenuItem
            // 
            this.peopleToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.peopleToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("peopleToolStripMenuItem.Image")));
            this.peopleToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.peopleToolStripMenuItem.Name = "peopleToolStripMenuItem";
            this.peopleToolStripMenuItem.Size = new System.Drawing.Size(139, 68);
            this.peopleToolStripMenuItem.Text = "People";
            this.peopleToolStripMenuItem.Click += new System.EventHandler(this.peopleToolStripMenuItem_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.toolStripMenuItem1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem1.Image")));
            this.toolStripMenuItem1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(133, 68);
            this.toolStripMenuItem1.Text = "Driver";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.toolStripMenuItem2.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem2.Image")));
            this.toolStripMenuItem2.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(120, 68);
            this.toolStripMenuItem2.Text = "User";
            this.toolStripMenuItem2.Click += new System.EventHandler(this.toolStripMenuItem2_Click);
            // 
            // lgoutToolStripMenuItem
            // 
            this.lgoutToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.curentUserInfoToolStripMenuItem,
            this.changePasswordToolStripMenuItem,
            this.signOutToolStripMenuItem});
            this.lgoutToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lgoutToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("lgoutToolStripMenuItem.Image")));
            this.lgoutToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.lgoutToolStripMenuItem.Name = "lgoutToolStripMenuItem";
            this.lgoutToolStripMenuItem.Size = new System.Drawing.Size(215, 68);
            this.lgoutToolStripMenuItem.Text = "Account Settings";
            this.lgoutToolStripMenuItem.Click += new System.EventHandler(this.lgoutToolStripMenuItem_Click);
            // 
            // curentUserInfoToolStripMenuItem
            // 
            this.curentUserInfoToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("curentUserInfoToolStripMenuItem.Image")));
            this.curentUserInfoToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.curentUserInfoToolStripMenuItem.Name = "curentUserInfoToolStripMenuItem";
            this.curentUserInfoToolStripMenuItem.Size = new System.Drawing.Size(230, 38);
            this.curentUserInfoToolStripMenuItem.Text = "Current User Info";
            this.curentUserInfoToolStripMenuItem.Click += new System.EventHandler(this.curentUserInfoToolStripMenuItem_Click);
            // 
            // changePasswordToolStripMenuItem
            // 
            this.changePasswordToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("changePasswordToolStripMenuItem.Image")));
            this.changePasswordToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.changePasswordToolStripMenuItem.Name = "changePasswordToolStripMenuItem";
            this.changePasswordToolStripMenuItem.Size = new System.Drawing.Size(230, 38);
            this.changePasswordToolStripMenuItem.Text = "Change Password";
            this.changePasswordToolStripMenuItem.Click += new System.EventHandler(this.changePasswordToolStripMenuItem_Click);
            // 
            // signOutToolStripMenuItem
            // 
            this.signOutToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("signOutToolStripMenuItem.Image")));
            this.signOutToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.signOutToolStripMenuItem.Name = "signOutToolStripMenuItem";
            this.signOutToolStripMenuItem.Size = new System.Drawing.Size(230, 38);
            this.signOutToolStripMenuItem.Text = "Sign Out";
            this.signOutToolStripMenuItem.Click += new System.EventHandler(this.signOutToolStripMenuItem_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Black;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Location = new System.Drawing.Point(0, 72);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1346, 585);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(1346, 657);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.menuStrip1);
            this.ImeMode = System.Windows.Forms.ImeMode.Alpha;
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Main";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem applicationsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem peopleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem lgoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem curentUserInfoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem changePasswordToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem signOutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem drivingLicenToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manageApplicationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem detainLicensesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mangeApplicationsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manageTestTypesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nawDrivingLicensesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem renweDrivingLicensesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem repleasmentForLostOrDamageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem releaseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem relatToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem localLicensesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem internationalLicensesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem localDrivingLicenseApplicationListToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem internationalDrivingLicenseApplicationListToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsmManageDetainedList;
        private System.Windows.Forms.ToolStripMenuItem tsmDetainLicense;
        private System.Windows.Forms.ToolStripMenuItem tsmReleaseDetainedLicense;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

