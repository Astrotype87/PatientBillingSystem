using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientBillingSystem.Forms
{
    public enum InputDetailsState
    {
        Idle, Add, Edit
    }

    public enum PageState
    {
        New, Info, Edit
    }

    public enum Page
    {
        HomePage,
        NotificationsPage,

        ViewAccountsPage, ViewNursesPage, ViewDoctorsPage,
        ViewDoctorAccountsPage, ViewPatientAccountsPage,

        ViewRegistrationsPage, InfoRegistrationPage,
        ViewAppointmentsPage, InfoAppointmentPage, ManageAppointmentsPage,
        ManageDoctorSchedulePage,

        ViewVitalsPage, InfoVitalsPage,
        ViewDiagnosesPage, InfoDiagnosisPage,

        ViewPatientsPage, InfoPatientPage,

        SetServicesPage, InfoServicePage,
        ViewBillingsPage, SetBillingPage, InfoBillingPage,
        ViewPaymentsPage, SetPaymentPage, ProcessPaymentPage, InfoPaymentPage,
        ViewPaylogsPage, InfoPaylogPage
    }

}
