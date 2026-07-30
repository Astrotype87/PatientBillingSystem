using PatientBillingSystem.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PatientBillingSystem.Pages
{
    public partial class ViewAccountsPage : UserControl
    {
        public ViewAccountsPage()
        {
            InitializeComponent();
            IdleAccount();
        }

        private InputDetailsState inputDetailsState = InputDetailsState.Idle;
        private List<string[]> accountsTable;
        private List<string[]> accountModesTable;
        private string editingUsername;


        // EDIT MODE
        private void IdleAccount()
        {
            label_AddEditAccount.Text = "Create / Edit Account";

            button_NewAddUpdate.Enabled = true;
            button_NewAddUpdate.Text = "NEW ACCOUNT";

            button_EditDisc.Enabled = true;
            button_EditDisc.Text = "EDIT";

            button_Delete.Enabled = true;
            button_Delete.Text = "DELETE";

            inputDetailsState = Forms.InputDetailsState.Idle;

            comboBox_AccMode.SelectedIndex = 0;
            textBox_Username.Text = string.Empty;
            textBox_Password.Text = string.Empty;
            textBox_LastName.Text = string.Empty;
            textBox_FirstName.Text = string.Empty;
            textBox_MiddleName.Text = string.Empty;

            comboBox_AccMode.Enabled = false;
            textBox_Username.Enabled = false;
            textBox_Password.Enabled = false;
            textBox_LastName.Enabled = false;
            textBox_FirstName.Enabled = false;
            textBox_MiddleName.Enabled = false;
        }

        private void NewAccount()
        {
            label_AddEditAccount.Text = "Add New Account";

            button_NewAddUpdate.Enabled = true;
            button_NewAddUpdate.Text = "ADD ACCOUNT";

            button_EditDisc.Enabled = true;
            button_EditDisc.Text = "DISCARD";

            button_Delete.Enabled = false;
            button_Delete.Text = "DELETE";

            inputDetailsState = Forms.InputDetailsState.Add;

            comboBox_AccMode.SelectedIndex = 0;
            textBox_Username.Text = string.Empty;
            textBox_Password.Text = string.Empty;
            textBox_LastName.Text = string.Empty;
            textBox_FirstName.Text = string.Empty;
            textBox_MiddleName.Text = string.Empty;

            comboBox_AccMode.Enabled = true;
            textBox_Username.Enabled = true;
            textBox_Password.Enabled = true;
            textBox_LastName.Enabled = true;
            textBox_FirstName.Enabled = true;
            textBox_MiddleName.Enabled = true;
        }

        private void EditAccount()
        {
            label_AddEditAccount.Text = "Edit Account";

            button_NewAddUpdate.Enabled = true;
            button_NewAddUpdate.Text = "UPDATE ACCOUNT";

            button_EditDisc.Enabled = true;
            button_EditDisc.Text = "DISCARD";

            button_Delete.Enabled = true;
            button_Delete.Text = "DELETE";

            inputDetailsState = Forms.InputDetailsState.Edit;


            // LOAD USERNAME
            editingUsername = this.accountsTable[dataGridView_Accounts.SelectedRows[0].Index][0];

            string query = $"""
                SELECT
                	Username, Password, m.ModeName,
                	LastName, FirstName, MiddleName
                FROM Accounts a
                	JOIN AccountModes m ON a.AccountMode = m.AccountMode
                WHERE Username = '{editingUsername}';
                """;
            string[] accountsTable = Database.Query(query)[0];

            textBox_Username.Text = accountsTable[0];
            textBox_Password.Text = accountsTable[1];
            comboBox_AccMode.SelectedItem = accountsTable[2];
            textBox_LastName.Text = accountsTable[3];
            textBox_FirstName.Text = accountsTable[4];
            textBox_MiddleName.Text = accountsTable[5];

            comboBox_AccMode.Enabled = false;
            textBox_Username.Enabled = true;
            textBox_Password.Enabled = true;
            textBox_LastName.Enabled = true;
            textBox_FirstName.Enabled = true;
            textBox_MiddleName.Enabled = true;
        }


        // INFORMATION
        private void LoadAccountsList()
        {
            string query = """
                SELECT Accounts.Username, Accounts.Password, AccountModes.ModeName
                FROM Accounts
                    INNER JOIN AccountModes ON Accounts.AccountMode = AccountModes.AccountMode
                ORDER BY AccountModes.ModeName
                """;
            accountsTable = Database.Query(query);

            dataGridView_Accounts.Rows.Clear();
            if (accountsTable.Count > 0)
            for (int i = 0; i < accountsTable.Count; i++)
            {
                dataGridView_Accounts.Rows.Add(accountsTable[i]);
                if (!checkBox_ShowPass.Checked)
                    dataGridView_Accounts.Rows[i].Cells[1].Value = new string('*', accountsTable[i][1].Length);
            }
        }

        private void LoadAccountModesToComboBox()
        {
            string query = "SELECT * FROM AccountModes";
            accountModesTable = Database.Query(query);

            comboBox_AccMode.Items.Clear();
            foreach (string[] accountModeRow in accountModesTable)
                comboBox_AccMode.Items.Add(accountModeRow[1]);

            comboBox_AccMode.SelectedIndex = 0;
        }


        // EVENTS
        private void ViewAccountsPage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                checkBox_ShowPass.Checked = false;
                IdleAccount();
                LoadAccountsList();
                LoadAccountModesToComboBox();
            }
        }

        private void button_NewAddUpdate_Click(object sender, EventArgs e)
        {
            if (inputDetailsState == Forms.InputDetailsState.Idle)
                NewAccount(); // DO NOTHING
            else if (inputDetailsState == Forms.InputDetailsState.Add)
            {
                // CREATE NEW ACCOUNT TO DATABASE
                string username = textBox_Username.Text;
                string password = textBox_Password.Text;
                string accountMode = accountModesTable[comboBox_AccMode.SelectedIndex][0];
                string lastName = textBox_LastName.Text;
                string firstName = textBox_FirstName.Text;
                string middleName = textBox_MiddleName.Text;

                string query = $"""
                    INSERT INTO Accounts VALUES
                        ('{username}', '{password}', '{accountMode}',
                        '{lastName}', '{firstName}', '{middleName}');
                    """;
                try { Database.Query(query); }
                catch {
                    Database.SqlConnection.Close();
                    MessageBox.Show("New account creation failed.\nThis username already exists.", "Create New Account Failed");
                }

                LoadAccountsList();
                IdleAccount();
            }
            else if (inputDetailsState == Forms.InputDetailsState.Edit)
            {
                if (MessageBox.Show("Do you want to save changes to this account?", "Update Account",
                    MessageBoxButtons.YesNo) != DialogResult.Yes) return;

                // UPDATE ACCOUNT TO DATABASE
                string username = textBox_Username.Text;
                string password = textBox_Password.Text;
                string accountMode = accountModesTable[comboBox_AccMode.SelectedIndex][0];
                string lastName = textBox_LastName.Text;
                string firstName = textBox_FirstName.Text;
                string middleName = textBox_MiddleName.Text;

                string query = $"""
                    UPDATE Accounts SET
                        Username = '{username}', Password = '{password}', AccountMode = '{accountMode}',
                        LastName = '{lastName}', FirstName = '{firstName}', MiddleName = '{middleName}'
                    WHERE Username = '{editingUsername}';
                    """;
                string query2 = $"""
                    UPDATE Notifications SET
                        Username = '{username}'
                    WHERE Username = '{editingUsername}';

                    UPDATE DoctorAccounts SET
                        Username = '{username}'
                    WHERE Username = '{editingUsername}';

                    UPDATE PatientAccounts SET
                        Username = '{username}'
                    WHERE Username = '{editingUsername}';
                    """;
                try
                {
                    Database.Query(query);
                    Database.Query(query2);
                }
                catch {
                    Database.SqlConnection.Close();
                    MessageBox.Show("Update account failed.\nThis username already exists.", "Update Account Failed");
                }

                LoadAccountsList();
                IdleAccount();
            }
        }

        private void button_EditDisc_Click(object sender, EventArgs e)
        {
            if (inputDetailsState == Forms.InputDetailsState.Idle)
            {
                if (accountsTable[0][0] != string.Empty)
                    EditAccount(); // DO NOTHING
                else
                {
                    MessageBox.Show("There is no service selected.", "Edit service failed");
                    IdleAccount();
                }
            }
            else if (inputDetailsState == Forms.InputDetailsState.Add)
            {
                // DISCARD NEW SERVICE
                LoadAccountsList();
                IdleAccount();
            }
            else if (inputDetailsState == Forms.InputDetailsState.Edit)
            {
                // DO NOTHING
                LoadAccountsList();
                IdleAccount();
            }
        }

        private void button_Delete_Click(object sender, EventArgs e)
        {
            // ASK CONFIRMATION
            if (MessageBox.Show("Do you want to delete this account?", "Delete Account",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string username = accountsTable[dataGridView_Accounts.SelectedRows[0].Index][0];

                // DELETE PATIENT ACCOUNT OR DOCTOR ACCOUNT FROM TABLE
                string queryAccount = $"""
                    DELETE FROM DoctorAccounts WHERE Username = '{username}'
                    DELETE FROM PatientAccounts WHERE Username = '{username}'
                    DELETE FROM Notifications WHERE Username = '{username}'
                    """;
                Database.Query(queryAccount);

                // DELETE ACCOUNT FROM DATABASE
                string query = $"DELETE FROM Accounts WHERE Username = '{username}';";
                Database.Query(query);

                LoadAccountsList();
                IdleAccount();
            }
        }

        private void checkBox_ShowPass_CheckedChanged(object sender, EventArgs e)
        {
            LoadAccountsList();
        }

        private void button_Confirm_Click(object sender, EventArgs e)
        {
            HomeForm.Instance.BackPage();
        }
    }
}
