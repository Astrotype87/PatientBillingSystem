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
    public partial class ViewNursesPage : UserControl
    {
        public ViewNursesPage()
        {
            InitializeComponent();
            IdleNurse();
        }

        private InputDetailsState inputDetailsState = InputDetailsState.Idle;
        private List<string[]> nursesTable;
        private string editingNurseID;


        // EDIT MODE
        private void IdleNurse()
        {
            label_AddEditNurse.Text = "Create / Edit Nurse";

            button_NewAddUpdate.Enabled = true;
            button_NewAddUpdate.Text = "NEW NURSE";

            button_EditDisc.Enabled = true;
            button_EditDisc.Text = "EDIT";

            button_Delete.Enabled = true;
            button_Delete.Text = "DELETE";

            inputDetailsState = Forms.InputDetailsState.Idle;

            textBox_NurseID.Text = string.Empty;
            textBox_LastName.Text = string.Empty;
            textBox_FirstName.Text = string.Empty;
            textBox_MiddleName.Text = string.Empty;
            comboBox_Gender.SelectedIndex = 0;

            textBox_NurseID.Text = string.Empty;
            textBox_LastName.Enabled = false;
            textBox_FirstName.Enabled = false;
            textBox_MiddleName.Enabled = false;
            comboBox_Gender.Enabled = false;
        }

        private void NewNurse()
        {
            label_AddEditNurse.Text = "Add New Nurse";

            button_NewAddUpdate.Enabled = true;
            button_NewAddUpdate.Text = "ADD NURSE";

            button_EditDisc.Enabled = true;
            button_EditDisc.Text = "DISCARD";

            button_Delete.Enabled = false;
            button_Delete.Text = "DELETE";

            inputDetailsState = Forms.InputDetailsState.Add;

            textBox_NurseID.Text = GetAvailableNurseID().ToString();
            textBox_LastName.Text = string.Empty;
            textBox_FirstName.Text = string.Empty;
            textBox_MiddleName.Text = string.Empty;
            comboBox_Gender.SelectedIndex = 0;

            textBox_LastName.Enabled = true;
            textBox_FirstName.Enabled = true;
            textBox_MiddleName.Enabled = true;
            comboBox_Gender.Enabled = true;
        }

        private void EditNurse()
        {
            label_AddEditNurse.Text = "Edit Nurse";

            button_NewAddUpdate.Enabled = true;
            button_NewAddUpdate.Text = "UPDATE NURSE";

            button_EditDisc.Enabled = true;
            button_EditDisc.Text = "DISCARD";

            button_Delete.Enabled = true;
            button_Delete.Text = "DELETE";

            inputDetailsState = Forms.InputDetailsState.Edit;


            // LOAD NURSE
            editingNurseID = this.nursesTable[dataGridView_Nurses.SelectedRows[0].Index][0];

            string query = $"""
                SELECT NurseID,
                    LastName, FirstName, MiddleName,
                    CASE WHEN Gender = 'M' THEN 'Male'
                        WHEN Gender = 'F' THEN 'Female'
                        WHEN Gender = 'I' THEN 'Intersex'
                        WHEN Gender = 'O' THEN 'Other' END AS Gender
                FROM Nurses WHERE NurseID = '{editingNurseID}';
                """;
            string[] nursesTable = Database.Query(query)[0];

            textBox_NurseID.Text = nursesTable[0];
            textBox_LastName.Text = nursesTable[1];
            textBox_FirstName.Text = nursesTable[2];
            textBox_MiddleName.Text = nursesTable[3];
            comboBox_Gender.Text = nursesTable[4];

            textBox_LastName.Enabled = true;
            textBox_FirstName.Enabled = true;
            textBox_MiddleName.Enabled = true;
            comboBox_Gender.Enabled = true;
        }


        // INFORMATION
        private void LoadNursesList()
        {
            string query = """
                SELECT NurseID,
                    LastName + ', ' + FirstName + ' ' + CASE WHEN MiddleName IN (NULL, '') THEN ''
                   	    ELSE UPPER(SUBSTRING(MiddleName, 1, 1)) + '.' END AS FullName,
                    CASE WHEN Gender = 'M' THEN 'Male'
                        WHEN Gender = 'F' THEN 'Female'
                        WHEN Gender = 'I' THEN 'Intersex'
                        WHEN Gender = 'O' THEN 'Other' END AS Gender
                FROM Nurses;
                """;
            nursesTable = Database.Query(query);

            dataGridView_Nurses.Rows.Clear();
            if (nursesTable[0][0] != string.Empty)
            for (int i = 0; i < nursesTable.Count; i++)
            {
                dataGridView_Nurses.Rows.Add(nursesTable[i]);
            }
        }

        private int GetAvailableNurseID()
        {
            int nurseID = 1;
            while (Database.Query($"SELECT NurseID FROM Nurses WHERE NurseID = '{nurseID}'")[0][0] != string.Empty)
                nurseID++;
            return nurseID;
        }




        // EVENTS
        private void ViewNursesPage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                IdleNurse();
                LoadNursesList();
            }
        }

        private void button_NewAddUpdate_Click(object sender, EventArgs e)
        {
            if (inputDetailsState == Forms.InputDetailsState.Idle)
                NewNurse(); // DO NOTHING
            else if (inputDetailsState == Forms.InputDetailsState.Add)
            {
                // CREATE NEW NURSE TO DATABASE
                string nurseID = textBox_NurseID.Text;
                string lastName = textBox_LastName.Text;
                string firstName = textBox_FirstName.Text;
                string middleName = textBox_MiddleName.Text;
                char gender = comboBox_Gender.SelectedItem.ToString()[0];

                string query = $"""
                    INSERT INTO Nurses VALUES (
                        '{nurseID}', '{lastName}', '{firstName}', '{middleName}', '{gender}');
                    """;
                Database.Query(query);

                LoadNursesList();
                IdleNurse();
            }
            else if (inputDetailsState == Forms.InputDetailsState.Edit)
            {
                if (MessageBox.Show("Do you want to save changes to this nurse?", "Update Nurse",
                    MessageBoxButtons.YesNo) != DialogResult.Yes) return;

                // UPDATE ACCOUNT TO DATABASE
                string nurseID = textBox_NurseID.Text;
                string lastName = textBox_LastName.Text;
                string firstName = textBox_FirstName.Text;
                string middleName = textBox_MiddleName.Text;
                char gender = comboBox_Gender.SelectedItem.ToString()[0];

                string query = $"""
                    UPDATE Nurses SET NurseID = '{nurseID}',
                        LastName = '{lastName}', FirstName = '{firstName}', MiddleName = '{middleName}',
                        Gender = '{gender}'
                    WHERE NurseID = '{nurseID}';
                    """;
                Database.Query(query);

                LoadNursesList();
                IdleNurse();
            }
        }

        private void button_EditDisc_Click(object sender, EventArgs e)
        {
            if (inputDetailsState == Forms.InputDetailsState.Idle)
            {
                if (nursesTable[0][0] != string.Empty)
                    EditNurse(); // DO NOTHING
                else
                {
                    MessageBox.Show("There is no nurse selected.", "Edit Nurse Failed");
                    IdleNurse();
                }
            }
            else if (inputDetailsState == Forms.InputDetailsState.Add)
            {
                // DISCARD NEW NURSE
                LoadNursesList();
                IdleNurse();
            }
            else if (inputDetailsState == Forms.InputDetailsState.Edit)
            {
                // DO NOTHING
                LoadNursesList();
                IdleNurse();
            }
        }

        private void button_Delete_Click(object sender, EventArgs e)
        {
            if (nursesTable[0][0] == string.Empty)
            {
                MessageBox.Show("There is no nurse selected.", "Edit Nurse Failed");
                IdleNurse();
            }
            // ASK CONFIRMATION
            else if (MessageBox.Show("Do you want to delete this nurse?", "Delete Nurse",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    // DELETE NURSE FROM DATABASE
                    string nurseID = nursesTable[dataGridView_Nurses.SelectedRows[0].Index][0];
                    string query = $"DELETE FROM Nurses WHERE NurseID = '{nurseID}';";
                    Database.Query(query);
                }
                catch
                {
                    MessageBox.Show("You can't delete this nurse because it is already referenced.", "Delete Nurse Failed");
                }

                LoadNursesList();
                IdleNurse();
            }
        }

        private void button_Confirm_Click(object sender, EventArgs e)
        {
            HomeForm.Instance.BackPage();
        }



    }
}
