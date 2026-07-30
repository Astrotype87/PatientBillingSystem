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
    public partial class ViewVitalsPage : UserControl
    {
        public ViewVitalsPage()
        {
            InitializeComponent();
        }


        // INFORMATION
        private void LoadVitalsList()
        {
            string name = textBox_SearchName.Text;
            bool searchDate = checkBox_Date.Checked;
            string dateFrom = dateTimePicker_From.Value.ToString("yyyy-MM-dd");
            string dateTo = dateTimePicker_To.Value.ToString("yyyy-MM-dd");

            string query = $"""
                SELECT VitalID,
                	Patients.LastName + ', ' + Patients.FirstName + ' ' +
                        CASE WHEN Patients.MiddleName IN (NULL, '') THEN ''
                        ELSE UPPER(SUBSTRING(Patients.MiddleName, 1, 1)) + '.' END AS 'Patient',
                	Nurses.LastName + ', ' + Nurses.FirstName + ' ' + CASE WHEN Nurses.MiddleName IN (NULL, '') THEN ''
                        ELSE UPPER(SUBSTRING(Nurses.MiddleName, 1, 1)) + '.' END AS 'Patient',
                	CAST(Vitals.CheckDateTime AS date) AS Date,
                    CAST(Vitals.CheckDateTime AS time) AS Time,
                	Temperature, PulseRate, BreathingRate, BloodPressure
                FROM Vitals
                	JOIN Patients ON Vitals.PatientID = Patients.PatientID
                	JOIN Nurses ON Vitals.NurseID = Nurses.NurseID
                WHERE (Patients.LastName LIKE '%{name}%' OR Patients.FirstName LIKE '%{name}%'
                	OR Patients.MiddleName LIKE '%{name}%')
                    {(searchDate ? $"AND ('{dateFrom}' < Vitals.CheckDateTime " +
                        $"AND Vitals.CheckDateTime < '{dateTo} 23:59:59')" : "")}
                ORDER BY Vitals.CheckDateTime DESC;
                """;
            List<string[]> table = Database.Query(query);

            dataGridView_Vitals.Rows.Clear();
            if (string.IsNullOrEmpty(table[0][0])) return;
            for (int i = 0; i < table.Count; i++)
            {
                table[i][3] = DateTime.Parse(table[i][3]).ToString("MM/dd/yyyy");
                table[i][4] = DateTime.Parse(table[i][4]).ToString("hh:mm:ss tt");
                dataGridView_Vitals.Rows.Add(table[i]);
            }
        }


        // EVENTS
        private void ViewVitalsPage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                LoadVitalsList();
            }
        }

        private void button_Search_Click(object sender, EventArgs e)
        {
            LoadVitalsList();
        }

        private void button_Clear_Click(object sender, EventArgs e)
        {
            textBox_SearchName.Text = string.Empty;
            checkBox_Date.Checked = false;
            LoadVitalsList();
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

        private void dataGridView_Vitals_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            HomeForm.Instance.ViewPage(Page.InfoVitalsPage);

            if (e.RowIndex < 0) return;
            (HomeForm.Instance.Pages[Page.InfoVitalsPage] as InfoVitalsPage)
                .SetInfoState(dataGridView_Vitals.Rows[e.RowIndex].Cells[0].Value.ToString());
        }


    }
}
