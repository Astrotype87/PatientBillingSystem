using PatientBillingSystem.Forms;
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

namespace PatientBillingSystem.Pages
{
    public partial class InfoAppointmentPage : UserControl
    {
        private PageState pageState;
        private string editingAppointmentID;

        public InfoAppointmentPage()
        {
            InitializeComponent();
        }


        // STATES
        public void SetNewState()
        {
            pageState = PageState.New;
            label_Title.Text = "New Appointment";


            textBox_PatientID.Text = string.Empty;
            textBox_PatientName.Text = string.Empty;
            textBox_Gender.Text = string.Empty;
            textBox_Age.Text = string.Empty;
            textBox_SpecialtyCode.Text = string.Empty;
            textBox_SpecialtyName.Text = string.Empty;

            textBox_AppointmentID.Text = GetAvailableAppointmentID().ToString();
            textBox_Reason.Text = string.Empty;
            textBox_Status.Text = string.Empty;

            textBox_DoctorID.Text = string.Empty;
            textBox_DoctorName.Text = string.Empty;
            dateTimePicker_AppointmentDate.Value = DateTime.Now;
            dateTimePicker_AppointmentTime.Value = DateTime.Now;
            textBox_Queue.Text = string.Empty;


            button_SearchPatient.Enabled = true;
            button_SearchDoctor.Enabled = true;
            textBox_Reason.ReadOnly = false;

            button_Confirm.Text = "CREATE APPOINTMENT";
            button_Cancel.Text = "CANCEL";
        }

        public void SetInfoState(string appointmentID)
        {
            pageState = PageState.Info;
            label_Title.Text = "Appointment Info ";
            editingAppointmentID = appointmentID;

            string query = $"""
                SELECT *
                FROM Appointments
                WHERE AppointmentID = '{appointmentID}';
                """;
            string[] diagnosisRow = Database.Query(query)[0];


            textBox_AppointmentID.Text = diagnosisRow[0];
            LoadPatientInformation(diagnosisRow[1]);
            LoadSpecializationInformation(diagnosisRow[2]);

            textBox_Reason.Text = diagnosisRow[3];
            textBox_Status.Text = diagnosisRow[4];

            LoadDoctorInformation(diagnosisRow[5]);
            dateTimePicker_AppointmentDate.Value = DateTime.Parse(diagnosisRow[6]);
            dateTimePicker_AppointmentTime.Value = DateTime.Parse(diagnosisRow[7]);
            textBox_Queue.Text = diagnosisRow[8];

            button_SearchPatient.Enabled = false;
            button_SearchDoctor.Enabled = false;
            textBox_Reason.ReadOnly = true;


            button_Confirm.Text = "OK";
            button_Cancel.Text = "EDIT";
        }

        public void SetEditState(string appointmentID)
        {
            pageState = PageState.Edit;
            label_Title.Text = "Edit Appointment";
            editingAppointmentID = appointmentID;

            textBox_Reason.ReadOnly = false;

            button_Confirm.Text = "UPDATE";
            button_Cancel.Text = "DISCARD";
        }


        // INFORMATION
        private void LoadPatientInformation(string patientID)
        {
            string query = $"""
                SELECT PatientID,
                    LastName + ', ' + FirstName + ' ' + CASE WHEN MiddleName IN (NULL, '') THEN ''
                    ELSE UPPER(SUBSTRING(MiddleName, 1, 1)) + '.' END AS FullName,
                CASE
                    WHEN Gender = 'M' THEN 'Male'
                    WHEN Gender = 'F' THEN 'Female'
                    WHEN Gender = 'I' THEN 'Intersex'
                    WHEN Gender = 'O' THEN 'Other' END AS Gender,
                DATEDIFF(MONTH, DateOfBirth, GETDATE()) / 12 -
                    CASE WHEN MONTH(DateOfBirth) = MONTH(GETDATE()) AND DAY(DateOfBirth) > DAY(GETDATE())
                        THEN 1 ELSE 0 END AS Age
                FROM Patients WHERE PatientID = '{patientID}';
                """;
            string[] row = Database.Query(query)[0];

            if (string.IsNullOrEmpty(row[0])) return;
            textBox_PatientID.Text = row[0];
            textBox_PatientName.Text = row[1];
            textBox_Gender.Text = row[2];
            textBox_Age.Text = row[3];
        }

        private void LoadDoctorInformation(string doctorID)
        {
            string query = $"""
                SELECT DoctorID,
                    LastName + ', ' + FirstName + ' ' + CASE WHEN MiddleName IN (NULL, '') THEN ''
                    ELSE UPPER(SUBSTRING(MiddleName, 1, 1)) + '.' END AS FullName
                FROM Doctors WHERE DoctorID = '{doctorID}';
                """;
            string[] row = Database.Query(query)[0];

            if (string.IsNullOrEmpty(row[0])) return;
            textBox_DoctorID.Text = row[0];
            textBox_DoctorName.Text = row[1];
        }

        private void LoadSpecializationInformation(string specialtyCode)
        {
            string query = $"""
                SELECT SpecialtyCode, SpecialtyName
                FROM Specialties WHERE SpecialtyCode = '{specialtyCode}';
                """;
            string[] row = Database.Query(query)[0];

            if (string.IsNullOrEmpty(row[0])) return;
            textBox_SpecialtyCode.Text = row[0];
            textBox_SpecialtyName.Text = row[1];
        }

        private int GetAvailableAppointmentID()
        {
            int appointmentID = 1;
            while (Database.Query($"SELECT AppointmentID FROM Appointments WHERE AppointmentID = '{appointmentID}'")[0][0] != string.Empty)
                appointmentID++;
            return appointmentID;
        }
        
        private int GetAvailableNotificationID()
        {
            int notificationID = 1;
            while (Database.Query($"SELECT NotificationID FROM Notifications WHERE NotificationID = '{notificationID}'")[0][0] != string.Empty)
                notificationID++;
            return notificationID;
        }


        // DATABASE
        private void CreateNotificationToDoctors(string specialtyCode)
        {
            // get each doctor ID that belongs to a certain specialty code
            string doctorAccountsQuery = $"""
                SELECT da.Username,
                    (SELECT TOP 1 SpecialtyName FROM Specialties WHERE SpecialtyCode = d.SpecialtyCode)
                FROM DoctorAccounts da
                	INNER JOIN Doctors d ON da.DoctorID = d.DoctorID
                WHERE d.SpecialtyCode = '{specialtyCode}'
                """;
            List<string[]> doctorAccounts = Database.Query(doctorAccountsQuery);

            if (doctorAccounts.Count <= 0 || string.IsNullOrEmpty(doctorAccounts[0][0])) return;

            // notify each doctor ID based on this
            foreach (string[] account in doctorAccounts)
            {
                int notificationID = GetAvailableNotificationID();
                string username = account[0];
                string title = "New Pending Appointment";
                string description = $"""
                    A new patient requested an appointment for {account[1]}.
                    """;
                string dateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string action = "OPEN_PENDING_APPOINTMENTS";

                string query = $"""
                    INSERT INTO Notifications
                    VALUES ({notificationID}, '{username}', '{title}', '{description}',
                        '{dateTime}', 0, '{action}', 0)
                    """;
                Database.Query(query);
            }

        }


        // EVENTS
        private void InfoAppointmentPage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                SetNewState();
            }
        }

        private void button_SearchPatient_Click(object sender, EventArgs e)
        {
            SearchPatientForm searchPatientForm = new SearchPatientForm();
            searchPatientForm.ShowDialog();

            if (!string.IsNullOrEmpty(searchPatientForm.PatientID))
                LoadPatientInformation(searchPatientForm.PatientID);
        }

        private void button_SearchDoctor_Click(object sender, EventArgs e)
        {
            SearchSpecialtyForm searchSpecialtyForm = new SearchSpecialtyForm();
            searchSpecialtyForm.ShowDialog();

            if (!string.IsNullOrEmpty(searchSpecialtyForm.SpecialtyCode))
                LoadSpecializationInformation(searchSpecialtyForm.SpecialtyCode);
        }

        private void button_Confirm_Click(object sender, EventArgs e)
        {
            if (pageState == PageState.New)
            {
                if (string.IsNullOrEmpty(textBox_PatientID.Text)
                    || string.IsNullOrEmpty(textBox_SpecialtyCode.Text))
                {
                    MessageBox.Show("Make sure both patient and specialization are selected.", "New Appointment Failed");
                    return;
                }

                // CREATE NEW APPOINTMENT TO DATABASE
                string appointmentID = textBox_AppointmentID.Text;
                string patientID = textBox_PatientID.Text;
                string specialtyCode = textBox_SpecialtyCode.Text;
                string reason = textBox_Reason.Text;
                string status = "Pending";

                string query = $"""
                    INSERT INTO Appointments VALUES
                        ({appointmentID}, {patientID}, '{specialtyCode}', '{reason}', '{status}',
                        NULL, NULL, NULL, NULL)
                    """;
                Database.Query(query);

                // CREATE NEW NOTIFICATON
                CreateNotificationToDoctors(specialtyCode);

                MessageBox.Show("The new appointment has been successfully created!", "New Appointment Successful");
                HomeForm.Instance.BackPage();
            }
            else if (pageState == PageState.Info)
            {
                HomeForm.Instance.BackPage();
            }
            else if (pageState == PageState.Edit)
            {
                // APPLY EDITED CHANGES OF APPOINTMENT TO DATABASE
                string appointmentID = textBox_AppointmentID.Text;
                string reason = textBox_Reason.Text;

                string query = $"""
                    UPDATE Appointments
                    SET Reason = '{reason}'
                    WHERE AppointmentID = {appointmentID}
                    """;
                Database.Query(query);

                MessageBox.Show("The changes to appointment has been saved.", "Edit Appointment Successful");
                SetInfoState(editingAppointmentID);
            }
        }

        private void button_Cancel_Click(object sender, EventArgs e)
        {
            if (pageState == PageState.New)
            {
                HomeForm.Instance.BackPage();
            }
            else if (pageState == PageState.Info)
            {
                SetEditState(editingAppointmentID);
            }
            else if (pageState == PageState.Edit)
            {
                if (MessageBox.Show("Are you sure to discard changes?", "Discard Changes",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                    SetInfoState(editingAppointmentID);
            }
        }



    }
}
