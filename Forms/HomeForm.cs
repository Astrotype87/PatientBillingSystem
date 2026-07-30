using PatientBillingSystem.Pages;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PatientBillingSystem.Forms
{
    public partial class HomeForm : Form
    {
        public static HomeForm Instance {get; private set;}
        public Dictionary<Page, UserControl> Pages { get; private set; }
            = new Dictionary<Page, UserControl>();
        
        private Page openedPage;
        private Stack<Page> openedPagesStack = new Stack<Page>();

        public HomeForm()
        {
            InitializeComponent();

            InitializeMenuStrip();
            InitializePages();

            Instance = this;
            InitializeHeader();

            ViewPage(Page.HomePage);
        }

        // HOME FORM
        private void InitializeHeader()
        {
            string query = $"""
                SELECT
                    Username, AccountMode,
                    LastName, FirstName, SUBSTRING(MiddleName, 1, 1)
                FROM Accounts
                WHERE Username = '{Program.LoggedUsername}'
                """;
            string[] accountRow = Database.Query(query)[0];

            string username = accountRow[0];
            string accountMode = accountRow[1];
            string middleInitial = accountRow[4].Length > 0 ? $"{accountRow[4]}." : "";
            string fullName = $"{accountRow[2]}, {accountRow[3]} {middleInitial}";

            string displayName = Program.AccountMode == AccountMode.Doctor ?
                "Dr. " + fullName : fullName;

            label_Account.Text = $"{displayName} ({accountMode} / {username})";
        }

        private void LoadNotificationCount()
        {
            string query = $"""         
                SELECT COUNT(*)
                FROM Notifications
                WHERE Username = '{Program.LoggedUsername}' AND IsRead = 0 AND IsDeleted = 0
                """;
            int notificationCount = int.Parse(Database.Query(query)[0][0]);

            label_NotificationCount.Text = notificationCount <= 0 ? "" : notificationCount.ToString();
        }

        // PAGES
        private void InitializeMenuStrip()
        {
            switch (Program.AccountMode)
            {
                case AccountMode.Administrator:
                    //accountsToolStripMenuItem.Enabled = false;
                    //nursesToolStripMenuItem.Enabled = false;
                    //doctorsToolStripMenuItem.Enabled = false;
                    registerPatientToolStripMenuItem.Enabled = false;
                    //registrationRecordsToolStripMenuItem.Enabled = false;
                    newAppointmentToolStripMenuItem.Enabled = false;
                    manageAppointmentsToolStripMenuItem.Enabled = false;
                    newVitalsReportToolStripMenuItem.Enabled = false;
                    //vitalRecordsToolStripMenuItem.Enabled = false;
                    newDiagnosisReportToolStripMenuItem.Enabled = false;
                    //diagnosisRecordsToolStripMenuItem.Enabled = false;
                    //patientMedicalRecordsToolStripMenuItem.Enabled = false;
                    managePaymentServicesToolStripMenuItem.Enabled = false;
                    setPaymentsToolStripMenuItem.Enabled = false;
                    //paymentRecordsToolStripMenuItem.Enabled = false;

                    patientToolStripMenuItem.Visible = false;
                    break;
                case AccountMode.Registrar:
                    accountsToolStripMenuItem.Enabled = false;
                    nursesToolStripMenuItem.Enabled = false;
                    doctorsToolStripMenuItem.Enabled = false;
                    doctorAccountsToolStripMenuItem.Enabled = false;
                    //patientAccountsToolStripMenuItem.Enabled = false;
                    //registerPatientToolStripMenuItem.Enabled = false;
                    //registrationRecordsToolStripMenuItem.Enabled = false;
                    newVitalsReportToolStripMenuItem.Enabled = false;
                    vitalRecordsToolStripMenuItem.Enabled = false;
                    newDiagnosisReportToolStripMenuItem.Enabled = false;
                    diagnosisRecordsToolStripMenuItem.Enabled = false;
                    patientMedicalRecordsToolStripMenuItem.Enabled = false;
                    managePaymentServicesToolStripMenuItem.Enabled = false;
                    setPaymentsToolStripMenuItem.Enabled = false;
                    paymentRecordsToolStripMenuItem.Enabled = false;

                    //registrationToolStripMenuItem.Visible = false;
                    appointmentToolStripMenuItem.Visible = false;
                    vitalsToolStripMenuItem.Visible = false;
                    diagnosisToolStripMenuItem.Visible = false;
                    billingToolStripMenuItem.Visible = false;
                    paymentToolStripMenuItem.Visible = false;
                    accountToolStripMenuItem.Visible = false;
                    patientToolStripMenuItem.Visible = false;
                    break;
                case AccountMode.Nurse:
                    accountsToolStripMenuItem.Enabled = false;
                    nursesToolStripMenuItem.Enabled = false;
                    doctorsToolStripMenuItem.Enabled = false;
                    registerPatientToolStripMenuItem.Enabled = false;
                    registrationRecordsToolStripMenuItem.Enabled = false;
                    //newVitalsReportToolStripMenuItem.Enabled = false;
                    //vitalRecordsToolStripMenuItem.Enabled = false;
                    manageAppointmentsToolStripMenuItem.Enabled = false;

                    newDiagnosisReportToolStripMenuItem.Enabled = false;
                    diagnosisRecordsToolStripMenuItem.Enabled = false;
                    patientMedicalRecordsToolStripMenuItem.Enabled = false;
                    managePaymentServicesToolStripMenuItem.Enabled = false;
                    setPaymentsToolStripMenuItem.Enabled = false;
                    paymentRecordsToolStripMenuItem.Enabled = false;

                    registrationToolStripMenuItem.Visible = false;
                    //appointmentToolStripMenuItem.Visible = false;
                    //vitalsToolStripMenuItem.Visible = false;
                    diagnosisToolStripMenuItem.Visible = false;
                    billingToolStripMenuItem.Visible = false;
                    paymentToolStripMenuItem.Visible = false;
                    accountToolStripMenuItem.Visible = false;
                    patientToolStripMenuItem.Visible = false;
                    break;
                case AccountMode.Doctor:
                    accountsToolStripMenuItem.Enabled = false;
                    nursesToolStripMenuItem.Enabled = false;
                    doctorsToolStripMenuItem.Enabled = false;
                    registerPatientToolStripMenuItem.Enabled = false;
                    registrationRecordsToolStripMenuItem.Enabled = false;
                    newVitalsReportToolStripMenuItem.Enabled = false;
                    vitalRecordsToolStripMenuItem.Enabled = false;
                    //newDiagnosisReportToolStripMenuItem.Enabled = false;
                    //diagnosisRecordsToolStripMenuItem.Enabled = false;
                    //patientMedicalRecordsToolStripMenuItem.Enabled = false;
                    //managePaymentServicesToolStripMenuItem.Enabled = false;
                    setPaymentsToolStripMenuItem.Enabled = false;
                    paymentRecordsToolStripMenuItem.Enabled = false;

                    registrationToolStripMenuItem.Visible = false;
                    //appointmentToolStripMenuItem.Visible = false;
                    vitalsToolStripMenuItem.Visible = false;
                    //diagnosisToolStripMenuItem.Visible = false;
                    //billingToolStripMenuItem.Visible = false;
                    paymentToolStripMenuItem.Visible = false;
                    accountToolStripMenuItem.Visible = false;
                    patientToolStripMenuItem.Visible = false;
                    break;
                case AccountMode.Cashier:
                    accountsToolStripMenuItem.Enabled = false;
                    nursesToolStripMenuItem.Enabled = false;
                    doctorsToolStripMenuItem.Enabled = false;
                    registerPatientToolStripMenuItem.Enabled = false;
                    registrationRecordsToolStripMenuItem.Enabled = false;
                    newVitalsReportToolStripMenuItem.Enabled = false;
                    vitalRecordsToolStripMenuItem.Enabled = false;
                    newDiagnosisReportToolStripMenuItem.Enabled = false;
                    diagnosisRecordsToolStripMenuItem.Enabled = false;
                    patientMedicalRecordsToolStripMenuItem.Enabled = false;
                    managePaymentServicesToolStripMenuItem.Enabled = false;
                    //setPaymentsToolStripMenuItem.Enabled = false;
                    //paymentRecordsToolStripMenuItem.Enabled = false;

                    registrationToolStripMenuItem.Visible = false;
                    appointmentToolStripMenuItem.Visible = false;
                    vitalsToolStripMenuItem.Visible = false;
                    diagnosisToolStripMenuItem.Visible = false;
                    billingToolStripMenuItem.Visible = false;
                    //paymentToolStripMenuItem.Visible = false;
                    accountToolStripMenuItem.Visible = false;
                    patientToolStripMenuItem.Visible = false;
                    break;
                case AccountMode.Patient:
                    registrationToolStripMenuItem.Visible = false;
                    appointmentToolStripMenuItem.Visible = false;
                    vitalsToolStripMenuItem.Visible = false;
                    diagnosisToolStripMenuItem.Visible = false;
                    billingToolStripMenuItem.Visible = false;
                    paymentToolStripMenuItem.Visible = false;
                    accountToolStripMenuItem.Visible = false;
                    //patientToolStripMenuItem.Visible = false;
                    break;
            }
        }

        private void InitializePages()
        {
            Pages.Add(Page.HomePage, new HomePage());
            Pages.Add(Page.NotificationsPage, new NotificationsPage());

            Pages.Add(Page.ViewAccountsPage, new ViewAccountsPage());
            Pages.Add(Page.ViewNursesPage, new ViewNursesPage());
            Pages.Add(Page.ViewDoctorsPage, new ViewDoctorsPage());
            Pages.Add(Page.ViewDoctorAccountsPage, new ViewDoctorAccountsPage());
            Pages.Add(Page.ViewPatientAccountsPage, new ViewPatientAccountsPage());

            Pages.Add(Page.InfoVitalsPage, new InfoVitalsPage());
            Pages.Add(Page.ViewVitalsPage, new ViewVitalsPage());

            Pages.Add(Page.InfoDiagnosisPage, new InfoDiagnosisPage());
            Pages.Add(Page.ViewDiagnosesPage, new ViewDiagnosesPage());

            Pages.Add(Page.InfoRegistrationPage, new InfoRegistrationPage());
            Pages.Add(Page.ViewRegistrationsPage, new ViewRegistrationsPage());

            Pages.Add(Page.InfoAppointmentPage, new InfoAppointmentPage());
            Pages.Add(Page.ViewAppointmentsPage, new ViewAppointmentsPage());
            Pages.Add(Page.ManageAppointmentsPage, new ManageAppointmentsPage());

            Pages.Add(Page.ManageDoctorSchedulePage, new ManageDoctorSchedulePage());

            Pages.Add(Page.ViewPatientsPage, new ViewPatientsPage());
            Pages.Add(Page.InfoPatientPage, new InfoPatientPage());

            Pages.Add(Page.SetServicesPage, new SetServicePage());
            Pages.Add(Page.InfoServicePage, new InfoServicesPage());

            Pages.Add(Page.SetBillingPage, new SetBillingPage());
            Pages.Add(Page.ViewBillingsPage, new ViewBillingsPage());
            Pages.Add(Page.InfoBillingPage, new InfoBillingPage());

            Pages.Add(Page.SetPaymentPage, new SetPaymentPage());
            Pages.Add(Page.ProcessPaymentPage, new ProcessPaymentPage());
            Pages.Add(Page.ViewPaymentsPage, new ViewPaymentsPage());
            Pages.Add(Page.InfoPaymentPage, new InfoPaymentPage());

            Pages.Add(Page.ViewPaylogsPage, new ViewPaylogsPage());
            Pages.Add(Page.InfoPaylogPage, new InfoPaylogPage());


            foreach (UserControl page in Pages.Values)
            {
                page.AutoSize = true;
                page.Dock = DockStyle.Fill;
                page.Font = new Font("Segoe UI", 9F);
                page.Location = new Point(0, 92);
                page.Margin = new Padding(3, 4, 3, 4);
                page.Name = "homePage1";
                page.Size = new Size(1422, 821);
                page.TabIndex = 2;
                Controls.Add(page);
            }

            this.Controls.SetChildIndex(panel_Header, Controls.Count - 1);
            this.Controls.SetChildIndex(menuStrip1, Controls.Count - 1);
            HideAllPages();
        }

        private void OpenPage(Page page)
        {
            label_Header.Text = page switch
            {
                Page.HomePage => "PATIENT && BILLING SYSTEM",
                Page.NotificationsPage => "NOTIFICATIONS",

                Page.ViewAccountsPage => "ACCOUNTS",
                Page.ViewNursesPage => "NURSES",
                Page.ViewDoctorsPage => "DOCTORS",
                Page.ViewDoctorAccountsPage => "LINK DOCTOR ACCOUNTS",
                Page.ViewPatientAccountsPage => "LINK PATIENT ACCOUNTS",

                Page.InfoVitalsPage => "VITAL INFORMATION",
                Page.ViewVitalsPage => "VITAL RECORDS",

                Page.InfoRegistrationPage => "REGISTER PATIENT",
                Page.ViewRegistrationsPage => "REGISTRATION RECORDS",

                Page.InfoAppointmentPage => "APPOINTMENT",
                Page.ManageAppointmentsPage => "MANAGE APPOINTMENTS",
                Page.ViewAppointmentsPage => "APPOINTMENT RECORDS",

                Page.ManageDoctorSchedulePage => "DOCTOR SCHEDULE",

                Page.InfoDiagnosisPage => "DIAGNOSIS INFORMATION",
                Page.ViewDiagnosesPage => "DIAGNOSIS RECORDS",

                Page.InfoPatientPage => "PATIENT INFORMATION",
                Page.ViewPatientsPage => "PATIENT RECORDS",

                Page.InfoServicePage => "PATIENT SERVICES",
                Page.SetServicesPage => "SET PATIENT SERVICES",

                Page.SetBillingPage => "SET BILLING RECORDS",
                Page.ViewBillingsPage => "BILLING RECORDS",
                Page.InfoBillingPage => "BILLING INFORMATION",

                Page.SetPaymentPage => "SET BILLING PAYMENTS",
                Page.ProcessPaymentPage => "PROCCESS PAYMENT",
                Page.ViewPaymentsPage => "PAYMENT RECORDS",
                Page.InfoPaymentPage => "PAYMENT INFORMATION",

                _ => "PAGE UNNAMED"
            };

            if (page == Page.HomePage)
            {
                label_Header.Location = new Point(22, label_Header.Location.Y);
                button_Back.Hide();
                openedPagesStack.Clear();
            }
            else
            {
                label_Header.Location = new Point(56, label_Header.Location.Y);
                button_Back.Show();
            }

            HideAllPages();
            Pages[page].Show();
            openedPage = page;

            LoadNotificationCount();
        }
        
        private void HideAllPages()
        {
            foreach (UserControl page1 in Pages.Values) page1.Hide();
        }


        // PUBLIC METHODS
        public void ViewPage(Page nextPage)
        {
            // DON'T PUSH TO STACK IF SAME PAGE OR PROCCESS PAYMENT PAGE
            if (openedPage != nextPage && openedPage != Page.ProcessPaymentPage)
            {
                openedPagesStack.Push(openedPage);
            }

            // SET STATE FOR NEXT PAGES
            if (nextPage == Page.InfoVitalsPage)
            {
                (Pages[Page.InfoVitalsPage] as InfoVitalsPage).SetNewState();
            }
            else if (nextPage == Page.InfoDiagnosisPage)
            {
                (Pages[Page.InfoDiagnosisPage] as InfoDiagnosisPage).SetNewState();
            }

            // OPEN NEXT PAGE
            OpenPage(nextPage);
            return;

            try { OpenPage(nextPage); }
            catch {
                MessageBox.Show("This page has not been assigned yet.", "Page Unassigned");
                BackPage();
            }
        }

        public void BackPage()
        {
            if (openedPagesStack.Count != 0) OpenPage(openedPagesStack.Pop());
        }

        public void RefreshNotificationCount()
        {
            LoadNotificationCount();
        }


        // EVENTS
        private void button_Back_Click(object sender, EventArgs e)
        {
            BackPage();
        }

        private void menuToolStripMenuItem_Click(object sender, EventArgs e) => ViewPage(Page.HomePage);

        private void homeToolStripMenuItem_Click(object sender, EventArgs e) => ViewPage(Page.HomePage);

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Are you sure you want to logout?",
                "Logout", MessageBoxButtons.YesNo);

            if (dialogResult == DialogResult.Yes)
            {
                LoginForm loginForm = new LoginForm();
                this.Hide();
                this.Close();
                loginForm.ShowDialog();
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Are you sure you want to exit?",
                "Exit Patient & Billing System", MessageBoxButtons.YesNo);

            if (dialogResult == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void registerPatientToolStripMenuItem_Click(object sender, EventArgs e) => ViewPage(Page.InfoRegistrationPage);
        private void registrationRecordsToolStripMenuItem_Click(object sender, EventArgs e) => ViewPage(Page.ViewRegistrationsPage);

        private void newVitalsReportToolStripMenuItem_Click(object sender, EventArgs e) => ViewPage(Page.InfoVitalsPage);
        private void vitalRecordsToolStripMenuItem_Click(object sender, EventArgs e) => ViewPage(Page.ViewVitalsPage);

        private void newDiagnosisReportToolStripMenuItem_Click(object sender, EventArgs e) => ViewPage(Page.InfoDiagnosisPage);
        private void diagnosisRecordsToolStripMenuItem_Click(object sender, EventArgs e) => ViewPage(Page.ViewDiagnosesPage);
        private void patientMedicalRecordsToolStripMenuItem_Click(object sender, EventArgs e) => ViewPage(Page.ViewPatientsPage);
        private void managePaymentServicesToolStripMenuItem_Click(object sender, EventArgs e) => ViewPage(Page.SetServicesPage);

        private void setPaymentsToolStripMenuItem_Click(object sender, EventArgs e) => ViewPage(Page.SetPaymentPage);
        private void paymentRecordsToolStripMenuItem_Click(object sender, EventArgs e) => ViewPage(Page.ViewPaymentsPage);

        private void accountsToolStripMenuItem_Click(object sender, EventArgs e) => ViewPage(Page.ViewAccountsPage);
        private void nursesToolStripMenuItem_Click(object sender, EventArgs e) => ViewPage(Page.ViewNursesPage);
        private void doctorsToolStripMenuItem_Click(object sender, EventArgs e) => ViewPage(Page.ViewDoctorsPage);

        // NEW
        private void newAppointmentToolStripMenuItem_Click(object sender, EventArgs e) => ViewPage(Page.InfoAppointmentPage);
        private void manageAppointmentsToolStripMenuItem_Click(object sender, EventArgs e) => ViewPage(Page.ManageAppointmentsPage);
        private void appointmentRecordsToolStripMenuItem_Click(object sender, EventArgs e) => ViewPage(Page.ViewAppointmentsPage);

        private void doctorAccountsToolStripMenuItem_Click(object sender, EventArgs e) => ViewPage(Page.ViewDoctorAccountsPage);
        private void patientAccountsToolStripMenuItem_Click(object sender, EventArgs e) => ViewPage(Page.ViewPatientAccountsPage);

        private void yourMedicalRecordsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Program.AccountMode == AccountMode.Patient)
            {
                string query = $"""
                    SELECT PatientID FROM PatientAccounts
                    WHERE Username = '{Program.LoggedUsername}' 
                    """;
                string patientID = Database.Query(query)[0][0];

                if (string.IsNullOrEmpty(patientID))
                {
                    MessageBox.Show("This patient account doesn't have linked patient information.",
                        "Error", MessageBoxButtons.OK);
                    return;
                }

                (Pages[Page.InfoPatientPage] as InfoPatientPage).PatientID = patientID;
                ViewPage(Page.InfoPatientPage);
            }
        }

        private void button_Notifications_Click(object sender, EventArgs e) => ViewPage(Page.NotificationsPage);

    }
}
