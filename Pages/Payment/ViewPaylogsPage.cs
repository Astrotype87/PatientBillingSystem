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
    public partial class ViewPaylogsPage : UserControl
    {
        public ViewPaylogsPage()
        {
            InitializeComponent();
        }


        // INFORMATION
        private void LoadPaymentsPage()
        {
            string name = textBox_SearchName.Text;
            bool searchDate = checkBox_Date.Checked;
            string dateFrom = dateTimePicker_From.Value.ToString("yyyy-MM-dd");
            string dateTo = dateTimePicker_To.Value.ToString("yyyy-MM-dd");

            string query = $"""
                SELECT Payments.PaymentID,
                	Patients.LastName + ', ' + Patients.FirstName + ' ' +
                		CASE WHEN Patients.MiddleName IN (NULL, '') THEN ''
                		ELSE UPPER(SUBSTRING(Patients.MiddleName, 1, 1)) + '.' END AS FullName,
                	Payments.DateTime,
                	(SELECT SUM(Paid) FROM PaymentBillingServices
                        WHERE PaymentBillingServices.PaymentID = Payments.PaymentID) AS TotalPaid,
                	Payments.Cash, Payments.Change, Payments.PaymentMethod
                FROM Payments JOIN Billings ON Payments.BillingID = Billings.BillingID
                	JOIN Registrations ON Billings.RegistrationID = Registrations.RegistrationID
                		JOIN Patients ON Registrations.PatientID = Patients.PatientID
                WHERE
                    (Patients.LastName LIKE '%{name}%' OR Patients.FirstName LIKE '%{name}%'
                        OR Patients.MiddleName LIKE '%{name}%')
                    {(searchDate ? $"AND ('{dateFrom}' < Payments.DateTime " +
                        $"AND Payments.DateTime < '{dateTo} 23:59:59')" : "")}
                ORDER BY Payments.DateTime DESC;
                """;
            List<string[]> table = Database.Query(query);

            dataGridView_Payments.Rows.Clear();
            if (table[0][0] != string.Empty)
            for (int i = 0; i < table.Count; i++)
            {
                table[i][2] = DateTime.Parse(table[i][2]).ToString("MM/dd/yyyy hh:mm:ss tt");
                table[i][3] = Program.GetPesoAmount(table[i][3]);
                table[i][4] = Program.GetPesoAmount(table[i][4]);
                table[i][5] = Program.GetPesoAmount(table[i][5]);
                dataGridView_Payments.Rows.Add(table[i]);
            }
        }


        // EVENTS
        private void ViewPaymentsPage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
                LoadPaymentsPage();
        }

        private void button_Search_Click(object sender, EventArgs e)
        {
            LoadPaymentsPage();
        }

        private void button_Clear_Click(object sender, EventArgs e)
        {
            textBox_SearchName.Text = string.Empty;
            checkBox_Date.Checked = false;
            LoadPaymentsPage();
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

        private void dataGridView_Payments_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            (HomeForm.Instance.Pages[Page.InfoPaymentPage] as InfoPaylogPage)
                 .PaymentID = dataGridView_Payments.Rows[e.RowIndex].Cells[0].Value.ToString();
            HomeForm.Instance.ViewPage(Page.InfoPaymentPage);
        }
    }
}
