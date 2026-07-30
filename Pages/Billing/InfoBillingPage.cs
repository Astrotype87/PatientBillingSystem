using PatientBillingSystem.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PatientBillingSystem.Pages
{
    public partial class InfoBillingPage : UserControl
    {
        public string RegistrationID { get; set; }
        public string BillingID { get; set; }

        private InputDetailsState inputDetailsState = InputDetailsState.Idle;
        private string[] billingTable;
        private List<string[]> billingServicesTable;
        private List<string[]> servicesTable;
        private int editingBillingServiceID;

        public InfoBillingPage()
        {
            InitializeComponent();
            IdleService();
        }


        // SERVICE MODE
        private void IdleService()
        {
            label_AddEditService.Text = "Add New / Edit Service";

            button_NewAddService.Enabled = true;
            button_NewAddService.Text = "NEW SERVICE";

            button_EditSave.Enabled = true;
            button_EditSave.Text = "EDIT";

            button_Delete.Enabled = true;
            button_Delete.Text = "DELETE";

            inputDetailsState = InputDetailsState.Idle;

            comboBox_Service.SelectedIndex = 0;
            textBox_ServiceDesc.Text = string.Empty;
            textBox_ServiceCost.Text = "0";

            comboBox_Service.Enabled = false;
            textBox_ServiceDesc.Enabled = false;
            textBox_ServiceCost.Enabled = false;
        }

        private void NewService()
        {
            label_AddEditService.Text = "Add New Service";

            button_NewAddService.Enabled = true;
            button_NewAddService.Text = "ADD SERVICE";

            button_EditSave.Enabled = true;
            button_EditSave.Text = "DISCARD";

            button_Delete.Enabled = false;
            button_Delete.Text = "DELETE";

            inputDetailsState = InputDetailsState.Add;

            comboBox_Service.SelectedIndex = 0;
            textBox_ServiceDesc.Text = string.Empty;
            textBox_ServiceCost.Text = "0";

            comboBox_Service.Enabled = true;
            textBox_ServiceDesc.Enabled = true;
            textBox_ServiceCost.Enabled = true;
        }

        private void EditService()
        {
            label_AddEditService.Text = "Edit Service";

            button_NewAddService.Enabled = true;
            button_NewAddService.Text = "SAVE SERVICE";

            button_EditSave.Enabled = true;
            button_EditSave.Text = "DISCARD";

            button_Delete.Enabled = true;
            button_Delete.Text = "DELETE";

            inputDetailsState = InputDetailsState.Edit;


            // LOAD SERVICE ID
            editingBillingServiceID = Convert.ToInt32(billingServicesTable[dataGridView_Services.SelectedRows[0].Index][0]);
            
            string query = $"""
                SELECT
                    (SELECT ServiceName FROM Services WHERE ServiceCode = BillingServices.ServiceCode),
                    Description, Cost
                FROM BillingServices WHERE BillingServiceID = '{editingBillingServiceID}';
                """;
            string[] billingServiceTable = Database.Query(query)[0];

            comboBox_Service.SelectedItem = billingServiceTable[0];
            textBox_ServiceDesc.Text = billingServiceTable[1];
            textBox_ServiceCost.Text = billingServiceTable[2];

            comboBox_Service.Enabled = true;
            textBox_ServiceDesc.Enabled = true;
            textBox_ServiceCost.Enabled = true;
        }


        // INFORMATION
        private void LoadBillingInformation()
        {
            string query = $"""
                SELECT
                    Billings.BillingID, Billings.RegistrationID,
                	LastName + ', ' + FirstName + ' ' + CASE WHEN MiddleName IN (NULL, '') THEN ''
                	    ELSE UPPER(SUBSTRING(MiddleName, 1, 1)) + '.' END AS FullName,
                	CASE
                	    WHEN Gender = 'M' THEN 'Male'
                	    WHEN Gender = 'F' THEN 'Female'
                	    WHEN Gender = 'I' THEN 'Intersex'
                	    WHEN Gender = 'O' THEN 'Other' END AS Gender,
                	DATEDIFF(MONTH, DateOfBirth, GETDATE()) / 12 -
                	    CASE WHEN MONTH(DateOfBirth) = MONTH(GETDATE()) AND DAY(DateOfBirth) > DAY(GETDATE())
                	        THEN 1 ELSE 0 END AS Age,
                	Billings.DateTime, Billings.TotalAmount, Billings.TotalPaid , Billings.PaymentStatus
                FROM Billings
                	JOIN Registrations ON Billings.RegistrationID = Registrations.RegistrationID
                		JOIN Patients ON Registrations.PatientID = Patients.PatientID
                			WHERE Billings.BillingID = '{BillingID}';
                """;
            billingTable = Database.Query(query)[0];

            textBox_BillingID.Text = billingTable[0];
            textBox_RegistrationID.Text = billingTable[1];
            textBox_Name.Text = billingTable[2];
            textBox_Gender.Text = billingTable[3];
            textBox_Age.Text = billingTable[4];
            dateTimePicker_RegDateTime.Value = DateTime.Parse(billingTable[5]);
            textBox_TotalAmount.Text = Program.GetPesoAmount(billingTable[6]);
            textBox_TotalPaid.Text = Program.GetPesoAmount(billingTable[7]);
            textBox_PaymentStatus.Text = billingTable[8].ToUpper();
        }

        private void LoadBillingServicesList()
        {
            string query = $"""
                SELECT BillingServiceID,
                	(SELECT ServiceName FROM Services
                		WHERE ServiceCode = BillingServices.ServiceCode) AS Service,
                	Description, Cost, Paid
                FROM BillingServices WHERE BillingID = '{BillingID}';
                """;
            billingServicesTable = Database.Query(query);

            dataGridView_Services.Rows.Clear();
            if (billingServicesTable[0][0] != string.Empty)
            for (int i = 0; i < billingServicesTable.Count; i++)
            {
                dataGridView_Services.Rows.Add(billingServicesTable[i].Skip(1).ToArray());
                dataGridView_Services.Rows[i].Cells[2].Value = Program.GetPesoAmount(billingServicesTable[i][3]);
                dataGridView_Services.Rows[i].Cells[3].Value = Program.GetPesoAmount(billingServicesTable[i][4]);
            }
        }

        private void LoadServicesListToComboBox()
        {
            string query = "SELECT * FROM Services";
            servicesTable = Database.Query(query);

            comboBox_Service.Items.Clear();
            foreach (string[] serviceRow in servicesTable)
                comboBox_Service.Items.Add(serviceRow[1]);
            
            comboBox_Service.SelectedIndex = 0;
        }

        private int GetAvailableBillingServiceID()
        {
            int billingServiceID = 1;
            while (Database.Query($"SELECT BillingServiceID FROM BillingServices " +
                $"WHERE BillingServiceID = '{billingServiceID}'")[0][0] != string.Empty)
                billingServiceID++;
            return billingServiceID;
        }

        private void UpdateBillingTotal()
        {
            double totalAmount = 0;
            double totalPaid = 0;

            if (billingServicesTable[0][0] != string.Empty)
            for (int i = 0; i < billingServicesTable.Count; i++)
            {
                totalAmount += Convert.ToDouble(billingServicesTable[i][3]);
                totalPaid += Convert.ToDouble(billingServicesTable[i][4]);
            }

            string query = $"""
                UPDATE Billings SET
                    TotalAmount = '{totalAmount}',
                    TotalPaid = '{totalPaid}',
                    PaymentStatus = CASE
                        WHEN TotalAmount <= 0 THEN 'NOT PAID'
                	    WHEN TotalPaid <= 0 THEN 'NOT PAID'
                	    WHEN TotalPaid < TotalAmount THEN 'PARTIALLY PAID'
                	    ELSE 'FULLY PAID' END
                WHERE BillingID = '{BillingID}';
                """;
            Database.Query(query);
        }


        // EVENTS
        private void InfoBillingPage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                LoadBillingServicesList();
                UpdateBillingTotal();

                LoadBillingInformation();
                LoadServicesListToComboBox();
            }
        }

        private void button_NewAddSave_Click(object sender, EventArgs e)
        {
            if (inputDetailsState == InputDetailsState.Idle)
                NewService(); // DO NOTHING
            else if (inputDetailsState == InputDetailsState.Add)
            {
                // CREATE NEW SERVICE TO DATABASE
                int billingServiceID = GetAvailableBillingServiceID();
                string billingID = billingTable[0];
                string serviceCode = servicesTable[comboBox_Service.SelectedIndex][0];
                string description = textBox_ServiceDesc.Text;
                string dateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                double cost = Convert.ToDouble("0" + textBox_ServiceCost.Text);

                string query = $"""
                    INSERT INTO BillingServices VALUES
                        ('{billingServiceID}', '{billingID}', '{serviceCode}', '{description}',
                        '{dateTime}', '{cost}', '0')
                    """;
                Database.Query(query);
                LoadBillingServicesList();
                UpdateBillingTotal();

                LoadBillingInformation();
                IdleService();
            }
            else if (inputDetailsState == InputDetailsState.Edit)
            {
                // TODO: UPDATE SERVICE TO DATABASE
                int billingServiceID = editingBillingServiceID;
                string billingID = billingTable[0];
                string serviceCode = servicesTable[comboBox_Service.SelectedIndex][0];
                string description = textBox_ServiceDesc.Text;
                string dateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                double cost = Convert.ToDouble(textBox_ServiceCost.Text);

                string query = $"""
                    UPDATE BillingServices SET
                        BillingID = '{billingID}', ServiceCode = '{serviceCode}',
                        Description = '{description}', DateTime = '{dateTime}',
                        Cost = '{cost}'
                    WHERE BillingServiceID = '{billingServiceID}';
                    """;
                Database.Query(query);
                LoadBillingServicesList();
                UpdateBillingTotal();

                LoadBillingInformation();
                IdleService();
            }
        }

        private void button_EditDiscard_Click(object sender, EventArgs e)
        {
            if (inputDetailsState == InputDetailsState.Idle)
            {
                if (billingServicesTable[0][0] != string.Empty)
                    EditService(); // DO NOTHING
                else
                {
                    MessageBox.Show("There is no service selected.", "Edit service failed");
                    IdleService();
                }
            }
            else if (inputDetailsState == InputDetailsState.Add)
            {
                // DISCARD NEW SERVICE
                LoadBillingServicesList();
                IdleService();
            }
            else if (inputDetailsState == InputDetailsState.Edit)
            {
                // DO NOTHING
                LoadBillingServicesList();
                IdleService();
            }
        }

        private void button_Delete_Click(object sender, EventArgs e)
        {
            if (billingServicesTable[0][0] == string.Empty)
            {
                MessageBox.Show("There is no service selected.", "Edit Service Failed");
                return;
            }

            // ASK CONFIRMATION
            if (MessageBox.Show("Do you want to delete this service?", "Delete Service",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    // DELETE SERVICE FROM DATABASE
                    string billingServiceID = billingServicesTable[dataGridView_Services.SelectedRows[0].Index][0];
                    string query = $"""
                        DELETE FROM BillingServices
                        WHERE BillingServiceID = '{billingServiceID}';
                        """;
                    Database.Query(query);
                    LoadBillingServicesList();
                    UpdateBillingTotal();

                    LoadBillingInformation();
                    IdleService();
                }
                catch
                {
                    // ERROR: THIS SERVICE IS ALREADY REFERENCED BY PAYMENT
                    MessageBox.Show("Cannot delete this service.\n" +
                        "This service is already referenced by payment.", "Delete Service Failed");
                    Database.StopSqlConnection();
                }
            }
        }

        private void button_Update_Click(object sender, EventArgs e)
        {
            HomeForm.Instance.BackPage();
        }

        private void textBox_ServiceCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }
    }
}
