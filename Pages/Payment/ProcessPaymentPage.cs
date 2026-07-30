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
    public partial class ProcessPaymentPage : UserControl
    {
        public string PatientID { get; set; }
        private InputDetailsState inputDetailsState;
        private string editingBillingID;
        private List<string[]> billingsTable;

        public ProcessPaymentPage()
        {
            InitializeComponent();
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
                WHERE PatientID = '{PatientID}' AND Billings.Amount > Billings.Paid
                ORDER BY Billings.BillingDateTime ASC;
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

        private void LoadSelectedService(string billingID)
        {
            string query = $"""
                SELECT ServiceCategories.CategoryName, Services.ServiceName,
                	Billings.Amount, Billings.Paid, Billings.PaymentStatus
                FROM Billings
                	JOIN Services ON Billings.ServiceCode = Services.ServiceCode
                	JOIN ServiceCategories ON Services.CategoryCode = ServiceCategories.CategoryCode
                WHERE Billings.BillingID = '{billingID}';
                """;
            string[] serviceRow = Database.Query(query)[0];

            textBox_Category.Text = serviceRow[0];
            textBox_Service.Text = serviceRow[1];
            textBox_Amount.Text = Program.GetPesoAmount(serviceRow[2]);
            textBox_Paid.Text = Program.GetPesoAmount(serviceRow[3]);
            textBox_PaymentStatus.Text = serviceRow[4];
        }

        private void LoadCurrentAmountToPay()
        {
            double currentAmountToPay = 0;

            if (string.IsNullOrEmpty(billingsTable[0][0])) return;
            for (int i = 0; i < billingsTable.Count; i++)
            {
                double amount = Convert.ToDouble(billingsTable[i][3]);
                double paid = Convert.ToDouble(billingsTable[i][4]);
                double amountLeft = amount - paid;
                currentAmountToPay += amountLeft;
            }
            textBox_CurAmtToPay.Text = Program.GetPesoAmount(currentAmountToPay.ToString());
        }

        private int GetAvailablePaymentID()
        {
            int paymentID = 1;
            while (Database.Query($"SELECT PaymentID FROM Payments " +
                $"WHERE PaymentID = '{paymentID}'")[0][0] != string.Empty)
                paymentID++;
            return paymentID;
        }

        private void ProcessPayment()
        {
            // STEP 1 - Process costs, payables, and change
            List<string> paidBillingID = new List<string>();
            List<double> paidBillingAmount = new List<double>();

            double totalAmountPaid = 0;
            double remainingCash = Convert.ToDouble(textBox_Cash.Text);
            for (int i = 0; i < billingsTable.Count; i++)
            {
                double amount = Convert.ToDouble(billingsTable[i][3]);
                double paid = Convert.ToDouble(billingsTable[i][4]);
                double costLeft = amount - paid;

                if (remainingCash > 0 && remainingCash > costLeft)
                {
                    paidBillingID.Add(billingsTable[i][0]);
                    paidBillingAmount.Add(costLeft);
                    //Debug.WriteLine($"Cost Left: {costLeft} ---- Paid: {costLeft} Remaining Cash: {remainingCash}");
                    totalAmountPaid += costLeft;
                    remainingCash -= costLeft;
                }
                else
                {
                    paidBillingID.Add(billingsTable[i][0]);
                    paidBillingAmount.Add(remainingCash);
                    //Debug.WriteLine($"Cost Left: {costLeft} ---- Paid: {remainingCash} Remaining Cash: {remainingCash}");
                    totalAmountPaid += remainingCash;
                    remainingCash -= remainingCash;
                    break;
                }
            }
            
            //Debug.WriteLine($"Total Amount Paid: {totalAmountPaid} --- Change: {remainingCash}\n");
            //MessageBox.Show($"Total Amount Paid: {totalAmountPaid}\nChange: {change}");

            // STEP 2 - Create new payment record
            //     get available PaymentID
            //     get other values
            //     INSERT INTO Payments table
            //         requires BillingID, PaymentID

            string paymentID = GetAvailablePaymentID().ToString();
            string paymentDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string amount1 = totalAmountPaid.ToString();
            string cash = textBox_Cash.Text;
            string change = remainingCash.ToString();
            string paymentMethod = comboBox_PayMethod.SelectedItem.ToString();

            string queryPayment = $"""
                INSERT INTO Payments VALUES
                    ('{paymentID}', '{PatientID}', '{paymentDateTime}', '{amount1}',
                    '{cash}', '{change}', '{paymentMethod}');
                """;
            Database.Query(queryPayment);
            
            
            // STEP 3 - Create payment billing records
            //     get list of paid BillingServiceID
            //     FOR EACH selected BillingServiceID
            //         INSERT INTO PaymentBillingService table
            //             requires PaymentID, BillingServiceID, PaymentBillingServiceID

            for (int i = 0; i < paidBillingID.Count; i++)
            {
                string queryPayBill = $"""
                    INSERT INTO PaymentBillings VALUES
                        ('{paymentID}', '{paidBillingID[i]}', '{paidBillingAmount[i]}');
                    """;
                Database.Query(queryPayBill);
            }


            // STEP 4 - Update billing record payment status
            //     UPDATE Billings table: update total paid and payment status
            //         requires BillingID
            for (int i = 0; i < paidBillingID.Count; i++)
            {
                string queryUpdateBill = $"""
                    UPDATE Billings SET
                        Paid += {paidBillingAmount[i]}
                    WHERE BillingID = '{paidBillingID[i]}';

                    UPDATE Billings SET PaymentStatus = CASE
                        WHEN Paid <= 0 THEN 'NOT PAID'
                        WHEN Paid < Amount THEN 'PARTIALLY PAID'
                        WHEN Paid >= Amount THEN 'FULLY PAID' END
                    WHERE BillingID = '{paidBillingID[i]}';
                    """;
                Database.Query(queryUpdateBill);
            }
        }


        // EVENTS
        private void ProcessPaymentPage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                LoadPatientInfo();
                LoadBillingsList();
                LoadCurrentAmountToPay();

                try { LoadSelectedService(billingsTable[dataGridView_Services.SelectedRows[0].Index][0]); }
                catch { }
                
                comboBox_PayMethod.SelectedIndex = 0;
                textBox_Cash.Text = "0";
            }
        }

        private void dataGridView_Services_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;
            LoadSelectedService(billingsTable[e.RowIndex][0]);
        }

        private void dataGridView_Services_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;
            LoadSelectedService(billingsTable[e.RowIndex][0]);
        }

        private void button_Pay_Click(object sender, EventArgs e)
        {
            if (Convert.ToDouble(textBox_Cash.Text) <= 0)
                MessageBox.Show("Please input cash more than zero.", "Payment Failed");
            else if (MessageBox.Show("Are you sure do you want to set payment to this bill?" +
                "\nThis cannot be undone.", "Payment Confirmation",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                ProcessPayment();
                MessageBox.Show("The payment has been processed to this bill.", "Payment Successful");

                (HomeForm.Instance.Pages[Page.InfoPaymentPage] as InfoPaymentPage)
                    .PatientID = PatientID;
                HomeForm.Instance.ViewPage(Page.InfoPaymentPage);
            }
        }

        private void button_Cancel_Click(object sender, EventArgs e)
        {
            HomeForm.Instance.BackPage();
        }

        private void textBox_Cash_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

    }
}
