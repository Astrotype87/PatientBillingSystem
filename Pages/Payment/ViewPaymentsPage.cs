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
    public partial class ViewPaymentsPage : UserControl
    {
        public ViewPaymentsPage()
        {
            InitializeComponent();
        }



        // INFORMATION
        private void LoadPatientsList()
        {
            string name = textBox_SearchName.Text;
            char gender = comboBox_SearchGender.Text[0];
            int minAge = string.IsNullOrEmpty(numericUpDown_MinAge.Text) ? 0 : int.Parse(numericUpDown_MinAge.Text);
            int maxAge = string.IsNullOrEmpty(numericUpDown_MaxAge.Text) ? int.MaxValue : int.Parse(numericUpDown_MaxAge.Text);

            if (minAge > maxAge)
            {
                numericUpDown_MinAge.Text = numericUpDown_MaxAge.Text;
                minAge = maxAge;
            }

            string query = $"""
                SELECT PatientID,
                    LastName + ', ' + FirstName + ' ' + CASE WHEN MiddleName IN (NULL, '') THEN ''
                        ELSE UPPER(SUBSTRING(MiddleName, 1, 1)) + '.' END AS FullName,
                    CASE WHEN Gender = 'M' THEN 'Male'
                        WHEN Gender = 'F' THEN 'Female'
                        WHEN Gender = 'I' THEN 'Intersex'
                        WHEN Gender = 'O' THEN 'Other' END AS Gender,
                    DATEDIFF(MONTH, DateOfBirth, GETDATE()) / 12 -
                        CASE WHEN MONTH(DateOfBirth) = MONTH(GETDATE()) AND DAY(DateOfBirth) > DAY(GETDATE())
                            THEN 1 ELSE 0 END AS Age,
                    (SELECT COUNT(*) FROM Billings WHERE PatientID = Patients.PatientID AND Amount > Paid),
                    (SELECT SUM(Amount - Paid) FROM Billings WHERE PatientID = Patients.PatientID) AS Unpaid
                FROM Patients
                WHERE (LastName LIKE '%{name}%' OR FirstName LIKE '%{name}%' OR MiddleName LIKE '%{name}%')
                	{(gender != 'A' ? $"AND Gender = '{gender}'" : "")}
                	AND ((DATEDIFF(MONTH, DateOfBirth, GETDATE()) / 12 -
                        CASE WHEN MONTH(DateOfBirth) = MONTH(GETDATE()) AND DAY(DateOfBirth) > DAY(GETDATE())
                            THEN 1 ELSE 0 END) >= '{minAge}'
                    AND (DATEDIFF(MONTH, DateOfBirth, GETDATE()) / 12 -
                        CASE WHEN MONTH(DateOfBirth) = MONTH(GETDATE()) AND DAY(DateOfBirth) > DAY(GETDATE())
                            THEN 1 ELSE 0 END) <= '{maxAge}')
                    AND EXISTS(SELECT * FROM Payments WHERE PatientID = Patients.PatientID);
                """;
            List<string[]> table = Database.Query(query);

            dataGridView_Patients.Rows.Clear();
            if (string.IsNullOrEmpty(table[0][0])) return;
            for (int i = 0; i < table.Count; i++)
            {
                dataGridView_Patients.Rows.Add(table[i]);
                dataGridView_Patients.Rows[i].Cells[5].Value = Program.GetPesoAmount(dataGridView_Patients.Rows[i].Cells[5].Value.ToString());
            }
        }





        // EVENTS
        private void ViewPaymentsPage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                comboBox_SearchGender.SelectedItem = comboBox_SearchGender.Items[0];
                LoadPatientsList();
            }
        }

        private void button_Search_Click(object sender, EventArgs e)
        {
            LoadPatientsList();
        }

        private void button_Clear_Click(object sender, EventArgs e)
        {
            textBox_SearchName.Text = string.Empty;
            comboBox_SearchGender.SelectedIndex = 0;
            numericUpDown_MinAge.Text = "0";
            numericUpDown_MaxAge.Text = "100";

            LoadPatientsList();
        }

        private void comboBox_SearchGender_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPatientsList();
        }

        private void dataGridView_Patients_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;
            (HomeForm.Instance.Pages[Page.InfoPaymentPage] as InfoPaymentPage)
                .PatientID = dataGridView_Patients.Rows[e.RowIndex].Cells[0].Value.ToString();
            HomeForm.Instance.ViewPage(Page.InfoPaymentPage);
        }
    }
}
