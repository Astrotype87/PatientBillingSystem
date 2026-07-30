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
    public partial class ManageAppointmentsPage : UserControl
    {
        private string selectedDoctorID;
        private List<string[]> pendingAppointmentsTable;
        private List<string[]> scheduleTable;
        private List<string[]> approvedAppointmentsTable;
        private List<string[]> toCompleteAppointmentsTable;
        private string editingAppointmentID;
        private bool isEditingScheduledAppointment;

        private DateTime selectedDateWeek;
        Dictionary<string, string> dayMapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "MON", "Monday" }, { "TUE", "Tuesday" }, { "WED", "Wednesday" }, { "THU", "Thursday" },
            { "FRI", "Friday" }, { "SAT", "Saturday" }, { "SUN", "Sunday" }
        };


        public ManageAppointmentsPage()
        {
            InitializeComponent();
        }




        // INFORMATION
        private void LoadDoctorInformation()
        {
            string query = $"""
                SELECT DoctorID,
                    LastName + ', ' + FirstName + ' ' + CASE WHEN MiddleName IN (NULL, '') THEN ''
                    ELSE UPPER(SUBSTRING(MiddleName, 1, 1)) + '.' END AS FullName,
                    (
                        SELECT TOP 1 SpecialtyName
                        FROM Specialties
                        WHERE SpecialtyCode = Doctors.SpecialtyCode
                    ) AS Specialization
                FROM Doctors WHERE DoctorID = '{selectedDoctorID}';
                """;
            string[] row = Database.Query(query)[0];

            if (string.IsNullOrEmpty(row[0])) return;
            textBox_DoctorID.Text = row[0];
            textBox_DoctorName.Text = row[1];
            textBox_Specialization.Text = row[2];
        }

        private void LoadPendingAppointmentsList()
        {
            string query = $"""
                SELECT
                   	AppointmentID,
                   	p.LastName + ', ' + p.FirstName + ' ' + CASE WHEN p.MiddleName IN (NULL, '') THEN ''
                        ELSE UPPER(SUBSTRING(p.MiddleName, 1, 1)) + '.' END AS PatientName,
                   	Reason
                FROM Appointments a
                	JOIN Patients p ON a.PatientID = p.PatientID
                WHERE
                    SpecialtyCode = (
                   	    SELECT TOP 1 SpecialtyCode
                   	    FROM Doctors WHERE DoctorID = {selectedDoctorID})
                   	AND Status = 'Pending'
                """;
            pendingAppointmentsTable = Database.Query(query);

            dataGridView_PendingAppointments.Rows.Clear();
            if (string.IsNullOrEmpty(pendingAppointmentsTable[0][0])) return;
            for (int i = 0; i < pendingAppointmentsTable.Count; i++)
            {
                List<object> row = new List<object> { false };
                row.AddRange(pendingAppointmentsTable[i].Skip(1));
                dataGridView_PendingAppointments.Rows.Add(row.ToArray());
            }
            dataGridView_PendingAppointments.ClearSelection();
        }

        private void LoadScheduleList()
        {
            string scheduleQuery = $"""
                SELECT *
                FROM DoctorSchedule
                WHERE DoctorID = 1
                """;
            List<string[]> doctorSchedules = Database.Query(scheduleQuery);

            scheduleTable = new List<string[]>();
            foreach (var schedule in doctorSchedules)
            {
                int addedDays = schedule[2] switch
                {
                    "SUN" => 0, "MON" => 1,
                    "TUE" => 2, "WED" => 3,
                    "THU" => 4, "FRI" => 5,
                    "SAT" => 6,
                };

                string day = dayMapping[schedule[2]];
                string date = selectedDateWeek.AddDays(addedDays).ToString("MMMM/dd/yyyy");
                string startTime = schedule[3];
                string endTime = schedule[4];
                string cutoff = schedule[5];

                string appointmentCountQuery = $"""
                    SELECT COUNT(*)
                    FROM Appointments
                    WHERE Date = '{selectedDateWeek.AddDays(addedDays).ToString("yyyy/MM/dd")}'
                        AND Time = '{schedule[3]}'
                        AND DoctorID = {selectedDoctorID}
                    """;
                string appointments = Database.Query(appointmentCountQuery)[0][0];

                scheduleTable.Add(new string[] { date, startTime, endTime, cutoff, appointments });
            }

            dataGridView_Schedule.Rows.Clear();
            if (string.IsNullOrEmpty(scheduleTable[0][0])) return;
            for (int i = 0; i < scheduleTable.Count; i++)
            {
                scheduleTable[i][0] = DateTime.Parse(scheduleTable[i][0]).ToString("ddd, MMM dd, yyyy");
                scheduleTable[i][1] = DateTime.Parse(scheduleTable[i][1]).ToString("hh:mm tt");
                scheduleTable[i][2] = DateTime.Parse(scheduleTable[i][2]).ToString("hh:mm tt");
                dataGridView_Schedule.Rows.Add(scheduleTable[i].ToArray());
            }
            dataGridView_Schedule.ClearSelection();

            // UPDATE DATE RANGE TEXTBOX
            string dateRange = $"{selectedDateWeek:MMMM dd, yyyy} - {selectedDateWeek.AddDays(6):MMMM dd, yyyy}";
            textBox_DateRange.Text = dateRange;
        }

        private void LoadApprovedAppointmentsList(string date, string time)
        {
            string query = $"""
                SELECT
                	AppointmentID,
                    QueueNumber,
                	p.LastName + ', ' + p.FirstName + ' ' + CASE WHEN p.MiddleName IN (NULL, '') THEN ''
                        ELSE UPPER(SUBSTRING(p.MiddleName, 1, 1)) + '.' END AS PatientName,
                	Reason
                FROM Appointments a
                   	JOIN Patients p ON a.PatientID = p.PatientID
                WHERE
                	DoctorID = '{selectedDoctorID}'
                	AND Status = 'Approved'
                    AND Date = '{date}'
                    AND Time = '{time}'
                """;

            approvedAppointmentsTable = Database.Query(query);

            dataGridView_ApprovedAppointments.Rows.Clear();
            if (string.IsNullOrEmpty(approvedAppointmentsTable[0][0])) return;
            for (int i = 0; i < approvedAppointmentsTable.Count; i++)
            {
                dataGridView_ApprovedAppointments.Rows.Add(approvedAppointmentsTable[i].Skip(1).ToArray());
            }
            dataGridView_ApprovedAppointments.ClearSelection();
        }

        /*private void LoadToCompleteAppointmentsList()
        {
            string query = $"""
                SELECT
                	AppointmentID,
                	p.LastName + ', ' + p.FirstName + ' ' + CASE WHEN p.MiddleName IN (NULL, '') THEN ''
                        ELSE UPPER(SUBSTRING(p.MiddleName, 1, 1)) + '.' END AS PatientName,
                	Date, Time, Reason
                FROM Appointments a
                   	JOIN Patients p ON a.PatientID = p.PatientID
                WHERE
                	DoctorID = '{selectedDoctorID}'
                	AND Status = 'Approved'
                """;

            toCompleteAppointmentsTable = Database.Query(query);

            dataGridView_CompleteAppointments.Rows.Clear();
            if (string.IsNullOrEmpty(toCompleteAppointmentsTable[0][0])) return;
            for (int i = 0; i < toCompleteAppointmentsTable.Count; i++)
            {
                toCompleteAppointmentsTable[i][2] = DateTime.Parse(toCompleteAppointmentsTable[i][2]).ToString("MM/dd/yyyy");
                toCompleteAppointmentsTable[i][3] = DateTime.Parse(toCompleteAppointmentsTable[i][3]).ToString("hh:mm tt");
                dataGridView_CompleteAppointments.Rows.Add(toCompleteAppointmentsTable[i].Skip(1).ToArray());
            }
            dataGridView_CompleteAppointments.ClearSelection();
        }*/

        private void ReloadCurrentTab()
        {
            if (tabControl_Approved.SelectedTab == tabPage_Pending)
            {
                LoadPendingAppointmentsList();
            }
            else if (tabControl_Approved.SelectedTab == tabPage_Schedule)
            {
                LoadScheduleList();
            }
            /*else if (tabControl_Approved.SelectedTab == tabPage_Complete)
            {
                LoadToCompleteAppointmentsList();
            }*/
        }


        // APPROVE APPOINTMENT
        private void ApproveAppointment(string appointmentID)
        {
            string doctorID = selectedDoctorID;
            string scheduledDate = "";
            string scheduledTime = "";
            int queueNumber = 1;

            // Start searching for available slots from today's date
            DateTime currentDate = DateTime.Today;

            Debug.WriteLine("Stated Searching for Available Schedule...");

            while (true)
            {
                bool isSlotFound = false;

                // Get current weekday name ("Mon", "Tue")
                string weekday = currentDate.DayOfWeek.ToString().Substring(0, 3);

                // Query to retrieve the doctor's schedules for the current weekday
                string scheduleQuery = $"""
                    SELECT *
                    FROM DoctorSchedule
                    WHERE DoctorID = {doctorID} AND Weekday = '{weekday}'
                    ORDER BY StartTime ASC
                    """;
                List<string[]> weekdaySchedules = Database.Query(scheduleQuery);

                // If no schedule exists for the current weekday, move to the next day
                if (string.IsNullOrEmpty(weekdaySchedules[0][0]))
                {
                    currentDate = currentDate.AddDays(1);
                    continue;
                }

                // Iterate through each schedule slot for the current weekday
                foreach (string[] schedule in weekdaySchedules)
                {
                    // Query to count existing appointments for the current schedule slot
                    string weekdayStartTime = schedule[3];
                    string appointmentsCountQuery = $"""
                        SELECT COUNT(*)
                        FROM Appointments
                        WHERE DoctorID = {doctorID}
                            AND SUBSTRING(DATENAME(WEEKDAY, Date), 1, 3) = '{weekday}'
                            AND Time = '{weekdayStartTime}'
                        """;
                    int appointmentCount = int.Parse(Database.Query(appointmentsCountQuery)[0][0]);

                    // If there's room in this slot, select it and break out of the loop
                    // else, look for next time
                    int weekdayCutoff = int.Parse(schedule[5]);
                    if (weekdayCutoff > appointmentCount)
                    {
                        scheduledDate = currentDate.ToString("yyyy/MM/dd");
                        scheduledTime = schedule[3];

                        isSlotFound = true;
                        break;
                    }
                }

                // Exit the loop if an available slot is found; otherwise, check the next day
                if (isSlotFound)
                    break;
                else
                    currentDate = currentDate.AddDays(1);
            }

            // number of appointments in elected date and time
            string queryCount = $"""
                SELECT COUNT(*) FROM Appointments
                WHERE Date = '{scheduledDate}' AND Time = '{scheduledTime}'
                """;
            int count = int.Parse(Database.Query(queryCount)[0][0]);
            queueNumber += count;


            // Log the selected date and time
            Console.WriteLine("The available date and time is " + scheduledDate + " " + scheduledTime);

            // Update current appointment, add details
            string updateAppointmentQuery = $"""
                UPDATE Appointments SET
                    Status = 'Approved',
                    DoctorID = {doctorID},
                    Date = '{scheduledDate}',
                    Time = '{scheduledTime}',
                    QueueNumber = {queueNumber}
                WHERE AppointmentID = {appointmentID}
                """;
            Database.Query(updateAppointmentQuery);

            CreateNotificationToPatient(appointmentID);
        }

        private int GetAvailableNotificationID()
        {
            int notificationID = 1;
            while (Database.Query($"SELECT NotificationID FROM Notifications WHERE NotificationID = '{notificationID}'")[0][0] != string.Empty)
                notificationID++;
            return notificationID;
        }

        private void CreateNotificationToPatient(string appointmentID)
        {
            // Get appointment details
            string appointmentQuery = $"""
                SELECT
                    PatientID,
                    'Dr. ' + d.LastName + ', ' + d.FirstName + ' ' +
                        CASE WHEN d.MiddleName IN (NULL, '') THEN ''
                        ELSE UPPER(SUBSTRING(d.MiddleName, 1, 1)) + '.' END AS FullName,
                    FORMAT(CAST(Date AS DATETIME) + CAST(Time AS DATETIME), 'MMMM dd, yyyy - hh:mm tt')
                FROM Appointments a
                    JOIN Doctors d ON d.DoctorID = a.DoctorID
                WHERE
                    AppointmentID = '{appointmentID}'
                """;
            string[] appointmentInfo = Database.Query(appointmentQuery)[0];

            string patientID = appointmentInfo[0];
            string doctorName = appointmentInfo[1];
            string appointmentDateTime = appointmentInfo[2];


            // Get patient username
            string patientAccountQuery = $"""
                SELECT pa.Username
                FROM PatientAccounts pa
                	INNER JOIN Patients p ON pa.PatientID = p.PatientID
                WHERE p.PatientID = '{patientID}'
                """;
            string patientUsername = Database.Query(patientAccountQuery)[0][0];
            if (string.IsNullOrEmpty(patientUsername)) return;


            // Create notification for the username
            int notificationID = GetAvailableNotificationID();
            string username = patientUsername;
            string title = "Appointment Approved";
            string description = $"""
                Your appointment is approved by {doctorName}.
                The date and time of appointment is at {appointmentDateTime}.
                """;
            string dateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string action = "OPEN_PATIENT_APPOINTMENTS";

            string query = $"""
                INSERT INTO Notifications
                VALUES ({notificationID}, '{username}', '{title}', '{description}',
                    '{dateTime}', 0, '{action}', 0)
                """;
            Database.Query(query);
        }



        // EVENTS
        private void ManageAppointmentsPage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                textBox_DoctorID.Text = string.Empty;
                textBox_DoctorName.Text = string.Empty;
                textBox_Specialization.Text = string.Empty;
                dataGridView_PendingAppointments.Rows.Clear();
                dataGridView_ApprovedAppointments.Rows.Clear();

                selectedDateWeek = DateTime.Today.AddDays(-((int)DateTime.Today.DayOfWeek));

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

                ReloadCurrentTab();
            }
        }

        private void button_SelectDoctor_Click(object sender, EventArgs e)
        {
            SearchDoctorForm searchDoctorForm = new SearchDoctorForm();
            searchDoctorForm.ShowDialog();

            selectedDoctorID = searchDoctorForm.DoctorID;

            if (!string.IsNullOrEmpty(searchDoctorForm.DoctorID))
            {
                LoadDoctorInformation();
                ReloadCurrentTab();
            }
        }

        private void button_Confirm_Click(object sender, EventArgs e)
        {
            HomeForm.Instance.BackPage();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ReloadCurrentTab();
        }


        // PENDING TAB EVENTS
        private void button_ApproveAppointment_Click(object sender, EventArgs e)
        {
            // get selected appointments
            List<string> selectedAppointmentIDs = new();
            if (pendingAppointmentsTable == null || dataGridView_PendingAppointments.Rows.Count == 0) return;
            for (int i = 0; i < pendingAppointmentsTable.Count; i++)
            {
                bool isSelected = (bool)dataGridView_PendingAppointments.Rows[i].Cells[0].Value;
                if (isSelected)
                {
                    selectedAppointmentIDs.Add(pendingAppointmentsTable[i][0]);
                }
            }

            // check if there are selected appointments
            if (selectedAppointmentIDs.Count <= 0)
            {
                MessageBox.Show("There are no selected appointments.", "Approve Appointments Failed", MessageBoxButtons.OK);
                return;
            }

            // check if doctor has any schedule
            string query = $"""
                SELECT COUNT(*)
                FROM DoctorSchedule
                WHERE DoctorID = {selectedDoctorID}
                """;
            int count = int.Parse(Database.Query(query)[0][0]);
            if (count == 0)
            {
                Console.WriteLine("You (doctor) don't have a given schedule set.");
                return;
            }

            // set status to Scheduled and assig doctor, date time, and queue number
            foreach (string appointmentID in selectedAppointmentIDs)
            {
                ApproveAppointment(appointmentID);
            }

            // show message box that the selected appointments are scheduled
            MessageBox.Show("The selected appointments has been approved for schedule.", "Appointments Approved", MessageBoxButtons.OK);

            // refresh appointments list
            ReloadCurrentTab();
        }

        private void button_CancelAppointment_Click(object sender, EventArgs e)
        {
            // get selected appointments
            List<string> selectedAppointmentIDs = new();
            if (pendingAppointmentsTable == null || dataGridView_PendingAppointments.Rows.Count == 0) return;
            for (int i = 0; i < pendingAppointmentsTable.Count; i++)
            {
                bool isSelected = (bool)dataGridView_PendingAppointments.Rows[i].Cells[0].Value;
                if (isSelected)
                {
                    selectedAppointmentIDs.Add(pendingAppointmentsTable[i][0]);
                }
            }

            // set their status to Cancelled
            if (selectedAppointmentIDs.Count <= 0)
            {
                MessageBox.Show("There are no selected appointments.", "Cancel Appointments Failed", MessageBoxButtons.OK);
                return;
            }

            foreach (string appointmentID in selectedAppointmentIDs)
            {
                string query = $"""
                    UPDATE Appointments
                    SET Status = 'Cancelled'
                    WHERE AppointmentID = {appointmentID}
                    """;
                Database.Query(query);
            }

            // show message box that the selected appointments are cancelled
            MessageBox.Show("The selected appointments has been cancelled.", "Appointments Cancelled", MessageBoxButtons.OK);

            // refresh appointments list
            ReloadCurrentTab();
        }


        // APPROVED TAB EVENTS
        private void button_LastWeek_Click(object sender, EventArgs e)
        {
            selectedDateWeek = selectedDateWeek.AddDays(-7);
            LoadScheduleList();
            dataGridView_ApprovedAppointments.Rows.Clear();
            dataGridView_ApprovedAppointments.ClearSelection();
        }

        private void button_ThisWeek_Click(object sender, EventArgs e)
        {
            selectedDateWeek = DateTime.Today.AddDays(-((int)DateTime.Today.DayOfWeek));
            LoadScheduleList();
            dataGridView_ApprovedAppointments.Rows.Clear();
            dataGridView_ApprovedAppointments.ClearSelection();
        }

        private void button_NextWeek_Click(object sender, EventArgs e)
        {
            selectedDateWeek = selectedDateWeek.AddDays(7);
            LoadScheduleList();
            dataGridView_ApprovedAppointments.Rows.Clear();
            dataGridView_ApprovedAppointments.ClearSelection();
        }

        private void dataGridView_Schedule_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string date = DateTime.Parse(scheduleTable[e.RowIndex][0]).ToString("yyyy/MM/dd");
            string time = DateTime.Parse(scheduleTable[e.RowIndex][1]).ToString("HH:mm:ss");

            LoadApprovedAppointmentsList(date, time);
        }

        /*
        // COMPLETE TAB EVENTS
        private void button_CompleteAppointment_Click(object sender, EventArgs e)
        {
            if (dataGridView_CompleteAppointments.SelectedRows.Count == 0) return;
            int selectedRowIndex = dataGridView_CompleteAppointments.SelectedRows[0].Index;
            if (selectedRowIndex < 0)
            {
                MessageBox.Show("There is no selected appointment.", "Complete Appointment Failed");
                return;
            }
            string appointmentID = toCompleteAppointmentsTable[selectedRowIndex][0];

            string query = $"""
                UPDATE Appointments
                SET Status = 'Completed'
                WHERE AppointmentID = {appointmentID}
                """;
            Database.Query(query);

            MessageBox.Show("The appointment has been completed!", "Complete Appointment Successful");

            ReloadCurrentTab();
        }

        private void button_CancelAppointment2_Click(object sender, EventArgs e)
        {
            if (dataGridView_CompleteAppointments.SelectedRows.Count == 0) return;
            int selectedRowIndex = dataGridView_CompleteAppointments.SelectedRows[0].Index;
            if (selectedRowIndex < 0)
            {
                MessageBox.Show("There is no selected appointment.", "Cancel Appointment Failed");
                return;
            }
            string appointmentID = toCompleteAppointmentsTable[selectedRowIndex][0];

            string query = $"""
                UPDATE Appointments
                SET Status = 'Cancelled'
                WHERE AppointmentID = {appointmentID}
                """;
            Database.Query(query);

            MessageBox.Show("The appointment has been cancelled!", "Cancel Appointment Successful");

            ReloadCurrentTab();
        }
        */

    }
}
