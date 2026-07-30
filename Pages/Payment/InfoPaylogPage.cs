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
    public partial class InfoPaylogPage : UserControl
    {
        public string PaymentID { get; set; }
        
        public InfoPaylogPage()
        {
            InitializeComponent();
        }


        // INFORMATION
        private void LoadPaymentInformation()
        {
            if (PaymentID == null) return;

            string queryPayment = $"""
                SELECT Payments.PaymentID, Payments.BillingID,
                   	Patients.LastName + ', ' + Patients.FirstName + ' ' +
                		CASE WHEN Patients.MiddleName IN (NULL, '') THEN ''
                		ELSE UPPER(SUBSTRING(Patients.MiddleName, 1, 1)) + '.' END AS FullName,
                	CASE WHEN Patients.Gender = 'M' THEN 'Male'
                		WHEN Patients.Gender = 'F' THEN 'Female'
                		WHEN Patients.Gender = 'I' THEN 'Intersex'
                		WHEN Patients.Gender = 'O' THEN 'Other' END AS Gender,
                	DATEDIFF(MONTH, DateOfBirth, GETDATE()) / 12 -
                		CASE WHEN MONTH(DateOfBirth) = MONTH(GETDATE()) AND DAY(DateOfBirth) > DAY(GETDATE())
                			THEN 1 ELSE 0 END AS Age,
                	Payments.DateTime,
                   	(SELECT SUM(Paid) FROM PaymentBillingServices
                        WHERE PaymentBillingServices.PaymentID = Payments.PaymentID) AS TotalPaid,
                   	Payments.Cash, Payments.Change, Payments.PaymentMethod
                FROM Payments JOIN Billings ON Payments.BillingID = Billings.BillingID
                   	JOIN Registrations ON Billings.RegistrationID = Registrations.RegistrationID
                      		JOIN Patients ON Registrations.PatientID = Patients.PatientID
                WHERE Payments.PaymentID = {PaymentID};
                """;
            string[] table = Database.Query(queryPayment)[0];

            textBox_PaymentID.Text = table[0];
            textBox_BillingID.Text = table[1];
            textBox_Name.Text = table[2];
            textBox_Gender.Text = table[3];
            textBox_Age.Text = table[4];
            dateTimePicker_PaymentDateTime.Text = DateTime.Parse(table[5]).ToString("MM/dd/yyyy hh:mm:ss tt");

            textBox_AmountPaid.Text = Program.GetPesoAmount(table[6]);
            textBox_Cash.Text = Program.GetPesoAmount(table[7]);
            textBox_Change.Text = Program.GetPesoAmount(table[8]);
            textBox_PaymentMethod.Text = table[9];
        }

        private void LoadPaymentBillingServices()
        {
            if (PaymentID == null) return;

            dataGridView_ServicesPaid.Rows.Clear();

            string queryCosts = $"""
                SELECT Services.ServiceName, PaymentBillingServices.Description,
                    PaymentBillingServices.Paid
                FROM PaymentBillingServices
                	JOIN BillingServices ON PaymentBillingServices.BillingServiceID
                        = BillingServices.BillingServiceID
                		JOIN Services ON BillingServices.ServiceCode = Services.ServiceCode
                WHERE PaymentBillingServices.PaymentID = {PaymentID};
                """;
            List<string[]> costsTable = Database.Query(queryCosts);

            if (costsTable[0][0] != string.Empty)
            for (int i = 0; i < costsTable.Count; i++)
            {
                costsTable[i][2] = Program.GetPesoAmount(costsTable[i][2]);
                    dataGridView_ServicesPaid.Rows.Add(costsTable[i]);
            }
        }


        // EVENTS
        private void button_Confirm_Click(object sender, EventArgs e)
        {
            HomeForm.Instance.BackPage();
        }

        private void InfoPaymentPage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                LoadPaymentInformation();
                LoadPaymentBillingServices();
            }
        }
    }
}
