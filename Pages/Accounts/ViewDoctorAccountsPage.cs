using PatientBillingSystem.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PatientBillingSystem.Pages
{
    public partial class ViewDoctorAccountsPage : UserControl
    {
        private List<string[]> doctorAccountsTable;
        private string username;
        private int selectedIndex;


        public ViewDoctorAccountsPage()
        {
            InitializeComponent();
        }


        // INFORMATION
        private void LoadDoctorAccountsList()
        {
            string query = """
                SELECT
                	a.Username,
                	d.DoctorID,
                	d.LastName + ', ' + d.FirstName + ' ' + CASE WHEN d.MiddleName IN (NULL, '') THEN ''
                        ELSE UPPER(SUBSTRING(d.MiddleName, 1, 1)) + '.' END AS DoctorName
                FROM Accounts a
                	FULL JOIN DoctorAccounts da ON a.Username = da.Username
                	LEFT JOIN Doctors d ON d.doctorID = da.DoctorID
                WHERE
                	a.AccountMode = 'DOC'
                """;
            doctorAccountsTable = Database.Query(query);

            dataGridView_DoctorAccounts.Rows.Clear();
            if (doctorAccountsTable.Count == 0) return;
            for (int i = 0; i < doctorAccountsTable.Count; i++)
            {
                dataGridView_DoctorAccounts.Rows.Add(doctorAccountsTable[i]);
            }
        }

        private void LoadDoctorAccountInfo(int index)
        {
            username = doctorAccountsTable[index][0];

            textBox_Username.Text = doctorAccountsTable[index][0];
            textBox_DoctorID.Text = doctorAccountsTable[index][1];
            textBox_DoctorName.Text = doctorAccountsTable[index][2];

            bool isDoctorLinked = string.IsNullOrEmpty(doctorAccountsTable[index][1]);
            button_SelectChangeDoc.Text = isDoctorLinked ? "SELECT DOCTOR" : "CHANGE DOCTOR";
            button_RemoveDoc.Enabled = !isDoctorLinked;
        }


        // EVENTS
        private void ViewDoctorAccountsPage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                LoadDoctorAccountsList();
            }
        }

        private void button_Confirm_Click(object sender, EventArgs e)
        {
            HomeForm.Instance.BackPage();
        }

        private void button_SelectChangeDoc_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(username)) return;

            SearchDoctorForm searchDoctorForm = new SearchDoctorForm();
            searchDoctorForm.ShowDialog();
            if (string.IsNullOrEmpty(searchDoctorForm.DoctorID)) return;
            string doctorID = searchDoctorForm.DoctorID;

            string queryCount = $"""
                SELECT COUNT(*) FROM DoctorAccounts WHERE DoctorID = {doctorID}
                """;
            bool isDoctorIDAlreadyUsed = int.Parse(Database.Query(queryCount)[0][0]) >= 1;

            if (isDoctorIDAlreadyUsed)
            {
                MessageBox.Show("This doctor is already used in other account.", "Select Doctor Failed");
                return;
            }

            string query = $"""
                IF EXISTS (SELECT * FROM DoctorAccounts WHERE DoctorID = {doctorID})
                    OR EXISTS (SELECT * FROM DoctorAccounts WHERE Username = '{username}')
                	UPDATE DoctorAccounts
                		SET DoctorID = {doctorID}
                		WHERE Username = '{username}'
                ELSE
                	INSERT INTO DoctorAccounts
                        VALUES ({doctorID}, '{username}')
                """;
            Database.Query(query);

            LoadDoctorAccountsList();
            LoadDoctorAccountInfo(selectedIndex);
        }

        private void button_RemoveDoc_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(username)) return;

            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove assigned doctor to this account?",
                "Unlink Doctor Account", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                string query = $"""
                    DELETE FROM DoctorAccounts
                        WHERE Username = '{username}'
                    """;
                Database.Query(query);
            }

            LoadDoctorAccountsList();
            LoadDoctorAccountInfo(selectedIndex);
        }

        private void dataGridView_DoctorAccounts_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;
            this.selectedIndex = e.RowIndex;
            LoadDoctorAccountInfo(e.RowIndex);
        }




    }
}
