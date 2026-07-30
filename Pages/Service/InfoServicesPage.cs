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
    public partial class InfoServicesPage : UserControl
    {
        public string PatientID { get; set; }
        private InputDetailsState inputDetailsState;
        private string editingBillingID;
        private List<string[]> billingsTable;
        private List<string[]> categoryTable;
        private List<string[]> servicesTable;

        public InfoServicesPage()
        {
            InitializeComponent();
        }


        // PAGE STATES
        private void IdleService()
        {
            label_AddEditService.Text = "Add / Edit Service";

            button_NewAddUpdate.Enabled = true;
            button_NewAddUpdate.Text = "NEW SERVICE";

            button_EditDisc.Enabled = true;
            button_EditDisc.Text = "EDIT";

            button_Delete.Enabled = true;
            button_Delete.Text = "DELETE";

            inputDetailsState = InputDetailsState.Idle;

            textBox_BillingID.Text = string.Empty;
            textBox_BillingDateTime.Text = string.Empty;
            comboBox_Category.SelectedItem = null;
            comboBox_Service.SelectedItem = null;
            textBox_Service.Text = string.Empty;
            textBox_Description.Text = string.Empty;
            textBox_Amount.Text = "0";

            comboBox_Category.Enabled = false;
            comboBox_Service.Enabled = false;
            textBox_Service.ReadOnly = true;
            textBox_Description.ReadOnly = true;
            textBox_Amount.ReadOnly = true;
            checkBox_Custom.Enabled = false;
        }

        private void NewService()
        {
            label_AddEditService.Text = "Add Service";

            button_NewAddUpdate.Enabled = true;
            button_NewAddUpdate.Text = "ADD SERVICE";

            button_EditDisc.Enabled = true;
            button_EditDisc.Text = "DISCARD";

            button_Delete.Enabled = false;
            button_Delete.Text = "DELETE";

            inputDetailsState = InputDetailsState.Add;

            textBox_BillingID.Text = GetAvailableBillingID().ToString();
            textBox_BillingDateTime.Text = DateTime.Now.ToString("MM/dd/yyyy hh/mm/ss tt");
            comboBox_Category.SelectedIndex = 0;
            comboBox_Service.SelectedIndex = 0;
            textBox_Service.Text = string.Empty;
            textBox_Description.Text = string.Empty;
            textBox_Amount.Text = "150.00";

            comboBox_Category.Enabled = true;
            comboBox_Service.Enabled = true;
            textBox_Service.ReadOnly = false;
            textBox_Description.ReadOnly = false;
            textBox_Amount.ReadOnly = false;
            checkBox_Custom.Enabled = true;
        }

        private void EditService()
        {
            label_AddEditService.Text = "Edit Service";

            button_NewAddUpdate.Enabled = true;
            button_NewAddUpdate.Text = "UPDATE SERVICE";

            button_EditDisc.Enabled = true;
            button_EditDisc.Text = "DISCARD";

            button_Delete.Enabled = true;
            button_Delete.Text = "DELETE";

            inputDetailsState = Forms.InputDetailsState.Edit;

            // LOAD SERVICE
            editingBillingID = billingsTable[dataGridView_Services.SelectedRows[0].Index][0];

            string query = $"""
                SELECT Billings.BillingID, Billings.BillingDateTime,
                	ServiceCategories.CategoryName, Services.ServiceName, Billings.Description,
                	Billings.Amount
                FROM Billings
                	JOIN Services ON Billings.ServiceCode = Services.ServiceCode
                	JOIN ServiceCategories ON Services.CategoryCode = ServiceCategories.CategoryCode
                WHERE Billings.BillingID = '{editingBillingID}';
                """;
            string[] serviceRow = Database.Query(query)[0];


            textBox_BillingID.Text = serviceRow[0];
            textBox_BillingDateTime.Text = serviceRow[1];
            comboBox_Category.SelectedItem = serviceRow[2];
            LoadServicesToComboBox(categoryTable[comboBox_Category.SelectedIndex][0]);
            comboBox_Service.SelectedItem = serviceRow[3];
            textBox_Service.Text = string.Empty; // DON'T INCLUDE
            textBox_Description.Text = serviceRow[4];
            textBox_Amount.Text = serviceRow[5].Substring(0, serviceRow[5].Length - 2);

            comboBox_Category.Enabled = true;
            comboBox_Service.Enabled = true;
            textBox_Service.ReadOnly = false;
            textBox_Description.ReadOnly = false;
            textBox_Amount.ReadOnly = false;
            checkBox_Custom.Enabled = false;

        }
        


        // INFORMATION
        private void LoadPatientInfo()
        {
            string query = $"""
                SELECT PatientID, LastName, FirstName, MiddleName,
                    CASE
                        WHEN Gender = 'M' THEN 'Male'
                        WHEN Gender = 'F' THEN 'Female'
                        WHEN Gender = 'I' THEN 'Intersex'
                        WHEN Gender = 'O' THEN 'Other' END AS Gender,
                    DATEDIFF(MONTH, DateOfBirth, GETDATE()) / 12 -
                        CASE WHEN MONTH(DateOfBirth) = MONTH(GETDATE()) AND DAY(DateOfBirth) > DAY(GETDATE())
                            THEN 1 ELSE 0 END AS Age
                FROM Patients WHERE PatientID = '{PatientID}';
                """;
            string[] patientRow = Database.Query(query)[0];

            textBox_PatientID.Text = patientRow[0];
            textBox_LastName.Text = patientRow[1];
            textBox_FirstName.Text = patientRow[2];
            textBox_MiddleName.Text = patientRow[3];
            textBox_Gender.Text = patientRow[4];
            textBox_Age.Text = patientRow[5];
        }

        private void LoadBillingsList()
        {
            string query = $"""
                SELECT Billings.BillingID, ServiceCategories.CategoryName, Services.ServiceName,
                	Billings.Amount, Billings.Paid
                FROM Billings
                	JOIN Services ON Billings.ServiceCode = Services.ServiceCode
                	JOIN ServiceCategories ON Services.CategoryCode = ServiceCategories.CategoryCode
                WHERE PatientID = '{PatientID}'
                ORDER BY Billings.BillingDateTime DESC;
                """;
            billingsTable = Database.Query(query);

            dataGridView_Services.Rows.Clear();
            if (string.IsNullOrEmpty(billingsTable[0][0])) return;
            for (int i = 0; i < billingsTable.Count; i++)
            {
                dataGridView_Services.Rows.Add(billingsTable[i].Skip(1).ToArray());
                dataGridView_Services.Rows[i].Cells[2].Value = Program.GetPesoAmount(billingsTable[i][3]);
                dataGridView_Services.Rows[i].Cells[3].Value = Program.GetPesoAmount(billingsTable[i][4]);
            }
        }

        private void LoadCategoriesToComboBox()
        {
            string query = $"""
                SELECT * FROM ServiceCategories;
                """;
            categoryTable = Database.Query(query);

            comboBox_Category.Items.Clear();
            for (int i = 0; i < categoryTable.Count; i++)
            {
                comboBox_Category.Items.Add(categoryTable[i][1]);
            }
        }

        private void LoadServicesToComboBox(string categoryCode)
        {
            string query = $"""
                SELECT * FROM Services WHERE CategoryCode = '{categoryCode}';
                """;
            servicesTable = Database.Query(query);

            comboBox_Service.Items.Clear();
            for (int i = 0; i < servicesTable.Count; i++)
            {
                comboBox_Service.Items.Add(servicesTable[i][1]);
            }
        }

        private int GetAvailableBillingID()
        {
            int billingID = 1;
            while (Database.Query($"SELECT BillingID FROM Billings WHERE BillingID = '{billingID}'")[0][0] != string.Empty)
                billingID++;
            return billingID;
        }

        private string GetAvailableServiceCode() // FOR ADDING NEW SERVICES
        {
            string categoryCode = categoryTable[comboBox_Category.SelectedIndex][0];
            int numID = 1;
            string serviceCode = $"{categoryCode}-{numID}";

            while (Database.Query($"SELECT ServiceCode FROM Services WHERE ServiceCode = '{serviceCode}'")[0][0] != string.Empty)
                numID++;
            return serviceCode;
        }




        // EVENTS
        private void InfoServicesPage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                IdleService();
                LoadPatientInfo();
                LoadBillingsList();
                LoadCategoriesToComboBox();
                comboBox_Category.SelectedItem = null;
            }
        }

        private void comboBox_Category_SelectedIndexChanged(object sender, EventArgs e)
        {
            // REFRESH CATEGORY
            if (inputDetailsState == InputDetailsState.Idle) return;
            LoadServicesToComboBox(categoryTable[comboBox_Category.SelectedIndex][0]);
            comboBox_Service.SelectedIndex = 0;
        }

        private void comboBox_Service_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (inputDetailsState == InputDetailsState.Idle) return;

            // LOAD SERVICE AMOUNT
            string serviceCode = servicesTable[comboBox_Service.SelectedIndex][0];
            string query = $"""
                SELECT BaseAmount FROM Services WHERE ServiceCode = '{serviceCode}';
                """;
            string amount = Database.Query(query)[0][0];

            try
            {
                textBox_Amount.Text = amount.Substring(0, amount.Length - 2);
            }
            catch { }
        }

        private void checkBox_Custom_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkBox_Custom.Checked)
            {
                comboBox_Service.Enabled = true;
                comboBox_Service.Visible = true;

                textBox_Service.Enabled = false;
                textBox_Service.Visible = false;
            }
            else
            {
                comboBox_Service.Enabled = false;
                comboBox_Service.Visible = false;
                
                textBox_Service.Enabled = true;
                textBox_Service.Visible = true;
            }
        }

        private void button_NewAddUpdate_Click(object sender, EventArgs e)
        {
            if (inputDetailsState == InputDetailsState.Idle)
                NewService(); // DO NOTHING
            else if (inputDetailsState == InputDetailsState.Add)
            {
                // CREATE NEW SERVICE TO DATABASE
                string serviceCode;
                string categoryCode = categoryTable[comboBox_Category.SelectedIndex][0];

                if (checkBox_Custom.Checked)
                {
                    serviceCode = GetAvailableServiceCode();
                    string serviceName = textBox_Service.Text;
                    string baseAmount = textBox_Amount.Text;

                    string queryService = $"""
                        INSERT INTO Services VALUES
                            ('{serviceCode}', '{serviceName}',
                            '{categoryCode}', '{baseAmount}');
                        """;
                    Database.Query(queryService);
                }
                else
                {
                    serviceCode = servicesTable[comboBox_Service.SelectedIndex][0];
                }

                string billingID = GetAvailableBillingID().ToString();
                string description = textBox_Description.Text;
                string billingDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string amount = textBox_Amount.Text;

                string query = $"""
                    INSERT INTO Billings VALUES
                        ('{billingID}', '{PatientID}', '{serviceCode}', '{description}',
                        '{billingDateTime}', '{amount}', '0', 'NOT PAID');
                    """;
                Database.Query(query);

                LoadBillingsList();
                IdleService();
            }
            else if (inputDetailsState == InputDetailsState.Edit)
            {
                // UPDATE SERVICE TO DATABASE
                string billingID = textBox_BillingID.Text;
                string serviceCode = servicesTable[comboBox_Service.SelectedIndex][0];
                string description = textBox_Description.Text;
                string amount = textBox_Amount.Text;

                string query = $"""
                    UPDATE Billings SET
                        ServiceCode = '{serviceCode}', Description = '{description}',
                        Amount = '{amount}'
                    WHERE BillingID = '{billingID}';
                    """;
                Database.Query(query);

                LoadBillingsList();
                IdleService();
            }
        }

        private void button_EditSave_Click(object sender, EventArgs e)
        {
            if (inputDetailsState == InputDetailsState.Idle)
            {
                if (billingsTable[0][0] != string.Empty)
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
                LoadBillingsList();
                IdleService();
            }
            else if (inputDetailsState == InputDetailsState.Edit)
            {
                // DO NOTHING
                LoadBillingsList();
                IdleService();
            }
        }

        private void button_Delete_Click(object sender, EventArgs e)
        {
            if (billingsTable[0][0] == string.Empty)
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
                    string billingID = billingsTable[dataGridView_Services.SelectedRows[0].Index][0];
                    string query = $"""
                        DELETE FROM Billings WHERE BillingID = '{billingID}';
                        """;
                    Database.Query(query);

                    LoadBillingsList();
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



    }
}
