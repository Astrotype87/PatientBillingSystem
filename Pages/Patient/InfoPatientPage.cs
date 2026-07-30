using PatientBillingSystem.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace PatientBillingSystem.Pages
{
    public partial class InfoPatientPage : UserControl
    {
        public string PatientID { get; set; }
        private List<string[]> appointmentsTable;
        private List<string[]> vitalsTable;
        private List<string[]> diagnosesTable;
        private List<string[]> servicesTable;

        public InfoPatientPage()
        {
            InitializeComponent();
        }


        // INFORMATION
        private void LoadPatientInfo()
        {
            string query = $"""
                SELECT PatientID, LastName, FirstName, MiddleName,
                    CASE
                        WHEN Gender = 'M' THEN 'Male'
                        WHEN Gender = 'F' THEN 'Female'
                        WHEN Gender = 'I' THEN 'Intersex'
                        WHEN Gender = 'O' THEN 'Other' END AS Gender,
                    DATEDIFF(MONTH, DateOfBirth, GETDATE()) / 12 -
                        CASE WHEN MONTH(DateOfBirth) = MONTH(GETDATE()) AND DAY(DateOfBirth) > DAY(GETDATE())
                            THEN 1 ELSE 0 END AS Age
                FROM Patients WHERE PatientID = '{PatientID}';
                """;
            string[] patientRow = Database.Query(query)[0];

            textBox_PatientID.Text = patientRow[0];
            textBox_LastName.Text = patientRow[1];
            textBox_FirstName.Text = patientRow[2];
            textBox_MiddleName.Text = patientRow[3];
            textBox_Gender.Text = patientRow[4];
            textBox_Age.Text = patientRow[5];
        }

        private void LoadAppointmentsList()
        {
            string query = $"""
                SELECT
                	AppointmentID,
                	'Dr. ' + d.LastName + ', ' + d.FirstName + ' ' + CASE WHEN d.MiddleName IN (NULL, '') THEN ''
                        ELSE UPPER(SUBSTRING(d.MiddleName, 1, 1)) + '.' END AS DoctorName,
                	FORMAT(CAST(Date AS DATETIME) + CAST(Time AS DATETIME), 'MM/dd/yyyy hh:mm tt') AS DateTime,
                	COALESCE(CAST(QueueNumber AS varchar(4)), 'None') AS QueueNumber,
                	Status
                FROM Appointments a
                	JOIN Doctors d ON a.DoctorID = d.DoctorID
                	JOIN Specialties s ON d.SpecialtyCode = s.SpecialtyCode
                WHERE
                    PatientID = {PatientID}
                ORDER BY DateTime DESC
                """;
            appointmentsTable = Database.Query(query);

            dataGridView_Appointments.Rows.Clear();
            if (string.IsNullOrEmpty(appointmentsTable[0][0])) return;
            for (int i = 0; i < appointmentsTable.Count; i++)
            {
                string[] row = {
                    appointmentsTable[i][1],
                    appointmentsTable[i][2],
                    appointmentsTable[i][3],
                    appointmentsTable[i][4]
                };
                dataGridView_Appointments.Rows.Add(row);
            }
        }

        private void LoadVitalsList()
        {
            string query = $"""
                SELECT VitalID, CheckDateTime,
                    Temperature, PulseRate, BreathingRate, BloodPressure
                FROM Vitals WHERE PatientID = '{PatientID}';
                """;
            vitalsTable = Database.Query(query);

            dataGridView_Vitals.Rows.Clear();
            if (string.IsNullOrEmpty(vitalsTable[0][0])) return;
            for (int i = 0; i < vitalsTable.Count; i++)
            {
                vitalsTable[i][1] = DateTime.Parse(vitalsTable[i][1]).ToString("MM/dd/yyyy hh:mm:ss tt");
                dataGridView_Vitals.Rows.Add(vitalsTable[i].Skip(1).ToArray());
            }
        }

        private void LoadDiagnosesList()
        {
            string query = $"""
                SELECT Diagnoses.DiagnosisID, Diagnoses.DiagnosisDateTime,
                    DiagnosisCategories.CategoryName, Diagnoses.Condition
                FROM Diagnoses JOIN DiagnosisCategories
                    ON Diagnoses.CategoryCode = DiagnosisCategories.CategoryCode
                WHERE PatientID = '{PatientID}';
                """;
            diagnosesTable = Database.Query(query);

            Debug.WriteLine(diagnosesTable.Count);

            dataGridView_Diagnoses.Rows.Clear();
            if (string.IsNullOrEmpty(diagnosesTable[0][0])) return;
            for (int i = 0; i < diagnosesTable.Count; i++)
            {
                diagnosesTable[i][1] = DateTime.Parse(diagnosesTable[i][1]).ToString("MM/dd/yyyy hh:mm:ss tt");
                dataGridView_Diagnoses.Rows.Add(diagnosesTable[i].Skip(1).ToArray());
            }
        }

        private void LoadServicesList()
        {
            string query = $"""
                SELECT Billings.BillingID, Services.ServiceName, Billings.Description, Billings.BillingDateTime
                FROM Billings JOIN Services ON Billings.ServiceCode = Services.ServiceCode
                WHERE PatientID = '{PatientID}';
                """;
            servicesTable = Database.Query(query);

            dataGridView_Services.Rows.Clear();
            if (string.IsNullOrEmpty(servicesTable[0][0])) return;
            for (int i = 0; i < servicesTable.Count; i++)
            {
                servicesTable[i][3] = DateTime.Parse(servicesTable[i][3]).ToString("MM/dd/yyyy hh:mm:ss tt");
                dataGridView_Services.Rows.Add(servicesTable[i].Skip(1).ToArray());
            }
        }

        private void LoadAppointmentInfo(string appointmentID)
        {
            string query = $"""
                SELECT
                	'Dr. ' + d.LastName + ', ' + d.FirstName + ' ' + CASE WHEN d.MiddleName IN (NULL, '') THEN ''
                        ELSE UPPER(SUBSTRING(d.MiddleName, 1, 1)) + '.' END AS DoctorName,
                	s.SpecialtyName,
                	FORMAT(CAST(Date AS DATETIME) + CAST(Time AS DATETIME), 'MM/dd/yyyy hh:mm tt') AS DateTime,
                	Reason,
                	COALESCE(CAST(QueueNumber AS varchar(4)), 'None') AS QueueNumber,
                	Status
                FROM Appointments a
                	JOIN Doctors d ON a.DoctorID = d.DoctorID
                	JOIN Specialties s ON d.SpecialtyCode = s.SpecialtyCode
                WHERE AppointmentID = {appointmentID}
                """;
            string[] table = Database.Query(query)[0];

            textBox_AppointmentDateTime.Text = table[2];
            textBox_AppointmentDoctor.Text = table[0];
            textBox_Specialization.Text = table[1];
            textBox_Reason.Text = table[3];
            textBox_Status.Text = table[5];
            textBox_QueueNumber.Text = table[4];
        }

        private void LoadVitalInfo(string vitalID)
        {
            string query = $"""
                SELECT Vitals.CheckDateTime,
                    Nurses.LastName + ', ' + Nurses.FirstName + ' ' + CASE WHEN Nurses.MiddleName IN (NULL, '') THEN ''
                        ELSE UPPER(SUBSTRING(Nurses.MiddleName, 1, 1)) + '.' END AS NurseName,
                    Vitals.Temperature, Vitals.PulseRate, Vitals.BreathingRate, Vitals.BloodPressure
                FROM Vitals JOIN Nurses ON Vitals.NurseID = Nurses.NurseID
                WHERE Vitals.VitalID = '{vitalID}';
                """;
            string[] table = Database.Query(query)[0];

            textBox_VitalDateTime.Text = DateTime.Parse(table[0]).ToString("MM/dd/yyyy hh:mm:ss tt");
            textBox_Nurse.Text = table[1];
            textBox_Temperature.Text = table[2];
            textBox_PulseRate.Text = table[3];
            textBox_BreathingRate.Text = table[4];
            textBox_BloodPressure.Text = table[5];
        }
        
        private void LoadDiagnosisInfo(string diagnosisID)
        {
            string query = $"""
                SELECT Diagnoses.DiagnosisDateTime,
                    Doctors.LastName + ', ' + Doctors.FirstName + ' ' + CASE WHEN Doctors.MiddleName IN (NULL, '') THEN ''
                        ELSE UPPER(SUBSTRING(Doctors.MiddleName, 1, 1)) + '.' END AS NurseName,
                    DiagnosisCategories.CategoryName, Diagnoses.Condition
                FROM Diagnoses
                    JOIN Doctors ON Diagnoses.DoctorID = Doctors.DoctorID
                    JOIN DiagnosisCategories ON Diagnoses.CategoryCode = DiagnosisCategories.CategoryCode
                WHERE Diagnoses.DiagnosisID = '{diagnosisID}';
                """;
            string[] table = Database.Query(query)[0];

            textBox_DiagnosisDateTime.Text = DateTime.Parse(table[0]).ToString("MM/dd/yyyy hh:mm:ss tt");
            textBox_Doctor.Text = table[1];
            textBox_Category.Text = table[2];
            textBox_Condition.Text = table[3];
        }
        
        private void LoadServiceInfo(string billingID)
        {
            string query = $"""
                SELECT Billings.BillingDateTime, Services.ServiceName, Billings.Description
                FROM Billings JOIN Services ON Billings.ServiceCode = Services.ServiceCode
                WHERE Billings.BillingID = '{billingID}';
                """;
            string[] table = Database.Query(query)[0];

            textBox_ServiceDateTime.Text = DateTime.Parse(table[0]).ToString("MM/dd/yyyy hh:mm:ss tt");
            textBox_ServiceCategory.Text = table[1];
            textBox_Description.Text = table[2];
        }

        private void ReloadCurrentTab()
        {
            textBox_VitalDateTime.Text = string.Empty;
            textBox_Nurse.Text = string.Empty;
            textBox_Temperature.Text = string.Empty;
            textBox_PulseRate.Text = string.Empty;
            textBox_BreathingRate.Text = string.Empty;
            textBox_BloodPressure.Text = string.Empty;

            textBox_DiagnosisDateTime.Text = string.Empty;
            textBox_Doctor.Text = string.Empty;
            textBox_Category.Text = string.Empty;
            textBox_Condition.Text = string.Empty;

            textBox_ServiceDateTime.Text = string.Empty;
            textBox_ServiceCategory.Text = string.Empty;
            textBox_Description.Text = string.Empty;

            if (tabControl1.SelectedTab == tabPage_Appointments)
            {
                LoadAppointmentsList();
            }
            else if (tabControl1.SelectedTab == tabPage_Vitals)
            {
                LoadVitalsList();
            }
            else if (tabControl1.SelectedTab == tabPage_Diagnoses)
            {
                LoadDiagnosesList();
            }
            else if (tabControl1.SelectedTab == tabPage_Services)
            {
                LoadServicesList();
            }
        }


        // EVENTS
        private void InfoPatientPage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                tabControl1.SelectedIndex = 0;
                LoadPatientInfo();
                ReloadCurrentTab();
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ReloadCurrentTab();
        }

        private void button_Confirm_Click(object sender, EventArgs e)
        {
            HomeForm.Instance.BackPage();
        }



        private void dataGridView_Appointments_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;
            LoadAppointmentInfo(appointmentsTable[e.RowIndex][0]);
        }

        private void dataGridView_Vitals_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;
            LoadVitalInfo(vitalsTable[e.RowIndex][0]);
        }

        private void dataGridView_Diagnoses_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;
            LoadDiagnosisInfo(diagnosesTable[e.RowIndex][0]);
        }

        private void dataGridView_Services_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;
            LoadServiceInfo(servicesTable[e.RowIndex][0]);
        }

    }
}
