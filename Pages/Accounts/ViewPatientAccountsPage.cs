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
    public partial class ViewPatientAccountsPage : UserControl
    {
        private List<string[]> patientAccountsTable;
        private string username;
        private int selectedIndex;


        public ViewPatientAccountsPage()
        {
            InitializeComponent();
        }


        // INFORMATION
        private void LoadPatientAccountsList()
        {
            string query = """
                SELECT
                	a.Username,
                	p.PatientID,
                	p.LastName + ', ' + p.FirstName + ' ' + CASE WHEN p.MiddleName IN (NULL, '') THEN ''
                        ELSE UPPER(SUBSTRING(p.MiddleName, 1, 1)) + '.' END AS DoctorName
                FROM Accounts a
                	FULL JOIN PatientAccounts pa ON a.Username = pa.Username
                	LEFT JOIN Patients p ON p.PatientID = pa.PatientID
                WHERE
                	a.AccountMode = 'PAT'
                """;
            patientAccountsTable = Database.Query(query);

            dataGridView_PatientAccounts.Rows.Clear();
            if (patientAccountsTable.Count == 0) return;
            for (int i = 0; i < patientAccountsTable.Count; i++)
            {
                dataGridView_PatientAccounts.Rows.Add(patientAccountsTable[i]);
            }
        }

        private void LoadPatientAccountInfo(int index)
        {
            username = patientAccountsTable[index][0];

            textBox_Username.Text = patientAccountsTable[index][0];
            textBox_PatientID.Text = patientAccountsTable[index][1];
            textBox_PatientName.Text = patientAccountsTable[index][2];

            bool isPatientLinked = string.IsNullOrEmpty(patientAccountsTable[index][1]);
            button_SelectChangePat.Text = isPatientLinked ? "SELECT PATIENT" : "CHANGE PATIENT";
            button_RemovePat.Enabled = !isPatientLinked;
        }


        // EVENTS
        private void ViewPatientAccountsPage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                LoadPatientAccountsList();
                dataGridView_PatientAccounts.ClearSelection();
            }
        }

        private void button_Confirm_Click(object sender, EventArgs e)
        {
            HomeForm.Instance.BackPage();
        }

        private void button_SelectChangePat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(username)) return;

            SearchPatientForm searchPatientForm = new SearchPatientForm();
            searchPatientForm.ShowDialog();
            if (string.IsNullOrEmpty(searchPatientForm.PatientID)) return;
            string patientID = searchPatientForm.PatientID;

            string queryCount = $"""
                SELECT COUNT(*) FROM PatientAccounts WHERE PatientID = {patientID}
                """;
            bool isPatientIDAlreadyUsed = int.Parse(Database.Query(queryCount)[0][0]) >= 1;

            if (isPatientIDAlreadyUsed)
            {
                MessageBox.Show("This patient is already used in other account.", "Select Patient Failed");
                return;
            }

            string query = $"""
                IF EXISTS (SELECT * FROM PatientAccounts WHERE PatientID = {patientID})
                    OR EXISTS (SELECT * FROM PatientAccounts WHERE Username = '{username}')
                	UPDATE PatientAccounts
                		SET PatientID = {patientID}
                		WHERE Username = '{username}'
                ELSE
                	INSERT INTO PatientAccounts
                        VALUES ({patientID}, '{username}')
                """;
            Database.Query(query);

            LoadPatientAccountsList();
            LoadPatientAccountInfo(selectedIndex);
        }

        private void button_RemovePat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(username)) return;

            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove assigned patient to this account?",
                "Unlink Patient Account", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                string query = $"""
                    DELETE FROM PatientAccounts
                        WHERE Username = '{username}'
                    """;
                Database.Query(query);
            }

            LoadPatientAccountsList();
            LoadPatientAccountInfo(selectedIndex);
        }

        private void dataGridView_PatientAccounts_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;
            this.selectedIndex = e.RowIndex;
            LoadPatientAccountInfo(e.RowIndex);
        }
    }
}
