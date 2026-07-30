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
using static System.Net.Mime.MediaTypeNames;

namespace PatientBillingSystem.Pages
{
    public partial class NotificationsPage : UserControl
    {
        List<string[]> notificationsTable;
        int pageNumber = 1;
        int totalPages = 0;


        public NotificationsPage()
        {
            InitializeComponent();
        }


        // INFORMATION
        private void LoadNotificationsList()
        {
            int pageSize = 25;
            string query = $"""
                SELECT
                    NotificationID, Title, Description,
                    FORMAT(DateTime, 'MMMM dd, yyyy - hh:mm tt') AS DateTime,
                    IsRead, Action
                FROM Notifications
                WHERE Username = '{Program.LoggedUsername}' AND IsDeleted = 0
                ORDER BY DateTime DESC
                OFFSET({pageNumber} - 1) * {pageSize} ROWS
                FETCH NEXT {pageSize} ROWS ONLY;
                """;
            notificationsTable = Database.Query(query);
            

            dataGridView_Notifications.Rows.Clear();
            if (string.IsNullOrEmpty(notificationsTable[0][0])) return;
            for (int i = 0; i < notificationsTable.Count; i++)
            {
                List<object> row = new List<object>
                {
                    false, notificationsTable[i][1], notificationsTable[i][2],
                    notificationsTable[i][3], notificationsTable[i][4] == "True"
                };
                dataGridView_Notifications.Rows.Add(row.ToArray());
            }
            dataGridView_Notifications.ClearSelection();


            // Enable/disable prev/next buttons
            string countQuery = $"""
                SELECT CEILING(COUNT(*) * 1.0 / {pageSize}) AS TotalPages
                FROM Notifications
                WHERE Username = '{Program.LoggedUsername}' AND IsDeleted = 0
                """;
            totalPages = int.Parse(Database.Query(countQuery)[0][0]);

            button_Prev.Enabled = pageNumber > 1;
            button_Next.Enabled = pageNumber < totalPages;
        }

        private List<string> GetSelectedNotificationIDs()
        {
            List<string> selectedNotificationIDs = new();
            if (notificationsTable == null || dataGridView_Notifications.Rows.Count == 0) return selectedNotificationIDs;
            for (int i = 0; i < notificationsTable.Count; i++)
            {
                bool isSelected = (bool)dataGridView_Notifications.Rows[i].Cells[0].Value;
                if (isSelected)
                {
                    selectedNotificationIDs.Add(notificationsTable[i][0]);
                }
            }
            return selectedNotificationIDs;
        }

        private void SetNotificationToRead(string notificationID, bool isRead)
        {
            string query = $"""
                UPDATE Notifications
                SET IsRead = {(isRead ? 1 : 0)}
                WHERE NotificationID = {notificationID}
                """;
            Database.Query(query);
        }

        private void SetNotificationToDeleted(string notificationID)
        {
            string query = $"""
                UPDATE Notifications
                SET IsDeleted = 1
                WHERE NotificationID = {notificationID}
                """;
            Database.Query(query);
        }



        // EVENTS
        private void NotificationsPage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible == true)
            {
                LoadNotificationsList();
            }
        }


        private void button_MarkAsRead_Click(object sender, EventArgs e)
        {
            // get selected Notifications
            List<string> selectedNotificationIDs = GetSelectedNotificationIDs();

            // check if there are selected Notifications
            if (selectedNotificationIDs.Count <= 0)
            {
                MessageBox.Show("There are no selected notifications.", "Mark As Read Failed", MessageBoxButtons.OK);
                return;
            }

            foreach (string notificationID in selectedNotificationIDs)
            {
                SetNotificationToRead(notificationID, true);
            }

            LoadNotificationsList();
        }

        private void button_Delete_Click(object sender, EventArgs e)
        {
            // get selected Notifications
            List<string> selectedNotificationIDs = GetSelectedNotificationIDs();

            // check if there are selected Notifications
            if (selectedNotificationIDs.Count <= 0)
            {
                MessageBox.Show("There are no selected notifications.", "Delete Failed", MessageBoxButtons.OK);
                return;
            }

            DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete these notifications?",
                "Delete Notifications", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.No) return;

            foreach (string notificationID in selectedNotificationIDs)
            {
                SetNotificationToDeleted(notificationID);
            }

            LoadNotificationsList();
        }


        private void button_Prev_Click(object sender, EventArgs e)
        {
            if (pageNumber <= 1) return;
            pageNumber--;
            LoadNotificationsList();
        }

        private void button_Next_Click(object sender, EventArgs e)
        {
            if (pageNumber >= totalPages) return;
            pageNumber++;
            LoadNotificationsList();
        }


        private void dataGridView_Notifications_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string notificationID = notificationsTable[e.RowIndex][0].ToString();

            if (e.ColumnIndex == 0) // Clicked checkbox for Mark As Read / Delete
            {
                Console.WriteLine("Clicked the checkbox column");
                return;
            }
            else if (e.ColumnIndex == 4) // Clicked checkbox in Mark as Read? column
            {
                return;
            }


            ViewNotificationForm form = new ViewNotificationForm(notificationID);
            form.ShowDialog();

            SetNotificationToRead(notificationID, true);
            LoadNotificationsList();

            string action = form.NotificationAction;
            if (action == "OPEN_PATIENT_APPOINTMENTS")
            {
                string query = $"""
                    SELECT PatientID
                    FROM PatientAccounts
                    WHERE Username = '{Program.LoggedUsername}'
                    """;
                string patientID = Database.Query(query)[0][0];

                (HomeForm.Instance.Pages[Page.InfoPatientPage] as InfoPatientPage).PatientID = patientID;
                HomeForm.Instance.ViewPage(Page.InfoPatientPage);
            }
            else if (action == "OPEN_PENDING_APPOINTMENTS")
            {
                // Query for getting doctorID
                string query = $"""
                    SELECT DoctorID
                    FROM DoctorAccounts
                    WHERE Username = '{Program.LoggedUsername}'
                    """;
                // Open ManageAppointmentsPage page
                HomeForm.Instance.ViewPage(Page.ManageAppointmentsPage);
            }

            HomeForm.Instance.RefreshNotificationCount();
        }

        private void dataGridView_Notifications_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 4) // Clicked checkbox in Mark as Read? column
            {
                Console.WriteLine("clicked the mark as read column");

                notificationsTable[e.RowIndex][4] = (!bool.Parse(notificationsTable[e.RowIndex][4])).ToString();
                bool isSelected = bool.Parse(notificationsTable[e.RowIndex][4]);

                string notificationID = notificationsTable[e.RowIndex][0].ToString();
                SetNotificationToRead(notificationID, isSelected);

                HomeForm.Instance.RefreshNotificationCount();
            }
        }



    }
}
