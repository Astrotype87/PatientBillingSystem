using PatientBillingSystem.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PatientBillingSystem.Pages
{
    public partial class ManageDoctorSchedulePage : UserControl
    {
        private InputDetailsState inputDetailsState;
        private string selectedDoctorID;
        private string selectedScheduleID;
        private List<string[]> doctorScheduleTable;



        public ManageDoctorSchedulePage()
        {
            InitializeComponent();
        }


        // SCHEDULE EDITING STATES
        private void IdleSchedule()
        {
            inputDetailsState = InputDetailsState.Idle;
            label_AddEditSchedule.Text = "Schedule Day Details";
            selectedScheduleID = string.Empty;

            button_NewAddUpdate.Text = "NEW SCHED DAY";
            button_EditDisc.Text = "EDIT";
            UpdateButtonState();
            dataGridView_DoctorSchedules.ClearSelection();

            comboBox_Weekday.Enabled = false;
            button_StartAmPm.Enabled = false;
            button_EndAmPm.Enabled = false;

            numUpDown_StartHour.Enabled = false;
            numUpDown_StartMin.Enabled = false;
            numUpDown_EndHour.Enabled = false;
            numUpDown_EndMin.Enabled = false;
            numericUpDown_Cutoff.Enabled = false;
        }

        private void NewSchedule()
        {
            inputDetailsState = InputDetailsState.Add;
            label_AddEditSchedule.Text = "Add Schedule Day";

            button_NewAddUpdate.Text = "ADD SCHED DAY";
            button_EditDisc.Text = "DISCARD";
            UpdateButtonState();
            dataGridView_DoctorSchedules.ClearSelection();

            comboBox_Weekday.Enabled = true;
            button_StartAmPm.Enabled = true;
            button_EndAmPm.Enabled = true;

            numUpDown_StartHour.Enabled = true;
            numUpDown_StartMin.Enabled = true;
            numUpDown_EndHour.Enabled = true;
            numUpDown_EndMin.Enabled = true;
            numericUpDown_Cutoff.Enabled = true;

            comboBox_Weekday.SelectedIndex = 0;
        }

        private void EditSchedule()
        {
            inputDetailsState = InputDetailsState.Edit;
            label_AddEditSchedule.Text = "Edit Schedule Day";

            button_NewAddUpdate.Text = "UPDATE SCHED DAY";
            button_EditDisc.Text = "DISCARD";
            UpdateButtonState();


            comboBox_Weekday.Enabled = true;
            button_StartAmPm.Enabled = true;
            button_EndAmPm.Enabled = true;

            numUpDown_StartHour.Enabled = true;
            numUpDown_StartMin.Enabled = true;
            numUpDown_EndHour.Enabled = true;
            numUpDown_EndMin.Enabled = true;
            numericUpDown_Cutoff.Enabled = true;
        }

        private void UpdateButtonState()
        {
            if (string.IsNullOrEmpty(selectedDoctorID))
            {
                button_NewAddUpdate.Enabled = false;
                button_EditDisc.Enabled = false;
                button_Delete.Enabled = false;
            }
            else
            {
                button_NewAddUpdate.Enabled = true;
                button_EditDisc.Enabled = !string.IsNullOrEmpty(selectedScheduleID) || inputDetailsState == InputDetailsState.Add;
                button_Delete.Enabled = !string.IsNullOrEmpty(selectedScheduleID) && inputDetailsState != InputDetailsState.Add;
            }
        }

        private int GetAvailableScheduleID()
        {
            int scheduleID = 1;
            while (Database.Query($"SELECT ScheduleID FROM DoctorSchedule WHERE ScheduleID = '{scheduleID}'")[0][0] != string.Empty)
                scheduleID++;
            return scheduleID;
        }


        // INFORMATION
        private void LoadDoctorInformation()
        {
            string query = $"""
                SELECT DoctorID,
                    LastName + ', ' + FirstName + ' ' + CASE WHEN MiddleName IN (NULL, '') THEN ''
                    ELSE UPPER(SUBSTRING(MiddleName, 1, 1)) + '.' END AS FullName,
                    s.SpecialtyName
                FROM Doctors D
                    JOIN Specialties s ON d.SpecialtyCode = s.SpecialtyCode
                WHERE DoctorID = '{selectedDoctorID}';
                """;
            string[] row = Database.Query(query)[0];

            if (string.IsNullOrEmpty(row[0])) return;
            textBox_DoctorID.Text = row[0];
            textBox_DoctorName.Text = row[1];
            textBox_Specialization.Text = row[2];
        }

        private void LoadDoctorScheduleList()
        {
            if (string.IsNullOrEmpty(selectedDoctorID))
            {
                dataGridView_DoctorSchedules.Rows.Clear();
                return;
            }

            string query = $"""
                SELECT
                    ScheduleID, Weekday,
                	    FORMAT(CAST(StartTime AS DateTime), 'hh:mm tt') + ' - ' +
                	    FORMAT(CAST(EndTime AS DateTime), 'hh:mm tt') AS Time,
                    Cutoff
                FROM DoctorSchedule
                WHERE DoctorID = {selectedDoctorID}
                ORDER BY 
                    CASE Weekday
                        WHEN 'MON' THEN 1 WHEN 'TUE' THEN 2
                        WHEN 'WED' THEN 3 WHEN 'THU' THEN 4
                        WHEN 'FRI' THEN 5 WHEN 'SAT' THEN 6
                        WHEN 'SUN' THEN 7 ELSE 8
                    END,
                    StartTime
                """;
            doctorScheduleTable = Database.Query(query);

            dataGridView_DoctorSchedules.Rows.Clear();
            if (string.IsNullOrEmpty(doctorScheduleTable[0][0])) return;
            for (int i = 0; i < doctorScheduleTable.Count; i++)
            {
                dataGridView_DoctorSchedules.Rows.Add(doctorScheduleTable[i].Skip(1).ToArray());
                dataGridView_DoctorSchedules.Rows[i].Cells[0].Value = GetFullWeekdayName(doctorScheduleTable[i][1]);
            }
        }
        
        private void LoadScheduleInfo()
        {
            if (string.IsNullOrEmpty(selectedDoctorID) || string.IsNullOrEmpty(selectedScheduleID))
            {
                return;
            }

            string query = $"""
                SELECT Weekday,
                    DATEPART(HOUR, StartTime), DATEPART(MINUTE, StartTime),
                    DATEPART(HOUR, EndTime), DATEPART(MINUTE, EndTime),
                Cutoff
                FROM DoctorSchedule
                WHERE ScheduleID = {selectedScheduleID}
                """;
            string[] table = Database.Query(query)[0];

            int startHour = int.Parse(table[1]);
            int endHour = int.Parse(table[3]);

            string startAmPm = startHour < 12 ? "AM" : "PM";
            string endAmPm = endHour < 12 ? "AM" : "PM";

            startHour += startHour > 12 ? -12 : startHour == 0 ? 12 : 0;
            endHour += endHour > 12 ? -12 : endHour == 0 ? 12 : 0;

            comboBox_Weekday.Text = table[0];

            numUpDown_StartHour.Value = startHour;
            numUpDown_StartMin.Value = int.Parse(table[2]);
            button_StartAmPm.Text = startAmPm;

            numUpDown_EndHour.Value = endHour;
            numUpDown_EndMin.Value = int.Parse(table[4]);
            button_EndAmPm.Text = endAmPm;

            numericUpDown_Cutoff.Value = int.Parse(table[5]);
        }

        private string GetFullWeekdayName(string day)
        {
            return day switch
            {
                "MON" => "Monday",
                "TUE" => "Tuesday",
                "WED" => "Wednesday",
                "THU" => "Thursday",
                "FRI" => "Friday",
                "SAT" => "Saturday",
                "SUN" => "Sunday",
                _ => "None"
            };
        }



        // EVENTS
        private void ManageDoctorSchedulePage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                selectedDoctorID = string.Empty;
                selectedScheduleID = string.Empty;

                textBox_DoctorID.Text = string.Empty;
                textBox_DoctorName.Text = string.Empty;
                textBox_Specialization.Text = string.Empty;

                comboBox_Weekday.SelectedIndex = 0;

                numUpDown_StartHour.Value = 8;
                numUpDown_StartMin.Value = 0;
                numUpDown_EndHour.Value = 10;
                numUpDown_EndMin.Value = 0;
                numericUpDown_Cutoff.Value = 10;

                button_StartAmPm.Text = "AM";
                button_EndAmPm.Text = "AM";


                if (Program.AccountMode == AccountMode.Doctor)
                {
                    string query = $"""
                        SELECT DoctorID
                        FROM DoctorAccounts
                        WHERE Username = '{Program.LoggedUsername}'
                        """;
                    string accountDoctorID = Database.Query(query)[0][0];
                    selectedDoctorID = accountDoctorID;
                    LoadDoctorInformation();

                    button_SelectDoctor.Enabled = false;
                }
                else
                {
                    button_SelectDoctor.Enabled = true;
                }



                IdleSchedule();
                LoadDoctorScheduleList();
            }
        }

        private void button_SelectDoctor_Click(object sender, EventArgs e)
        {
            SearchDoctorForm searchDoctorForm = new SearchDoctorForm();
            searchDoctorForm.ShowDialog();

            selectedDoctorID = searchDoctorForm.DoctorID;
            selectedScheduleID = string.Empty;

            if (!string.IsNullOrEmpty(searchDoctorForm.DoctorID))
            {
                LoadDoctorInformation();
                LoadDoctorScheduleList();

                UpdateButtonState();
            }
        }

        private void dataGridView_DoctorSchedules_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0 && inputDetailsState == InputDetailsState.Idle)
            {
                selectedScheduleID = doctorScheduleTable[e.RowIndex][0];
                LoadScheduleInfo();
                UpdateButtonState();
            }
        }

        private void button_NewAddUpdate_Click(object sender, EventArgs e)
        {
            if (inputDetailsState == InputDetailsState.Idle)
            {
                NewSchedule();
            }
            else if (inputDetailsState == InputDetailsState.Add)
            {
                // CREATE NEW DOCTOR SCHEDULE TO DATABASE
                string scheduleID = GetAvailableScheduleID().ToString();
                string weekday = comboBox_Weekday.Text;
                string startTime = $"{numUpDown_StartHour.Value}:{numUpDown_StartMin.Value} {button_StartAmPm.Text}";
                string endTime = $"{numUpDown_EndHour.Value}:{numUpDown_EndMin.Value} {button_EndAmPm.Text}";
                string cutoff = numericUpDown_Cutoff.Value.ToString();

                startTime = DateTime.Parse(startTime).ToString("HH:mm:ss");
                endTime = DateTime.Parse(endTime).ToString("HH:mm:ss");

                string query = $"""
                    INSERT INTO DoctorSchedule VALUES
                        ('{scheduleID}', '{selectedDoctorID}', '{weekday}',
                        '{startTime}', '{endTime}', {cutoff})
                    """;
                Database.Query(query);

                MessageBox.Show("New schedule day added!", "Add Schedule Day Successful");

                LoadDoctorScheduleList();
                IdleSchedule();
            }
            else if (inputDetailsState == InputDetailsState.Edit)
            {
                // UPDATE CHANGES TO DOCTOR SCHEDULE TO DATABASE
                string weekday = comboBox_Weekday.Text;
                string startTime = $"{numUpDown_StartHour.Value}:{numUpDown_StartMin.Value} {button_StartAmPm.Text}";
                string endTime = $"{numUpDown_EndHour.Value}:{numUpDown_EndMin.Value} {button_EndAmPm.Text}";
                string cutoff = numericUpDown_Cutoff.Value.ToString();

                startTime = DateTime.Parse(startTime).ToString("HH:mm:ss");
                endTime = DateTime.Parse(endTime).ToString("HH:mm:ss");

                string query = $"""
                    UPDATE DoctorSchedule SET
                        Weekday = '{weekday}',
                        StartTime = '{startTime}',  
                        EndTime = '{endTime}',
                        Cutoff = {cutoff}
                    WHERE ScheduleID = '{selectedScheduleID}'
                    """;
                Database.Query(query);

                MessageBox.Show("Schedule day updated!", "Update Schedule Day Successful");

                LoadDoctorScheduleList();
                IdleSchedule();
            }
        }

        private void button_EditDisc_Click(object sender, EventArgs e)
        {
            if (inputDetailsState == InputDetailsState.Idle)
            {
                if (doctorScheduleTable == null) return;
                if (doctorScheduleTable[0][0] == string.Empty) return;

                EditSchedule();
            }
            else if (inputDetailsState == InputDetailsState.Add)
            {
                // DISCARD NEW SCHEDULE
                LoadDoctorScheduleList();
                IdleSchedule();
            }
            else if (inputDetailsState == InputDetailsState.Edit)
            {
                // DO NOTHING
                LoadDoctorScheduleList();
                IdleSchedule();
            }
        }

        private void button_Delete_Click(object sender, EventArgs e)
        {
            if (doctorScheduleTable == null) return;
            if (doctorScheduleTable[0][0] == string.Empty) return;

            // ASK CONFIRMATION
            if (MessageBox.Show("Do you want to delete this scheduled day?", "Delete Schedule Day",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // DELETE SCHEDULE DAY FROM DATABASE
                string query = $"""
                    DELETE FROM DoctorSchedule WHERE ScheduleID = '{selectedScheduleID}'
                    """;
                Database.Query(query);

                LoadDoctorScheduleList();
                IdleSchedule();
            }
        }

        private void button_StartAmPm_Click(object sender, EventArgs e)
        {
            button_StartAmPm.Text = button_StartAmPm.Text.Equals("PM") ? "AM" : "PM";
        }

        private void button_EndAmPm_Click(object sender, EventArgs e)
        {
            button_EndAmPm.Text = button_EndAmPm.Text.Equals("PM") ? "AM" : "PM";
        }



    }
}
