using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PatientBillingSystem.Forms;

namespace PatientBillingSystem.Pages
{
    public partial class HomePage : UserControl
    {
        public HomePage()
        {
            InitializeComponent();

            LoadAccountInfo();
            switch (Program.AccountMode)
            {
                case AccountMode.Administrator:
                    //panel_Acc.Hide();
                    //panel_Reg.Hide();
                        button_RegPatient.Hide();
                    //panel_Apt.Hide();
                        button_NewAppointment.Hide();
                        button_ManAppointment.Hide();
                    panel_Doc.Hide();
                    panel_Pat.Hide();
                    //panel_Vit.Hide();
                        button_NewVitReport.Hide();
                    //panel_Dia.Hide();
                        button_NewDiaReport.Hide();
                    panel_Bil.Hide();
                    //panel_Pay.Hide();
                        button_SetPayments.Hide();
                    break;
                case AccountMode.Registrar:
                    panel_Acc.Hide();
                    //panel_Reg.Hide();
                    panel_Apt.Hide();
                    panel_Doc.Hide();
                    panel_Pat.Hide();
                    panel_Vit.Hide();
                    panel_Dia.Hide();
                    panel_Bil.Hide();
                    panel_Pay.Hide();
                    break;
                case AccountMode.Nurse:
                    panel_Acc.Hide();
                    panel_Reg.Hide();
                    //panel_Apt.Hide();
                        //button_NewAppointment.Hide();
                        button_ManAppointment.Hide();
                        //button_AptRecords.Hide();
                    panel_Doc.Hide();
                    panel_Pat.Hide();
                    //panel_Vit.Hide();
                    panel_Dia.Hide();
                    panel_Bil.Hide();
                    panel_Pay.Hide();
                    break;
                case AccountMode.Doctor:
                    panel_Acc.Hide();
                    panel_Reg.Hide();
                    //panel_Doc.Hide();
                    panel_Pat.Hide();
                    //panel_Apt.Hide();
                        button_NewAppointment.Hide();
                        //button_ManAppointment.Hide();
                        //button_AptRecords.Hide();
                    panel_Vit.Hide();
                    //panel_Dia.Hide();
                    //panel_Bil.Hide();
                    panel_Pay.Hide();
                    break;
                case AccountMode.Cashier:
                    panel_Acc.Hide();
                    panel_Reg.Hide();
                    panel_Doc.Hide();
                    panel_Pat.Hide();
                    panel_Apt.Hide();
                    panel_Vit.Hide();
                    panel_Dia.Hide();
                    panel_Bil.Hide();
                    //panel_Pay.Hide();
                    break;
                case AccountMode.Patient:
                    panel_Acc.Hide();
                    panel_Reg.Hide();
                    panel_Doc.Hide();
                    //panel_Pat.Hide();
                    panel_Apt.Hide();
                    panel_Vit.Hide();
                    panel_Dia.Hide();
                    panel_Bil.Hide();
                    panel_Pay.Hide();
                    break;
            }
        }

        private void LoadAccountInfo()
        {
            string query = $"""
                SELECT
                    Username, AccountMode,
                    LastName, FirstName, MiddleName
                FROM Accounts
                WHERE Username = '{Program.LoggedUsername}'
                """;
            string[] accountRow = Database.Query(query)[0];

            string username = accountRow[0];
            string accountMode = Program.AccountMode.ToString();
            string firstName = accountRow[3];

            string welcome = Program.AccountMode == AccountMode.Doctor ?
                $"Welcome Dr. {firstName}!" : $"Welcome {firstName}!";

            label_Welcome.Text = welcome;
            label_AccountMode.Text = $"{accountMode.ToString().ToUpper()} / {username}";
        }


        // EVENTS
        private void button_ViewAccounts_Click(object sender, EventArgs e) => HomeForm.Instance.ViewPage(Page.ViewAccountsPage);
        private void button_Nurses_Click(object sender, EventArgs e) => HomeForm.Instance.ViewPage(Page.ViewNursesPage);
        private void button_Doctors_Click(object sender, EventArgs e) => HomeForm.Instance.ViewPage(Page.ViewDoctorsPage);

        private void button_RegPatient_Click(object sender, EventArgs e) => HomeForm.Instance.ViewPage(Page.InfoRegistrationPage);
        private void button_RegRecords_Click(object sender, EventArgs e) => HomeForm.Instance.ViewPage(Page.ViewRegistrationsPage);

        private void button_NewVitReport_Click(object sender, EventArgs e) => HomeForm.Instance.ViewPage(Page.InfoVitalsPage);
        private void button_VitRecords_Click(object sender, EventArgs e) => HomeForm.Instance.ViewPage(Page.ViewVitalsPage);

        private void button_NewDiaReport_Click(object sender, EventArgs e) => HomeForm.Instance.ViewPage(Page.InfoDiagnosisPage);
        private void button_DiaRecords_Click(object sender, EventArgs e) => HomeForm.Instance.ViewPage(Page.ViewDiagnosesPage);
        private void button_PatMedRecords_Click(object sender, EventArgs e) => HomeForm.Instance.ViewPage(Page.ViewPatientsPage);

        private void button_ManPatServices_Click(object sender, EventArgs e) => HomeForm.Instance.ViewPage(Page.SetServicesPage);

        private void button_SetBillings_Click(object sender, EventArgs e) => HomeForm.Instance.ViewPage(Page.SetBillingPage);
        private void button_BilRecords_Click(object sender, EventArgs e) => HomeForm.Instance.ViewPage(Page.ViewBillingsPage);
        private void button_SetPayments_Click(object sender, EventArgs e) => HomeForm.Instance.ViewPage(Page.SetPaymentPage);
        
        private void button_PayRecords_Click(object sender, EventArgs e) => HomeForm.Instance.ViewPage(Page.ViewPaymentsPage);
        private void button_PayLogs_Click(object sender, EventArgs e) => HomeForm.Instance.ViewPage(Page.ViewPaylogsPage);

        // NEW PAGES
        private void button_NewAppointment_Click(object sender, EventArgs e) => HomeForm.Instance.ViewPage(Page.InfoAppointmentPage);
        private void button_AppRecords_Click(object sender, EventArgs e) => HomeForm.Instance.ViewPage(Page.ViewAppointmentsPage);
        private void button_ManAppointment_Click(object sender, EventArgs e) => HomeForm.Instance.ViewPage(Page.ManageAppointmentsPage);

        private void button_DoctorAccounts_Click(object sender, EventArgs e) => HomeForm.Instance.ViewPage(Page.ViewDoctorAccountsPage);

        private void button_ManDocSched_Click(object sender, EventArgs e) => HomeForm.Instance.ViewPage(Page.ManageDoctorSchedulePage);

        private void button_PatientAccounts_Click(object sender, EventArgs e) => HomeForm.Instance.ViewPage(Page.ViewPatientAccountsPage);

        private void button_YourPatMedRecords_Click(object sender, EventArgs e)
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

                (HomeForm.Instance.Pages[Page.InfoPatientPage] as InfoPatientPage).PatientID = patientID;
                HomeForm.Instance.ViewPage(Page.InfoPatientPage);
            }
        }


    }
}
