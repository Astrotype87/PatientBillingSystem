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

namespace PatientBillingSystem.Pages
{
    public partial class InfoVitalsPage : UserControl
    {
        private PageState pageState;
        private string editingVitalID;

        public InfoVitalsPage()
        {
            InitializeComponent();
        }


        // STATES
        public void SetNewState()
        {
            pageState = PageState.New;
            label_Title.Text = "New Vitals Report";

            textBox_PatientID.Text = string.Empty;
            textBox_PatientName.Text = string.Empty;
            textBox_Gender.Text = string.Empty;
            textBox_Age.Text = string.Empty;
            textBox_NurseID.Text = string.Empty;
            textBox_NurseName.Text = string.Empty;

            textBox_VitalID.Text = GetAvailableVitalID().ToString();
            textBox_Temperature.Text = string.Empty;
            textBox_PulseRate.Text = string.Empty;
            textBox_BreathingRate.Text = string.Empty;
            textBox_BloodPressure.Text = string.Empty;

            dateTimePicker_CheckDateTime.Value = DateTime.Now;

            textBox_Temperature.ReadOnly = false;
            textBox_PulseRate.ReadOnly = false;
            textBox_BreathingRate.ReadOnly = false;
            textBox_BloodPressure.ReadOnly = false;

            button_SearchPatient.Enabled = true;
            button_SearchNurse.Enabled = true;

            button_Confirm.Text = "SUBMIT VITALS REPORT";
            button_Cancel.Text = "CANCEL";
        }

        public void SetInfoState(string vitalID)
        {
            pageState = PageState.Info;
            label_Title.Text = "Vitals Report";
            editingVitalID = vitalID;

            string query = $"""
                SELECT * FROM Vitals WHERE VitalID = '{vitalID}';
                """;
            string[] vitalRow = Database.Query(query)[0];

            textBox_VitalID.Text = vitalRow[0];
            LoadPatientInformation(vitalRow[1]);
            LoadNurseInformation(vitalRow[2]);
            dateTimePicker_CheckDateTime.Value = DateTime.Parse(vitalRow[3]);
            textBox_Temperature.Text = vitalRow[4];
            textBox_PulseRate.Text = vitalRow[5];
            textBox_BreathingRate.Text = vitalRow[6];
            textBox_BloodPressure.Text = vitalRow[7];

            textBox_Temperature.ReadOnly = true;
            textBox_PulseRate.ReadOnly = true;
            textBox_BreathingRate.ReadOnly = true;
            textBox_BloodPressure.ReadOnly = true;

            button_SearchPatient.Enabled = false;
            button_SearchNurse.Enabled = false;

            button_Confirm.Text = "OK";
            button_Cancel.Text = "EDIT";
        }

        public void SetEditState(string vitalID)
        {
            pageState = PageState.Edit;
            label_Title.Text = "Edit Vitals Report";
            editingVitalID = vitalID;

            textBox_Temperature.ReadOnly = false;
            textBox_PulseRate.ReadOnly = false;
            textBox_BreathingRate.ReadOnly = false;
            textBox_BloodPressure.ReadOnly = false;

            // button_SearchPatient.Enabled = true;
            button_SearchNurse.Enabled = true;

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

        private void LoadNurseInformation(string nurseID)
        {
            string query = $"""
                SELECT NurseID,
                    LastName + ', ' + FirstName + ' ' + CASE WHEN MiddleName IN (NULL, '') THEN ''
                    ELSE UPPER(SUBSTRING(MiddleName, 1, 1)) + '.' END AS FullName
                FROM Nurses WHERE NurseID = '{nurseID}';
                """;
            string[] row = Database.Query(query)[0];

            if (string.IsNullOrEmpty(row[0])) return;
            textBox_NurseID.Text = row[0];
            textBox_NurseName.Text = row[1];
        }


        private int GetAvailableVitalID()
        {
            int vitalID = 1;
            while (Database.Query($"SELECT VitalID FROM Vitals WHERE VitalID = '{vitalID}'")[0][0] != string.Empty)
                vitalID++;
            return vitalID;
        }

        private int GetAvailableBillingID()
        {
            int billingID = 1;
            while (Database.Query($"SELECT BillingID FROM Billings WHERE BillingID = '{billingID}'")[0][0] != string.Empty)
                billingID++;
            return billingID;
        }


        // EVENTS
        private void button_SearchPatient_Click(object sender, EventArgs e)
        {
            SearchPatientForm searchPatientForm = new SearchPatientForm();
            searchPatientForm.ShowDialog();

            if (!string.IsNullOrEmpty(searchPatientForm.PatientID))
                LoadPatientInformation(searchPatientForm.PatientID);
        }

        private void button_SearchNurse_Click(object sender, EventArgs e)
        {
            SearchNurseForm searchNurseForm = new SearchNurseForm();
            searchNurseForm.ShowDialog();

            if (!string.IsNullOrEmpty(searchNurseForm.NurseID))
                LoadNurseInformation(searchNurseForm.NurseID);
        }

        private void button_Confirm_Click(object sender, EventArgs e)
        {
            if (pageState == PageState.New)
            {
                if (string.IsNullOrEmpty(textBox_PatientID.Text)
                    || string.IsNullOrEmpty(textBox_NurseID.Text))
                {
                    MessageBox.Show("Make sure both patient and nurse are selected.", "New Vitals Report Failed");
                    return;
                }

                // CREATE NEW VITALS RECORD
                string vitalID = textBox_VitalID.Text;
                string patientID = textBox_PatientID.Text;
                string nurseID = textBox_NurseID.Text;
                string checkDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string temperature = textBox_Temperature.Text;
                string pulseRate = textBox_PulseRate.Text;
                string breathingRate = textBox_BreathingRate.Text;
                string bloodPressure = textBox_BloodPressure.Text;

                string queryVitals = $"""
                    INSERT INTO Vitals VALUES
                        ('{vitalID}', '{patientID}', '{nurseID}', '{checkDateTime}',
                        '{temperature}', '{pulseRate}', '{breathingRate}', '{bloodPressure}')
                    """;
                Database.Query(queryVitals);

                // CREATE NEW BILLING FOR NURSE VITAL CHECK FEES
                string billingID = GetAvailableBillingID().ToString();
                string serviceCode = "VIT-1";
                string description = "Vitals checkup by nurse";
                string billingDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                
                string queryBills = $"""
                    INSERT INTO Billings VALUES
                        ('{billingID}', '{patientID}', '{serviceCode}', '{description}', '{billingDateTime}',
                        (SELECT BaseAmount FROM Services WHERE ServiceCode = '{serviceCode}'),
                        '0', 'NOT PAID');
                    """;
                Database.Query(queryBills);

                MessageBox.Show("The new vitals report has been submitted.", "New Vitals Report Submitted");
                HomeForm.Instance.BackPage();
            }
            else if (pageState == PageState.Info)
            {
                HomeForm.Instance.BackPage();
            }
            else if (pageState == PageState.Edit)
            {
                string vitalID = textBox_VitalID.Text;
                string patientID = textBox_PatientID.Text;
                string nurseID = textBox_NurseID.Text;
                string temperature = textBox_Temperature.Text;
                string pulseRate = textBox_PulseRate.Text;
                string breathingRate = textBox_BreathingRate.Text;
                string bloodPressure = textBox_BloodPressure.Text;

                string query = $"""
                    UPDATE Vitals SET
                        PatientID = '{patientID}', NurseID = '{nurseID}',
                        Temperature = '{temperature}', PulseRate = '{pulseRate}',
                        BreathingRate = '{breathingRate}', BloodPressure = '{bloodPressure}'
                    WHERE VitalID = '{vitalID}';
                    """;
                Database.Query(query);

                MessageBox.Show("The changes to vitals report has been saved.", "Edit Vitals Report Successful");
                SetInfoState(editingVitalID);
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
                SetEditState(editingVitalID);
            }
            else if (pageState == PageState.Edit)
            {
                if (MessageBox.Show("Are you sure to discard changes?", "Discard Changes",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                    SetInfoState(editingVitalID);
            }
        }


    }
}
