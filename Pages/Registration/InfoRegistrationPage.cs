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
    public partial class InfoRegistrationPage : UserControl
    {
        private PageState pageState;
        private string editingPatientID;
        private bool isArchived;

        public InfoRegistrationPage()
        {
            InitializeComponent();
        }


        // STATES
        public void SetNewState()
        {
            pageState = PageState.New;
            label_Title.Text = "Register Patient";

            textBox_PatientID.Text = GetAvailablePatientID().ToString();
            textBox_LastName.Text = string.Empty;
            textBox_FirstName.Text = string.Empty;
            textBox_MiddleName.Text = string.Empty;

            textBox_Age.Text = string.Empty;
            dateTimePicker_DateOfBirth.Value = DateTime.Parse("2000/01/01"); ;
            comboBox_Gender.SelectedIndex = 0;
            textBox_ContactNum.Text = string.Empty;
            textBox_Address.Text = string.Empty;

            textBox_LastName.ReadOnly = false;
            textBox_FirstName.ReadOnly = false;
            textBox_MiddleName.ReadOnly = false;
            textBox_ContactNum.ReadOnly = false;
            textBox_Address.ReadOnly = false;

            dateTimePicker_DateOfBirth.Enabled = true;
            comboBox_Gender.Enabled = true;

            button_Archive.Enabled = false;
            button_Confirm.Text = "ARCHIVE";

            button_Confirm.Text = "REGISTER PATIENT";
            button_Cancel.Text = "CANCEL";
        }

        public void SetInfoState(string patientID)
        {
            pageState = PageState.Info;
            label_Title.Text = "Patient Details";
            editingPatientID = patientID;

            string query = $"""
                SELECT PatientID, LastName, FirstName, MiddleName,
                    CASE
                      	WHEN Gender = 'M' THEN 'Male'
                        WHEN Gender = 'F' THEN 'Female'
                        WHEN Gender = 'I' THEN 'Intersex'
                        WHEN Gender = 'O' THEN 'Other' END AS Gender,
                    DateOfBirth, Address, ContactNum, IsArchived
                FROM Patients WHERE PatientID = '{patientID}'
                """;
            string[] patientRow = Database.Query(query)[0];

            textBox_PatientID.Text = patientRow[0];
            textBox_LastName.Text = patientRow[1];
            textBox_FirstName.Text = patientRow[2];
            textBox_MiddleName.Text = patientRow[3];
            comboBox_Gender.Text = patientRow[4];
            dateTimePicker_DateOfBirth.Value = DateTime.Parse(patientRow[5]);
            textBox_Address.Text = patientRow[6];
            textBox_ContactNum.Text = patientRow[7];

            textBox_LastName.ReadOnly = true;
            textBox_FirstName.ReadOnly = true;
            textBox_MiddleName.ReadOnly = true;
            textBox_ContactNum.ReadOnly = true;
            textBox_Address.ReadOnly = true;

            isArchived = bool.Parse(patientRow[8]);
            button_Archive.Enabled = true;
            button_Archive.Text = !isArchived ? "ARCHIVE" : "UNARCHIVE";

            dateTimePicker_DateOfBirth.Enabled = false;
            comboBox_Gender.Enabled = false;

            button_Confirm.Text = "OK";
            button_Cancel.Text = "EDIT";
        }

        public void EditState(string patientID)
        {
            pageState = PageState.Edit;
            label_Title.Text = "Edit Patient Details";
            editingPatientID = patientID;

            textBox_LastName.ReadOnly = false;
            textBox_FirstName.ReadOnly = false;
            textBox_MiddleName.ReadOnly = false;
            textBox_ContactNum.ReadOnly = false;
            textBox_Address.ReadOnly = false;

            dateTimePicker_DateOfBirth.Enabled = true;
            comboBox_Gender.Enabled = true;

            button_Confirm.Text = "UPDATE";
            button_Cancel.Text = "DISCARD";
        }


        // INFORMATION
        private int GetAvailablePatientID()
        {
            int patientID = 1;
            while (Database.Query($"SELECT PatientID FROM Patients WHERE PatientID = '{patientID}'")[0][0] != string.Empty)
                patientID++;
            return patientID;
        }


        // EVENT METHODS
        private void NewPatientPage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                Debug.WriteLine("Hello");
                comboBox_Gender.SelectedIndex = 0;
                SetNewState();
            }
        }

        private void button_Confirm_Click(object sender, EventArgs e)
        {
            if (pageState == PageState.New)
            {
                // CREATE NEW PATIENT RECORD
                string patientID = textBox_PatientID.Text;
                string lastName = textBox_LastName.Text;
                string firstName = textBox_FirstName.Text;
                string middleName = textBox_MiddleName.Text;
                string gender = comboBox_Gender.SelectedItem.ToString().Substring(0, 1).ToUpper();
                string dateOfBirth = dateTimePicker_DateOfBirth.Value.ToString("yyyy-MM-dd");
                string address = textBox_Address.Text;
                string contactNum = textBox_ContactNum.Text;

                string queryPatient = $"""
                 INSERT INTO Patients VALUES ('{patientID}', '{lastName}', '{firstName}', '{middleName}',
                     '{gender}', '{dateOfBirth}', '{address}', '{contactNum}', 'False');
                 """;
                Database.Query(queryPatient);

                MessageBox.Show("The new patient record has been successfully created!", "New Patient Record Successful");
                HomeForm.Instance.BackPage();
            }
            else if (pageState == PageState.Info)
            {
                HomeForm.Instance.BackPage();
            }
            else if (pageState == PageState.Edit)
            {
                string lastName = textBox_LastName.Text;
                string firstName = textBox_FirstName.Text;
                string middleName = textBox_MiddleName.Text;
                string gender = comboBox_Gender.Text[0].ToString();
                string dateOfBirth = dateTimePicker_DateOfBirth.Value.ToString("yyyy-MM-dd");
                string address = textBox_Address.Text;
                string contactNum = textBox_ContactNum.Text;

                string query = $"""
                    UPDATE Patients SET
                        LastName = '{lastName}', FirstName = '{firstName}', MiddleName = '{middleName}',
                        Gender = '{gender}', DateOfBirth = '{dateOfBirth}',
                        Address = '{address}', ContactNum = '{contactNum}'
                    WHERE PatientID = '{editingPatientID}';
                    """;
                Database.Query(query);

                MessageBox.Show("The changes to patient details has been saved.", "Edit Patient Details Successful");
                SetInfoState(editingPatientID);
            }
        }

        private void button_Cancel_Click(object sender, EventArgs e)
        {
            if (pageState == PageState.New)
            {
                if (Program.ShowDiscardInputDialog())
                    HomeForm.Instance.BackPage();
            }
            else if (pageState == PageState.Info)
            {
                EditState(editingPatientID);
            }
            else if (pageState == PageState.Edit)
            {
                if (Program.ShowDiscardInputDialog())
                    SetInfoState(editingPatientID);
            }
        }

        private void button_Archive_Click(object sender, EventArgs e)
        {
            // ARCHIVE PATIENT
            DialogResult dialogResult;
            if (!isArchived)
            {
                dialogResult = MessageBox.Show("Do you want to archive this patient record?",
                "Archive Patient Record", MessageBoxButtons.YesNo);
            }
            else
            {
                dialogResult = MessageBox.Show("Do you want to unarchive this patient record?",
                "Unarchive Patient Record", MessageBoxButtons.YesNo);
            }
            if (dialogResult != DialogResult.Yes) return;

            string query = $"""
                UPDATE Patients SET IsArchived = '{!isArchived}' WHERE PatientID = '{editingPatientID}';
                """;
            Database.Query(query);

            SetInfoState(editingPatientID);
        }

        private void textBox_ContactNum_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void dateTimePicker_DateOfBirth_ValueChanged(object sender, EventArgs e)
        {
            textBox_Age.Text = Program.CalculateAge(dateTimePicker_DateOfBirth.Value).ToString();
        }



    }
}
