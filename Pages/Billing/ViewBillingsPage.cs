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
    public partial class ViewBillingsPage : UserControl
    {
        public ViewBillingsPage()
        {
            InitializeComponent();
            comboBox_SearchPayStatus.SelectedIndex = 0;
        }


        // DISPLAY
        private void LoadBillingsList()
        {
            string name = textBox_SearchName.Text;
            string payStatus = comboBox_SearchPayStatus.Text;
            bool searchDate = checkBox_Date.Checked;
            string dateFrom = dateTimePicker_From.Value.ToString("yyyy-MM-dd");
            string dateTo = dateTimePicker_To.Value.ToString("yyyy-MM-dd");

            string query = $"""
                SELECT Billings.BillingID,
                   	Patients.LastName + ', ' + Patients.FirstName + ' ' +
                		CASE WHEN Patients.MiddleName IN (NULL, '') THEN ''
                   	    ELSE UPPER(SUBSTRING(Patients.MiddleName, 1, 1)) + '.' END AS FullName,
                   	CAST(Billings.DateTime AS date) AS Date,
                	CAST(Billings.DateTime AS time) AS Time,
                	Billings.TotalAmount, Billings.TotalPaid, Billings.PaymentStatus
                FROM Billings
                   	JOIN Registrations ON Billings.RegistrationID = Registrations.RegistrationID
                      	JOIN Patients ON Registrations.PatientID = Patients.PatientID
                WHERE
                    (Patients.LastName LIKE '%{name}%' OR Patients.FirstName LIKE '%{name}%'
                        OR Patients.MiddleName LIKE '%{name}%')
                    {(searchDate ? $"AND ('{dateFrom}' < Billings.DateTime " +
                        $"AND Billings.DateTime < '{dateTo} 23:59:59')" : "")}
                    {(payStatus[0] == 'A' ? "" : $"AND PaymentStatus = '{payStatus}'")}
                ORDER BY Billings.DateTime DESC;
                """;

            return; //SKIP
            List<string[]> table = Database.Query(query);

            dataGridView_Billings.Rows.Clear();
            if (table[0][0] != string.Empty)
            for (int i = 0; i < table.Count; i++)
            {
                table[i][2] = DateTime.Parse(table[i][2]).ToString("MMMM dd, yyyy");
                table[i][3] = DateTime.Parse(table[i][3]).ToString("hh:mm:ss tt");
                table[i][4] = Program.GetPesoAmount(table[i][4]);
                table[i][5] = Program.GetPesoAmount(table[i][5]);
                dataGridView_Billings.Rows.Add(table[i]);
            }
        }



        // EVENTS
        private void ViewBillingsPage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                comboBox_SearchPayStatus.SelectedIndex = 0;
                LoadBillingsList();
            }
        }

        private void button_Search_Click(object sender, EventArgs e)
        {
            LoadBillingsList();
        }

        private void button_Clear_Click(object sender, EventArgs e)
        {
            textBox_SearchName.Text = string.Empty;
            comboBox_SearchPayStatus.SelectedIndex = 0;
            checkBox_Date.Checked = false;
            LoadBillingsList();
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
            (HomeForm.Instance.Pages[Page.InfoBillingPage] as InfoBillingPage)
                .BillingID = dataGridView_Billings.Rows[e.RowIndex].Cells[0].Value.ToString();
            HomeForm.Instance.ViewPage(Page.InfoBillingPage);
        }

        private void comboBox_SearchPayStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBillingsList();
        }
    }
}
