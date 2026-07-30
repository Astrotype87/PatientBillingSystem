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
    public partial class InfoPaymentPage : UserControl
    {
        public string PatientID { get; set; }
        private List<string[]> paymentsTable;

        public InfoPaymentPage()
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

        private void LoadPaymentsList()
        {
            string query = $"""
                SELECT PaymentID, PaymentDateTime, Amount, Cash, Change
                FROM Payments WHERE PatientID = '{PatientID}'
                ORDER BY PaymentDateTime DESC;
                """;
            paymentsTable = Database.Query(query);

            dataGridView_Payments.Rows.Clear();
            if (!string.IsNullOrEmpty(paymentsTable[0][0]))
            {
                for (int i = 0; i < paymentsTable.Count; i++)
                {
                    dataGridView_Payments.Rows.Add(paymentsTable[i].Skip(1).ToArray());
                    dataGridView_Payments.Rows[i].Cells[0].Value = DateTime.Parse(paymentsTable[i][1]).ToString("MM/dd/yyyy hh:mm:dd tt");
                    dataGridView_Payments.Rows[i].Cells[1].Value = Program.GetPesoAmount(paymentsTable[i][2]);
                    dataGridView_Payments.Rows[i].Cells[2].Value = Program.GetPesoAmount(paymentsTable[i][3]);
                    dataGridView_Payments.Rows[i].Cells[3].Value = Program.GetPesoAmount(paymentsTable[i][4]);
                }
            }
        }

        private void LoadPaymentInfo(string paymentID)
        {
            string queryPaymentServices = $"""
                SELECT ServiceCategories.CategoryName, Services.ServiceName, PaymentBillings.Paid
                FROM PaymentBillings
                	JOIN Payments ON PaymentBillings.PaymentID = Payments.PaymentID
                    JOIN Billings ON PaymentBillings.BillingID = Billings.BillingID
                    JOIN Services ON Billings.ServiceCode = Services.ServiceCode
                    JOIN ServiceCategories ON Services.CategoryCode = ServiceCategories.CategoryCode
                WHERE Payments.PaymentID = '{paymentID}';
                """;
            List<string[]> tablePaymentServices = Database.Query(queryPaymentServices);

            dataGridView_Costs.Rows.Clear();
            if (!string.IsNullOrEmpty(tablePaymentServices[0][0]))
            {
                for (int i = 0; i < tablePaymentServices.Count; i++)
                {
                    dataGridView_Costs.Rows.Add(tablePaymentServices[i]);
                    dataGridView_Costs.Rows[i].Cells[2].Value = Program.GetPesoAmount(tablePaymentServices[i][2]);
                }
            }

            string queryTotal = $"""
                SELECT Amount, Cash, Change, PaymentMethod
                FROM Payments WHERE PaymentID = '{paymentID}';
                """;
            string[] totalRow = Database.Query(queryTotal)[0];

            if (string.IsNullOrEmpty(totalRow[0])) return;
            textBox_AmountPaid.Text = Program.GetPesoAmount(totalRow[0]);
            textBox_Cash.Text = Program.GetPesoAmount(totalRow[1]);
            textBox_Change.Text = Program.GetPesoAmount(totalRow[2]);
            textBox_PaymentMethod.Text = totalRow[3];
        }






        // EVENTS
        private void InfoPaymentPage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                LoadPatientInfo();
                LoadPaymentsList();

                dataGridView_Costs.Rows.Clear();
                textBox_AmountPaid.Text = string.Empty;
                textBox_Cash.Text = string.Empty;
                textBox_Change.Text = string.Empty;
                textBox_PaymentMethod.Text = string.Empty;
            }
        }

        private void button_Confirm_Click(object sender, EventArgs e)
        {
            HomeForm.Instance.BackPage();
        }

        private void dataGridView_Services_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;
            LoadPaymentInfo(paymentsTable[e.RowIndex][0]);
        }

    }
}
