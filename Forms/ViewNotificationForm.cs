using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PatientBillingSystem.Forms
{
    public partial class ViewNotificationForm : Form
    {
        public string NotificationAction { get; private set; }
        private string notificationID;
        private string[] notificationRow;

        public ViewNotificationForm()
        {
            InitializeComponent();
        }

        public ViewNotificationForm(string notificationID)
        {
            InitializeComponent();
            
            this.notificationID = notificationID;
        }


        // INFORMATION
        private void LoadNotificationDetails()
        {
            string query = $"""
                SELECT
                    NotificationID, Title, Description,
                	FORMAT(DateTime, 'MMMM dd, yyyy hh:mm tt'),
                	Action
                FROM Notifications
                WHERE NotificationID = {notificationID}
                """;
            notificationRow = Database.Query(query)[0];

            textBox_Title.Text = notificationRow[1];
            textBox_Desc.Text = notificationRow[2];
            textBox_DateTime.Text = notificationRow[3];

            if (notificationRow[4] == "OPEN_PATIENT_APPOINTMENTS")
            {
                button_Open.Text = "View Schedule";
            }
            else if (notificationRow[4] == "OPEN_PENDING_APPOINTMENTS")
            {
                button_Open.Text = "View Pending Appointments";
            }
        }



        // EVENT
        private void ViewNotificationForm_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                LoadNotificationDetails();
            }
        }

        private void button_Open_Click(object sender, EventArgs e)
        {
            NotificationAction = notificationRow[4];
            this.Close();
        }
    }
}
 