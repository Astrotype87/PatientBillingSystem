namespace PatientBillingSystem.Forms
{
    partial class HomeForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HomeForm));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.homeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.registrationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.registerPatientToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.registrationRecordsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.appointmentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newAppointmentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manageAppointmentsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.appointmentRecordsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.patientToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.yourMedicalRecordsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.vitalsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newVitalsReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.vitalRecordsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.diagnosisToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newDiagnosisReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.diagnosisRecordsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.patientMedicalRecordsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.billingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.managePaymentServicesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.paymentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.setPaymentsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.paymentRecordsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.accountToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.accountsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nursesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.doctorsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.doctorAccountsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.patientAccountsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panel_Header = new System.Windows.Forms.Panel();
            this.label_NotificationCount = new System.Windows.Forms.Label();
            this.button_Notifications = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.button_Back = new System.Windows.Forms.Button();
            this.label_Account = new System.Windows.Forms.Label();
            this.label_Header = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.panel_Header.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuToolStripMenuItem,
            this.registrationToolStripMenuItem,
            this.appointmentToolStripMenuItem,
            this.patientToolStripMenuItem,
            this.vitalsToolStripMenuItem,
            this.diagnosisToolStripMenuItem,
            this.billingToolStripMenuItem,
            this.paymentToolStripMenuItem,
            this.accountToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1262, 30);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuToolStripMenuItem
            // 
            this.menuToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.homeToolStripMenuItem,
            this.logoutToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            this.menuToolStripMenuItem.Size = new System.Drawing.Size(60, 26);
            this.menuToolStripMenuItem.Text = "Menu";
            this.menuToolStripMenuItem.Click += new System.EventHandler(this.menuToolStripMenuItem_Click);
            // 
            // homeToolStripMenuItem
            // 
            this.homeToolStripMenuItem.Name = "homeToolStripMenuItem";
            this.homeToolStripMenuItem.Size = new System.Drawing.Size(139, 26);
            this.homeToolStripMenuItem.Text = "Home";
            this.homeToolStripMenuItem.Click += new System.EventHandler(this.homeToolStripMenuItem_Click);
            // 
            // logoutToolStripMenuItem
            // 
            this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            this.logoutToolStripMenuItem.Size = new System.Drawing.Size(139, 26);
            this.logoutToolStripMenuItem.Text = "Logout";
            this.logoutToolStripMenuItem.Click += new System.EventHandler(this.logoutToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(139, 26);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // registrationToolStripMenuItem
            // 
            this.registrationToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.registerPatientToolStripMenuItem,
            this.toolStripSeparator1,
            this.registrationRecordsToolStripMenuItem});
            this.registrationToolStripMenuItem.Name = "registrationToolStripMenuItem";
            this.registrationToolStripMenuItem.Size = new System.Drawing.Size(103, 26);
            this.registrationToolStripMenuItem.Text = "Registration";
            // 
            // registerPatientToolStripMenuItem
            // 
            this.registerPatientToolStripMenuItem.Name = "registerPatientToolStripMenuItem";
            this.registerPatientToolStripMenuItem.Size = new System.Drawing.Size(229, 26);
            this.registerPatientToolStripMenuItem.Text = "Register Patient";
            this.registerPatientToolStripMenuItem.Click += new System.EventHandler(this.registerPatientToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(226, 6);
            // 
            // registrationRecordsToolStripMenuItem
            // 
            this.registrationRecordsToolStripMenuItem.Name = "registrationRecordsToolStripMenuItem";
            this.registrationRecordsToolStripMenuItem.Size = new System.Drawing.Size(229, 26);
            this.registrationRecordsToolStripMenuItem.Text = "Registration Records";
            this.registrationRecordsToolStripMenuItem.Click += new System.EventHandler(this.registrationRecordsToolStripMenuItem_Click);
            // 
            // appointmentToolStripMenuItem
            // 
            this.appointmentToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newAppointmentToolStripMenuItem,
            this.manageAppointmentsToolStripMenuItem,
            this.toolStripSeparator3,
            this.appointmentRecordsToolStripMenuItem});
            this.appointmentToolStripMenuItem.Name = "appointmentToolStripMenuItem";
            this.appointmentToolStripMenuItem.Size = new System.Drawing.Size(111, 26);
            this.appointmentToolStripMenuItem.Text = "Appointment";
            // 
            // newAppointmentToolStripMenuItem
            // 
            this.newAppointmentToolStripMenuItem.Name = "newAppointmentToolStripMenuItem";
            this.newAppointmentToolStripMenuItem.Size = new System.Drawing.Size(244, 26);
            this.newAppointmentToolStripMenuItem.Text = "New Appointment";
            this.newAppointmentToolStripMenuItem.Click += new System.EventHandler(this.newAppointmentToolStripMenuItem_Click);
            // 
            // manageAppointmentsToolStripMenuItem
            // 
            this.manageAppointmentsToolStripMenuItem.Name = "manageAppointmentsToolStripMenuItem";
            this.manageAppointmentsToolStripMenuItem.Size = new System.Drawing.Size(244, 26);
            this.manageAppointmentsToolStripMenuItem.Text = "Manage Appointments";
            this.manageAppointmentsToolStripMenuItem.Click += new System.EventHandler(this.manageAppointmentsToolStripMenuItem_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(241, 6);
            // 
            // appointmentRecordsToolStripMenuItem
            // 
            this.appointmentRecordsToolStripMenuItem.Name = "appointmentRecordsToolStripMenuItem";
            this.appointmentRecordsToolStripMenuItem.Size = new System.Drawing.Size(244, 26);
            this.appointmentRecordsToolStripMenuItem.Text = "Appointment Records";
            this.appointmentRecordsToolStripMenuItem.Click += new System.EventHandler(this.appointmentRecordsToolStripMenuItem_Click);
            // 
            // patientToolStripMenuItem
            // 
            this.patientToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.yourMedicalRecordsToolStripMenuItem});
            this.patientToolStripMenuItem.Name = "patientToolStripMenuItem";
            this.patientToolStripMenuItem.Size = new System.Drawing.Size(68, 26);
            this.patientToolStripMenuItem.Text = "Patient";
            // 
            // yourMedicalRecordsToolStripMenuItem
            // 
            this.yourMedicalRecordsToolStripMenuItem.Name = "yourMedicalRecordsToolStripMenuItem";
            this.yourMedicalRecordsToolStripMenuItem.Size = new System.Drawing.Size(235, 26);
            this.yourMedicalRecordsToolStripMenuItem.Text = "Your Medical Records";
            this.yourMedicalRecordsToolStripMenuItem.Click += new System.EventHandler(this.yourMedicalRecordsToolStripMenuItem_Click);
            // 
            // vitalsToolStripMenuItem
            // 
            this.vitalsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newVitalsReportToolStripMenuItem,
            this.toolStripSeparator2,
            this.vitalRecordsToolStripMenuItem});
            this.vitalsToolStripMenuItem.Name = "vitalsToolStripMenuItem";
            this.vitalsToolStripMenuItem.Size = new System.Drawing.Size(59, 26);
            this.vitalsToolStripMenuItem.Text = "Vitals";
            // 
            // newVitalsReportToolStripMenuItem
            // 
            this.newVitalsReportToolStripMenuItem.Name = "newVitalsReportToolStripMenuItem";
            this.newVitalsReportToolStripMenuItem.Size = new System.Drawing.Size(211, 26);
            this.newVitalsReportToolStripMenuItem.Text = "New Vitals Report";
            this.newVitalsReportToolStripMenuItem.Click += new System.EventHandler(this.newVitalsReportToolStripMenuItem_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(208, 6);
            // 
            // vitalRecordsToolStripMenuItem
            // 
            this.vitalRecordsToolStripMenuItem.Name = "vitalRecordsToolStripMenuItem";
            this.vitalRecordsToolStripMenuItem.Size = new System.Drawing.Size(211, 26);
            this.vitalRecordsToolStripMenuItem.Text = "Vital Records";
            this.vitalRecordsToolStripMenuItem.Click += new System.EventHandler(this.vitalRecordsToolStripMenuItem_Click);
            // 
            // diagnosisToolStripMenuItem
            // 
            this.diagnosisToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newDiagnosisReportToolStripMenuItem,
            this.toolStripSeparator5,
            this.diagnosisRecordsToolStripMenuItem,
            this.patientMedicalRecordsToolStripMenuItem});
            this.diagnosisToolStripMenuItem.Name = "diagnosisToolStripMenuItem";
            this.diagnosisToolStripMenuItem.Size = new System.Drawing.Size(88, 26);
            this.diagnosisToolStripMenuItem.Text = "Diagnosis";
            // 
            // newDiagnosisReportToolStripMenuItem
            // 
            this.newDiagnosisReportToolStripMenuItem.Name = "newDiagnosisReportToolStripMenuItem";
            this.newDiagnosisReportToolStripMenuItem.Size = new System.Drawing.Size(251, 26);
            this.newDiagnosisReportToolStripMenuItem.Text = "New Diagnosis Report";
            this.newDiagnosisReportToolStripMenuItem.Click += new System.EventHandler(this.newDiagnosisReportToolStripMenuItem_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(248, 6);
            // 
            // diagnosisRecordsToolStripMenuItem
            // 
            this.diagnosisRecordsToolStripMenuItem.Name = "diagnosisRecordsToolStripMenuItem";
            this.diagnosisRecordsToolStripMenuItem.Size = new System.Drawing.Size(251, 26);
            this.diagnosisRecordsToolStripMenuItem.Text = "Diagnosis Records";
            this.diagnosisRecordsToolStripMenuItem.Click += new System.EventHandler(this.diagnosisRecordsToolStripMenuItem_Click);
            // 
            // patientMedicalRecordsToolStripMenuItem
            // 
            this.patientMedicalRecordsToolStripMenuItem.Name = "patientMedicalRecordsToolStripMenuItem";
            this.patientMedicalRecordsToolStripMenuItem.Size = new System.Drawing.Size(251, 26);
            this.patientMedicalRecordsToolStripMenuItem.Text = "Patient Medical Records";
            this.patientMedicalRecordsToolStripMenuItem.Click += new System.EventHandler(this.patientMedicalRecordsToolStripMenuItem_Click);
            // 
            // billingToolStripMenuItem
            // 
            this.billingToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.managePaymentServicesToolStripMenuItem});
            this.billingToolStripMenuItem.Name = "billingToolStripMenuItem";
            this.billingToolStripMenuItem.Size = new System.Drawing.Size(70, 26);
            this.billingToolStripMenuItem.Text = "Service";
            // 
            // managePaymentServicesToolStripMenuItem
            // 
            this.managePaymentServicesToolStripMenuItem.Name = "managePaymentServicesToolStripMenuItem";
            this.managePaymentServicesToolStripMenuItem.Size = new System.Drawing.Size(263, 26);
            this.managePaymentServicesToolStripMenuItem.Text = "Manage Payment Services";
            this.managePaymentServicesToolStripMenuItem.Click += new System.EventHandler(this.managePaymentServicesToolStripMenuItem_Click);
            // 
            // paymentToolStripMenuItem
            // 
            this.paymentToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.setPaymentsToolStripMenuItem,
            this.toolStripSeparator4,
            this.paymentRecordsToolStripMenuItem});
            this.paymentToolStripMenuItem.Name = "paymentToolStripMenuItem";
            this.paymentToolStripMenuItem.Size = new System.Drawing.Size(79, 26);
            this.paymentToolStripMenuItem.Text = "Payment";
            // 
            // setPaymentsToolStripMenuItem
            // 
            this.setPaymentsToolStripMenuItem.Name = "setPaymentsToolStripMenuItem";
            this.setPaymentsToolStripMenuItem.Size = new System.Drawing.Size(205, 26);
            this.setPaymentsToolStripMenuItem.Text = "Set Payments";
            this.setPaymentsToolStripMenuItem.Click += new System.EventHandler(this.setPaymentsToolStripMenuItem_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(202, 6);
            // 
            // paymentRecordsToolStripMenuItem
            // 
            this.paymentRecordsToolStripMenuItem.Name = "paymentRecordsToolStripMenuItem";
            this.paymentRecordsToolStripMenuItem.Size = new System.Drawing.Size(205, 26);
            this.paymentRecordsToolStripMenuItem.Text = "Payment Records";
            this.paymentRecordsToolStripMenuItem.Click += new System.EventHandler(this.paymentRecordsToolStripMenuItem_Click);
            // 
            // accountToolStripMenuItem
            // 
            this.accountToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.accountsToolStripMenuItem,
            this.nursesToolStripMenuItem,
            this.doctorsToolStripMenuItem,
            this.toolStripSeparator6,
            this.doctorAccountsToolStripMenuItem,
            this.patientAccountsToolStripMenuItem});
            this.accountToolStripMenuItem.Name = "accountToolStripMenuItem";
            this.accountToolStripMenuItem.Size = new System.Drawing.Size(77, 26);
            this.accountToolStripMenuItem.Text = "Account";
            // 
            // accountsToolStripMenuItem
            // 
            this.accountsToolStripMenuItem.Name = "accountsToolStripMenuItem";
            this.accountsToolStripMenuItem.Size = new System.Drawing.Size(202, 26);
            this.accountsToolStripMenuItem.Text = "Accounts";
            this.accountsToolStripMenuItem.Click += new System.EventHandler(this.accountsToolStripMenuItem_Click);
            // 
            // nursesToolStripMenuItem
            // 
            this.nursesToolStripMenuItem.Name = "nursesToolStripMenuItem";
            this.nursesToolStripMenuItem.Size = new System.Drawing.Size(202, 26);
            this.nursesToolStripMenuItem.Text = "Nurses";
            this.nursesToolStripMenuItem.Click += new System.EventHandler(this.nursesToolStripMenuItem_Click);
            // 
            // doctorsToolStripMenuItem
            // 
            this.doctorsToolStripMenuItem.Name = "doctorsToolStripMenuItem";
            this.doctorsToolStripMenuItem.Size = new System.Drawing.Size(202, 26);
            this.doctorsToolStripMenuItem.Text = "Doctors";
            this.doctorsToolStripMenuItem.Click += new System.EventHandler(this.doctorsToolStripMenuItem_Click);
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(199, 6);
            // 
            // doctorAccountsToolStripMenuItem
            // 
            this.doctorAccountsToolStripMenuItem.Name = "doctorAccountsToolStripMenuItem";
            this.doctorAccountsToolStripMenuItem.Size = new System.Drawing.Size(202, 26);
            this.doctorAccountsToolStripMenuItem.Text = "Doctor Accounts";
            this.doctorAccountsToolStripMenuItem.Click += new System.EventHandler(this.doctorAccountsToolStripMenuItem_Click);
            // 
            // patientAccountsToolStripMenuItem
            // 
            this.patientAccountsToolStripMenuItem.Name = "patientAccountsToolStripMenuItem";
            this.patientAccountsToolStripMenuItem.Size = new System.Drawing.Size(202, 26);
            this.patientAccountsToolStripMenuItem.Text = "Patient Accounts";
            this.patientAccountsToolStripMenuItem.Click += new System.EventHandler(this.patientAccountsToolStripMenuItem_Click);
            // 
            // panel_Header
            // 
            this.panel_Header.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel_Header.Controls.Add(this.label_NotificationCount);
            this.panel_Header.Controls.Add(this.button_Notifications);
            this.panel_Header.Controls.Add(this.button_Back);
            this.panel_Header.Controls.Add(this.label_Account);
            this.panel_Header.Controls.Add(this.label_Header);
            this.panel_Header.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_Header.Location = new System.Drawing.Point(0, 30);
            this.panel_Header.Name = "panel_Header";
            this.panel_Header.Size = new System.Drawing.Size(1262, 64);
            this.panel_Header.TabIndex = 1;
            // 
            // label_NotificationCount
            // 
            this.label_NotificationCount.AutoSize = true;
            this.label_NotificationCount.Location = new System.Drawing.Point(1233, 32);
            this.label_NotificationCount.Name = "label_NotificationCount";
            this.label_NotificationCount.Size = new System.Drawing.Size(17, 20);
            this.label_NotificationCount.TabIndex = 2;
            this.label_NotificationCount.Text = "0";
            // 
            // button_Notifications
            // 
            this.button_Notifications.FlatAppearance.BorderSize = 0;
            this.button_Notifications.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_Notifications.ImageIndex = 1;
            this.button_Notifications.ImageList = this.imageList1;
            this.button_Notifications.Location = new System.Drawing.Point(1198, 10);
            this.button_Notifications.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.button_Notifications.Name = "button_Notifications";
            this.button_Notifications.Size = new System.Drawing.Size(42, 42);
            this.button_Notifications.TabIndex = 4;
            this.button_Notifications.UseVisualStyleBackColor = false;
            this.button_Notifications.Click += new System.EventHandler(this.button_Notifications_Click);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "icons8-back-52.png");
            this.imageList1.Images.SetKeyName(1, "bell.png");
            // 
            // button_Back
            // 
            this.button_Back.FlatAppearance.BorderSize = 0;
            this.button_Back.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_Back.ImageIndex = 0;
            this.button_Back.ImageList = this.imageList1;
            this.button_Back.Location = new System.Drawing.Point(12, 11);
            this.button_Back.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.button_Back.Name = "button_Back";
            this.button_Back.Size = new System.Drawing.Size(42, 42);
            this.button_Back.TabIndex = 3;
            this.button_Back.UseVisualStyleBackColor = false;
            this.button_Back.Click += new System.EventHandler(this.button_Back_Click);
            // 
            // label_Account
            // 
            this.label_Account.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label_Account.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Account.Location = new System.Drawing.Point(498, 10);
            this.label_Account.Name = "label_Account";
            this.label_Account.Size = new System.Drawing.Size(694, 42);
            this.label_Account.TabIndex = 2;
            this.label_Account.Text = "Dr. Tolentino, Dave (DOC / docdave)";
            this.label_Account.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label_Header
            // 
            this.label_Header.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Header.Location = new System.Drawing.Point(56, 10);
            this.label_Header.Margin = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.label_Header.Name = "label_Header";
            this.label_Header.Size = new System.Drawing.Size(400, 42);
            this.label_Header.TabIndex = 2;
            this.label_Header.Text = "PAGE";
            this.label_Header.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // HomeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1262, 833);
            this.Controls.Add(this.panel_Header);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "HomeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Patient & Billing System";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panel_Header.ResumeLayout(false);
            this.panel_Header.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem homeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem registrationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem billingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem paymentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem paymentRecordsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem accountToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem accountsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.Panel panel_Header;
        private System.Windows.Forms.Label label_Header;
        private System.Windows.Forms.Label label_Account;
        private System.Windows.Forms.ToolStripMenuItem registrationRecordsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem registerPatientToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.Button button_Back;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.ToolStripMenuItem setPaymentsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem nursesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem doctorsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem vitalsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newVitalsReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem vitalRecordsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem diagnosisToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newDiagnosisReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem diagnosisRecordsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripMenuItem patientMedicalRecordsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem managePaymentServicesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem appointmentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newAppointmentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem appointmentRecordsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem manageAppointmentsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripMenuItem doctorAccountsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem patientAccountsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem patientToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem yourMedicalRecordsToolStripMenuItem;
        private System.Windows.Forms.Button button_Notifications;
        private System.Windows.Forms.Label label_NotificationCount;
    }
}