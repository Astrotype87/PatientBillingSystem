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
    public partial class SetBillingPage : UserControl
    {
        private string billedText = "BILLED";
        private string unbilledText = "UNBILLED";

        public SetBillingPage()
        {
            InitializeComponent();
            comboBox_SearchBillStatus.SelectedIndex = 0;
        }

        // INFORMATION
        private void LoadRegistrationsList()
        {
            string name = textBox_SearchName.Text;
            char billStatus = comboBox_SearchBillStatus.Text[0];
            bool searchDate = checkBox_Date.Checked;
            string dateFrom = dateTimePicker_From.Value.ToString("yyyy-MM-dd");
            string dateTo = dateTimePicker_To.Value.ToString("yyyy-MM-dd");

            string query = $"""
                SELECT Registrations.RegistrationID,
                    Patients.LastName + ', ' + Patients.FirstName + ' ' + CASE WHEN Patients.MiddleName IN (NULL, '') THEN ''
                        ELSE UPPER(SUBSTRING(MiddleName, 1, 1)) + '.' END AS 'Full Name',
                    CASE
                      	WHEN Patients.Gender = 'M' THEN 'Male'
                        WHEN Patients.Gender = 'F' THEN 'Female'
                        WHEN Patients.Gender = 'I' THEN 'Intersex'
                        WHEN Patients.Gender = 'O' THEN 'Other' END AS Gender,
                    DATEDIFF(MONTH, Patients.DateOfBirth, GETDATE()) / 12 -
                        CASE WHEN MONTH(Patients.DateOfBirth) = MONTH(GETDATE()) AND DAY(Patients.DateOfBirth) > DAY(GETDATE())
                            THEN 1 ELSE 0 END AS Age,
                    CAST(Registrations.DateTime AS date) AS Date,
                    CAST(Registrations.DateTime AS TIME) AS Time,
                    CASE
                        WHEN (EXISTS(SELECT RegistrationID FROM Billings WHERE RegistrationID = Registrations.RegistrationID))
                        THEN '{billedText}' ELSE '{unbilledText}' END AS BillingStatus
                FROM Registrations INNER JOIN Patients ON Registrations.PatientID = Patients.PatientID
                WHERE (Patients.LastName LIKE '%{name}%' OR Patients.FirstName LIKE '%{name}%' OR Patients.MiddleName LIKE '%{name}%')
                    {(searchDate ? $"AND ('{dateFrom}' < Registrations.DateTime AND Registrations.DateTime < '{dateTo} 23:59:59')" : "")}
                    {(billStatus == 'A' ? "" : $"AND {(billStatus == 'B' ? "EXISTS" : "NOT EXISTS")}"
                    + "(SELECT RegistrationID FROM Billings WHERE RegistrationID = Registrations.RegistrationID)")}
                ORDER BY Registrations.DateTime DESC;
                """;

            return; // SKIP
            List<string[]> table = Database.Query(query);

            dataGridView_Registrations.Rows.Clear();
            if (table[0][0] != string.Empty)
            for (int i = 0; i < table.Count; i++)
            {
                table[i][4] = DateTime.Parse(table[i][4]).ToString("MMMM dd, yyyy");
                table[i][5] = DateTime.Parse(table[i][5]).ToString("hh:mm:ss tt");
                dataGridView_Registrations.Rows.Add(table[i]);
                dataGridView_Registrations.Rows[i].Cells[7].Value =
                    table[i][6] == unbilledText ? "CREATE BILLING" : "EDIT BILLING";
                if (table[i][6] == unbilledText)
                    dataGridView_Registrations.Rows[i].Cells[7].Style.BackColor = Color.LightGreen;
            }
        }

        private void OpenInfoBillingPage(int index)
        {
            string billingStatus = dataGridView_Registrations.Rows[index].Cells[6].Value.ToString();
            string registrationID = dataGridView_Registrations.Rows[index].Cells[0].Value.ToString();

            if (billingStatus == unbilledText)
            {
                if (MessageBox.Show("This registration has no billing set." +
                    "\nDo you want to create new billing record for this registration?", "Set Billing To Registration",
                    MessageBoxButtons.YesNo) != DialogResult.Yes) return;

                int newBillingID = GetAvailableBillingID();
                string dateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                string setBillQuery = $"""
                    INSERT INTO Billings VALUES
                        ('{newBillingID}', '{registrationID}', '{dateTime}', 0, 0, 'NOT PAID');
                    """;
                Database.Query(setBillQuery);

                MessageBox.Show("The new billing record has been successfully created!", "New Billing Creation Successful");
            }

            string getBillQuery = $"SELECT BillingID FROM Billings WHERE RegistrationID = '{registrationID}'";
            string billingID = Database.Query(getBillQuery)[0][0];

            (HomeForm.Instance.Pages[Page.InfoBillingPage] as InfoBillingPage)
                .BillingID = billingID;
            HomeForm.Instance.ViewPage(Page.InfoBillingPage);
        }

        private int GetAvailableBillingID()
        {
            int registrationID = 1;
            while (Database.Query($"SELECT BillingID FROM Billings WHERE BillingID = '{registrationID}'")[0][0] != string.Empty)
                registrationID++;
            return registrationID;
        }


        // EVENTS
        private void SetBillingPage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                comboBox_SearchBillStatus.SelectedIndex = 0;
                LoadRegistrationsList();
            }
        }

        private void button_Search_Click(object sender, EventArgs e)
        {
            LoadRegistrationsList();
        }

        private void button_Clear_Click(object sender, EventArgs e)
        {
            textBox_SearchName.Text = string.Empty;
            comboBox_SearchBillStatus.SelectedIndex = 0;
            checkBox_Date.Checked = false;
            LoadRegistrationsList();
        }

        private void checkBox_Date_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox_Date.Checked)
            {
                label3.Enabled = true;
                label4.Enabled = true;
                dateTimePicker_From.Enabled = true;
                dateTimePicker_To.Enabled = true;
            }
            else
            {
                label3.Enabled = false;
                label4.Enabled = false;
                dateTimePicker_From.Enabled = false;
                dateTimePicker_To.Enabled = false;
            }
        }

        private void dataGridView_Registrations_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;
            OpenInfoBillingPage(e.RowIndex);
        }

        private void dataGridView_Registrations_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var senderGrid = (DataGridView)sender;

            if (senderGrid.Columns[e.ColumnIndex] is DataGridViewColumn && e.RowIndex >= 0)
            {
                if (e.ColumnIndex == 7)
                    OpenInfoBillingPage(e.RowIndex);
            }
        }

        private void comboBox_SearchBillStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRegistrationsList();
        }
    }
}
