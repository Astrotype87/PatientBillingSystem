using PatientBillingSystem.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PatientBillingSystem.Pages
{
    public partial class InfoDiagnosisPage : UserControl
    {
        private PageState pageState;
        private string editingDiagnosisID;
        private List<string[]> categoryCodeTable;

        public InfoDiagnosisPage()
        {
            InitializeComponent();
            LoadCategoriesToComboBox();
        }


        // STATES
        public void SetNewState()
        {
            pageState = PageState.New;
            label_Title.Text = "New Diagnosis Report";

            textBox_PatientID.Text = string.Empty;
            textBox_PatientName.Text = string.Empty;
            textBox_Gender.Text = string.Empty;
            textBox_Age.Text = string.Empty;
            textBox_DoctorID.Text = string.Empty;
            textBox_DoctorName.Text = string.Empty;

            textBox_DiagnosisID.Text = GetAvailableDiagnosisID().ToString();
            comboBox_Category.SelectedIndex = 0;
            textBox_Condition.Text = string.Empty;

            dateTimePicker_DiagnosisDateTime.Value = DateTime.Now;

            comboBox_Category.Enabled = true;
            textBox_Condition.ReadOnly = false;

            button_SearchPatient.Enabled = true;
            button_SearchDoctor.Enabled = true;

            button_Confirm.Text = "SUBMIT DIAGNOSIS REPORT";
            button_Cancel.Text = "CANCEL";
        }

        public void SetInfoState(string diagnosisID)
        {
            pageState = PageState.Info;
            label_Title.Text = "Diagnosis Report";
            editingDiagnosisID = diagnosisID;

            string query = $"""
                SELECT DiagnosisID, PatientID, DoctorID, DiagnosisDateTime,
                    DiagnosisCategories.CategoryName, Diagnoses.Condition
                FROM Diagnoses JOIN DiagnosisCategories ON Diagnoses.CategoryCode = DiagnosisCategories.CategoryCode
                WHERE DiagnosisID = '{diagnosisID}';
                """;
            string[] diagnosisRow = Database.Query(query)[0];

            textBox_DiagnosisID.Text = diagnosisRow[0];
            LoadPatientInformation(diagnosisRow[1]);
            LoadDoctorInformation(diagnosisRow[2]);
            dateTimePicker_DiagnosisDateTime.Value = DateTime.Parse(diagnosisRow[3]);
            comboBox_Category.Text = diagnosisRow[4];
            textBox_Condition.Text = diagnosisRow[5];

            comboBox_Category.Enabled = false;
            textBox_Condition.ReadOnly = true;

            button_SearchPatient.Enabled = false;
            button_SearchDoctor.Enabled = false;

            button_Confirm.Text = "OK";
            button_Cancel.Text = "EDIT";
        }

        public void SetEditState(string diagnosisID)
        {
            pageState = PageState.Edit;
            label_Title.Text = "Edit Diagnosis Report";
            editingDiagnosisID = diagnosisID;

            comboBox_Category.Enabled = true;
            textBox_Condition.ReadOnly = false;

            button_SearchPatient.Enabled = true;
            button_SearchDoctor.Enabled = true;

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

        private void LoadCategoriesToComboBox()
        {
            string query = "SELECT * FROM DiagnosisCategories";
            categoryCodeTable = Database.Query(query);

            comboBox_Category.Items.Clear();
            foreach (string[] serviceRow in categoryCodeTable)
                comboBox_Category.Items.Add(serviceRow[1]);

            comboBox_Category.SelectedIndex = 0;
        }

        private int GetAvailableDiagnosisID()
        {
            int diagnosisID = 1;
            while (Database.Query($"SELECT DiagnosisID FROM Diagnoses WHERE DiagnosisID = '{diagnosisID}'")[0][0] != string.Empty)
                diagnosisID++;
            return diagnosisID;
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

        private void button_SearchDoctor_Click(object sender, EventArgs e)
        {
            SearchDoctorForm searchDoctorForm = new SearchDoctorForm();
            searchDoctorForm.ShowDialog();

            if (!string.IsNullOrEmpty(searchDoctorForm.DoctorID))
                LoadDoctorInformation(searchDoctorForm.DoctorID);
        }

        private void button_Confirm_Click(object sender, EventArgs e)
        {
            if (pageState == PageState.New)
            {
                if (string.IsNullOrEmpty(textBox_PatientID.Text)
                    || string.IsNullOrEmpty(textBox_DoctorID.Text))
                {
                    MessageBox.Show("Make sure both patient and doctor are selected.", "New Diagnosis Report Failed");
                    return;
                }

                // CREATE NEW DIAGNOSIS RECORD
                string vitalID = textBox_DiagnosisID.Text;
                string patientID = textBox_PatientID.Text;
                string doctorID = textBox_DoctorID.Text;
                string diagnosisDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string categoryCode = categoryCodeTable[comboBox_Category.SelectedIndex][0].ToString();
                string condition = textBox_Condition.Text;

                string queryVitals = $"""
                    INSERT INTO Diagnoses VALUES
                        ('{vitalID}', '{patientID}', '{doctorID}', '{diagnosisDateTime}',
                        '{categoryCode}', '{condition}')
                    """;
                Database.Query(queryVitals);

                // CREATE NEW BILLING FOR DOCTOR DIGNOSIS FEES
                string billingID = GetAvailableBillingID().ToString();
                string serviceCode = "CON-1";
                string description = "Diagnosis by doctor";
                string billingDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                string queryBills = $"""
                    INSERT INTO Billings VALUES
                        ('{billingID}', '{patientID}', '{serviceCode}', '{description}', '{billingDateTime}',
                        (SELECT BaseAmount FROM Services WHERE ServiceCode = '{serviceCode}'),
                        '0', 'NOT PAID');
                    """;
                Database.Query(queryBills);

                MessageBox.Show("The new diagnosis report has been submitted.", "New Diagnosis Report Submitted");
                HomeForm.Instance.BackPage();
            }
            else if (pageState == PageState.Info)
            {
                HomeForm.Instance.BackPage();
            }
            else if (pageState == PageState.Edit)
            {
                string diagnosisID = textBox_DiagnosisID.Text;
                string patientID = textBox_PatientID.Text;
                string doctorID = textBox_DoctorID.Text;
                string categoryCode = categoryCodeTable[comboBox_Category.SelectedIndex][0].ToString();
                string condition = textBox_Condition.Text;

                string query = $"""
                    UPDATE Diagnoses SET
                        PatientID = '{patientID}', DoctorID = '{doctorID}',
                        CategoryCode = '{categoryCode}', Condition = '{condition}'
                    WHERE DiagnosisID = '{diagnosisID}';
                    """;
                Database.Query(query);

                MessageBox.Show("The changes to diagnosis report has been saved.", "Edit Diagnosis Report Successful");
                SetInfoState(editingDiagnosisID);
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
                SetEditState(editingDiagnosisID);
            }
            else if (pageState == PageState.Edit)
            {
                if (MessageBox.Show("Are you sure to discard changes?", "Discard Changes",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                    SetInfoState(editingDiagnosisID);
            }
        }



    }
}
