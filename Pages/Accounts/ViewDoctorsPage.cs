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
    public partial class ViewDoctorsPage : UserControl
    {
        public ViewDoctorsPage()
        {
            InitializeComponent();
            IdleDoctor();
        }

        private InputDetailsState inputDetailsState = InputDetailsState.Idle;
        private List<string[]> doctorsTable;
        private string editingDoctorID;
        private string selectedSpecialtyCode;


        // EDIT MODE
        private void IdleDoctor()
        {
            label_AddEditNurse.Text = "Create / Edit Doctor";

            button_NewAddUpdate.Enabled = true;
            button_NewAddUpdate.Text = "NEW DOCTOR";

            button_EditDisc.Enabled = true;
            button_EditDisc.Text = "EDIT";

            button_Delete.Enabled = true;
            button_Delete.Text = "DELETE";

            inputDetailsState = Forms.InputDetailsState.Idle;

            textBox_DoctorID.Text = string.Empty;
            textBox_LastName.Text = string.Empty;
            textBox_FirstName.Text = string.Empty;
            textBox_MiddleName.Text = string.Empty;
            comboBox_Gender.SelectedIndex = 0;
            textBox_Specialization.Text = string.Empty;
             

            textBox_DoctorID.Text = string.Empty;
            textBox_LastName.Enabled = false;
            textBox_FirstName.Enabled = false;
            textBox_MiddleName.Enabled = false;
            comboBox_Gender.Enabled = false;
            button_SearchSpecialization.Enabled = false;
        }

        private void NewDoctor()
        {
            label_AddEditNurse.Text = "Add New Doctor";

            button_NewAddUpdate.Enabled = true;
            button_NewAddUpdate.Text = "ADD DOCTOR";
            
            button_EditDisc.Enabled = true;
            button_EditDisc.Text = "DISCARD";

            button_Delete.Enabled = false;
            button_Delete.Text = "DELETE";

            inputDetailsState = Forms.InputDetailsState.Add;

            textBox_DoctorID.Text = GetAvailableDoctorID().ToString();
            textBox_LastName.Text = string.Empty;
            textBox_FirstName.Text = string.Empty;
            textBox_MiddleName.Text = string.Empty;
            comboBox_Gender.SelectedIndex = 0;
            textBox_Specialization.Text = string.Empty;

            textBox_LastName.Enabled = true;
            textBox_FirstName.Enabled = true;
            textBox_MiddleName.Enabled = true;
            comboBox_Gender.Enabled = true;
            button_SearchSpecialization.Enabled = true;
        }

        private void EditDoctor()
        {
            label_AddEditNurse.Text = "Edit Doctor";

            button_NewAddUpdate.Enabled = true;
            button_NewAddUpdate.Text = "UPDATE DOCTOR";

            button_EditDisc.Enabled = true;
            button_EditDisc.Text = "DISCARD";

            button_Delete.Enabled = true;
            button_Delete.Text = "DELETE";

            inputDetailsState = Forms.InputDetailsState.Edit;


            // LOAD DOCTOR ID
            editingDoctorID = this.doctorsTable[dataGridView_Doctors.SelectedRows[0].Index][0];

            string query = $"""
                SELECT DoctorID,
                    LastName, FirstName, MiddleName,
                    CASE WHEN Gender = 'M' THEN 'Male'
                        WHEN Gender = 'F' THEN 'Female'
                        WHEN Gender = 'I' THEN 'Intersex'
                        WHEN Gender = 'O' THEN 'Other' END AS Gender,
                    (SELECT TOP 1 SpecialtyName FROM Specialties WHERE SpecialtyCode = Doctors.SpecialtyCode),
                	SpecialtyCode
                FROM Doctors WHERE DoctorID = '{editingDoctorID}';
                """;
            string[] doctorRow = Database.Query(query)[0];

            textBox_DoctorID.Text = doctorRow[0];
            textBox_LastName.Text = doctorRow[1];
            textBox_FirstName.Text = doctorRow[2];
            textBox_MiddleName.Text = doctorRow[3];
            comboBox_Gender.Text = doctorRow[4];
            textBox_Specialization.Text = doctorRow[5];
            selectedSpecialtyCode = doctorRow[6];

            textBox_LastName.Enabled = true;
            textBox_FirstName.Enabled = true;
            textBox_MiddleName.Enabled = true;
            comboBox_Gender.Enabled = true;
            button_SearchSpecialization.Enabled = true;
        }


        // INFORMATION
        private void LoadDoctorsList()
        {
            string query = """
                SELECT DoctorID,
                    LastName + ', ' + FirstName + ' ' + CASE WHEN MiddleName IN (NULL, '') THEN ''
                   	    ELSE UPPER(SUBSTRING(MiddleName, 1, 1)) + '.' END AS FullName,
                    CASE WHEN Gender = 'M' THEN 'Male'
                        WHEN Gender = 'F' THEN 'Female'
                        WHEN Gender = 'I' THEN 'Intersex'
                        WHEN Gender = 'O' THEN 'Other' END AS Gender,
                    (SELECT TOP 1 SpecialtyName
                        FROM Specialties
                        WHERE SpecialtyCode = d.SpecialtyCode
                    ) AS Specialization
                FROM Doctors d;
                """;
            doctorsTable = Database.Query(query);

            dataGridView_Doctors.Rows.Clear();
            if (doctorsTable[0][0] != string.Empty)
            for (int i = 0; i < doctorsTable.Count; i++)
            {
                dataGridView_Doctors.Rows.Add(doctorsTable[i]);
            }
        }

        private int GetAvailableDoctorID()
        {
            int doctorID = 1;
            while (Database.Query($"SELECT DoctorID FROM Doctors WHERE DoctorID = '{doctorID}'")[0][0] != string.Empty)
                doctorID++;
            return doctorID;
        }


        // EVENTS
        private void ViewDoctorsPage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                IdleDoctor();
                LoadDoctorsList();
            }
        }

        private void button_NewAddUpdate_Click(object sender, EventArgs e)
        {
            if (inputDetailsState == InputDetailsState.Idle)
                NewDoctor(); // DO NOTHING
            else if (inputDetailsState == InputDetailsState.Add)
            {
                if (string.IsNullOrEmpty(selectedSpecialtyCode))
                {
                    MessageBox.Show("Please enter a specialization field.", "Create Doctor Failed");
                    return;
                }

                // CREATE NEW DOCTOR TO DATABASE
                string doctorID = textBox_DoctorID.Text;
                string lastName = textBox_LastName.Text;
                string firstName = textBox_FirstName.Text;
                string middleName = textBox_MiddleName.Text;
                char gender = comboBox_Gender.SelectedItem.ToString()[0];
                string specialtyCode = selectedSpecialtyCode;

                string query = $"""
                    INSERT INTO Doctors VALUES (
                        '{doctorID}', '{lastName}', '{firstName}', '{middleName}', '{gender}', '{specialtyCode}');
                    """;
                Database.Query(query);

                LoadDoctorsList();
                IdleDoctor();
            }
            else if (inputDetailsState == InputDetailsState.Edit)
            {
                if (MessageBox.Show("Do you want to save changes to this doctor?", "Update Doctor",
                    MessageBoxButtons.YesNo) != DialogResult.Yes) return;

                // UPDATE ACCOUNT TO DATABASE
                string doctorID = textBox_DoctorID.Text;
                string lastName = textBox_LastName.Text;
                string firstName = textBox_FirstName.Text;
                string middleName = textBox_MiddleName.Text;
                char gender = comboBox_Gender.SelectedItem.ToString()[0];
                string specialtyCode = selectedSpecialtyCode;

                string query = $"""
                    UPDATE Doctors SET DoctorID = '{doctorID}',
                        LastName = '{lastName}', FirstName = '{firstName}', MiddleName = '{middleName}',
                        Gender = '{gender}', SpecialtyCode = '{specialtyCode}'
                    WHERE DoctorID = '{doctorID}';
                    """;
                Database.Query(query);

                LoadDoctorsList();
                IdleDoctor();
            }
        }

        private void button_EditDisc_Click(object sender, EventArgs e)
        {
            if (inputDetailsState == InputDetailsState.Idle)
            {
                if (doctorsTable[0][0] != string.Empty)
                    EditDoctor(); // DO NOTHING
                else
                {
                    MessageBox.Show("There is no doctor selected.", "Edit Doctor Failed");
                    IdleDoctor();
                }
            }
            else if (inputDetailsState == Forms.InputDetailsState.Add)
            {
                // DISCARD NEW DOCTOR
                LoadDoctorsList();
                IdleDoctor();
            }
            else if (inputDetailsState == Forms.InputDetailsState.Edit)
            {
                // DO NOTHING
                LoadDoctorsList();
                IdleDoctor();
            }
        }

        private void button_Delete_Click(object sender, EventArgs e)
        {
            if (doctorsTable[0][0] == string.Empty)
            {
                MessageBox.Show("There is no doctor selected.", "Edit Doctor Failed");
                IdleDoctor();
            }
            // ASK CONFIRMATION
            else if (MessageBox.Show("Do you want to delete this doctor?", "Delete Doctor",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    // DELETE DOCTOR FROM DATABASE
                    string doctorID = doctorsTable[dataGridView_Doctors.SelectedRows[0].Index][0];
                    string query = $"DELETE FROM Doctors WHERE DoctorID = '{doctorID}';";
                    Database.Query(query);
                }
                catch
                {
                    MessageBox.Show("You can't delete this doctor because it is already referenced.", "Delete Doctor Failed");
                }

                LoadDoctorsList();
                IdleDoctor();
            }
        }

        private void button_Confirm_Click(object sender, EventArgs e)
        {
            HomeForm.Instance.BackPage();
        }

        private void button_SearchSpecialization_Click(object sender, EventArgs e)
        {
            SearchSpecialtyForm searchSpecialtyForm = new SearchSpecialtyForm();
            searchSpecialtyForm.ShowDialog();

            selectedSpecialtyCode = searchSpecialtyForm.SpecialtyCode;

            if (!string.IsNullOrEmpty(selectedSpecialtyCode))
            {
                string query = $"""
                    SELECT SpecialtyName FROM Specialties WHERE SpecialtyCode = '{selectedSpecialtyCode}'
                    """;
                textBox_Specialization.Text = Database.Query(query)[0][0];
            }
        }
    }
}
