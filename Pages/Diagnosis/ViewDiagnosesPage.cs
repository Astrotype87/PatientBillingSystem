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
    public partial class ViewDiagnosesPage : UserControl
    {
        public ViewDiagnosesPage()
        {
            InitializeComponent();
        }


        // INFORMATION
        private void LoadDiagnosesPage()
        {
            string name = textBox_SearchName.Text;
            bool searchDate = checkBox_Date.Checked;
            string dateFrom = dateTimePicker_From.Value.ToString("yyyy-MM-dd");
            string dateTo = dateTimePicker_To.Value.ToString("yyyy-MM-dd");

            string query = $"""
                SELECT Diagnoses.DiagnosisID,
                   	Patients.LastName + ', ' + Patients.FirstName + ' ' +
                        CASE WHEN Patients.MiddleName IN (NULL, '') THEN ''
                        ELSE UPPER(SUBSTRING(Patients.MiddleName, 1, 1)) + '.' END AS 'Patient',
                   	Doctors.LastName + ', ' + Doctors.FirstName + ' ' + CASE WHEN Doctors.MiddleName IN (NULL, '') THEN ''
                        ELSE UPPER(SUBSTRING(Doctors.MiddleName, 1, 1)) + '.' END AS 'Patient',
                   	Diagnoses.DiagnosisDateTime, DiagnosisCategories.CategoryName, Diagnoses.Condition
                FROM Diagnoses
                   	JOIN Patients ON Diagnoses.PatientID = Patients.PatientID
                   	JOIN Doctors ON Diagnoses.DoctorID = Doctors.DoctorID 
                	JOIN DiagnosisCategories ON Diagnoses.CategoryCode = DiagnosisCategories.CategoryCode
                WHERE (Patients.LastName LIKE '%{name}%' OR Patients.FirstName LIKE '%{name}%'
                	OR Patients.MiddleName LIKE '%{name}%')
                    {(searchDate ? $"AND ('{dateFrom}' < Diagnoses.CheckDateTime " +
                        $"AND Diagnoses.CheckDateTime < '{dateTo} 23:59:59')" : "")};
                """;
            List<string[]> table = Database.Query(query);

            dataGridView_Diagnoses.Rows.Clear();
            if (string.IsNullOrEmpty(table[0][0])) return;
            for (int i = 0; i < table.Count; i++)
            {
                table[i][3] = DateTime.Parse(table[i][3]).ToString("MM/dd/yyyy hh:mm:ss tt");
                dataGridView_Diagnoses.Rows.Add(table[i]);
            }
        }



        // EVENTS
        private void ViewDiagnosesPage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                LoadDiagnosesPage();
            }
        }

        private void button_Search_Click(object sender, EventArgs e)
        {
            LoadDiagnosesPage();
        }

        private void button_Clear_Click(object sender, EventArgs e)
        {
            textBox_SearchName.Text = string.Empty;
            checkBox_Date.Checked = false;
            LoadDiagnosesPage();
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

        private void dataGridView_Diagnoses_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            HomeForm.Instance.ViewPage(Page.InfoDiagnosisPage);

            if (e.RowIndex < 0) return;
            (HomeForm.Instance.Pages[Page.InfoDiagnosisPage] as InfoDiagnosisPage)
                .SetInfoState(dataGridView_Diagnoses.Rows[e.RowIndex].Cells[0].Value.ToString());
        }
    }
}
