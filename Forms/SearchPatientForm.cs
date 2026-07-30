using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PatientBillingSystem.Forms
{
    public partial class SearchPatientForm : Form
    {
        public string PatientID { get; private set; } = null;

        public SearchPatientForm()
        {
            InitializeComponent();
            comboBox_SearchGender.SelectedIndex = 0;
            LoadPatientsList();
        }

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
                            THEN 1 ELSE 0 END AS Age
                FROM Patients
                WHERE (LastName LIKE '%{name}%' OR FirstName LIKE '%{name}%' OR MiddleName LIKE '%{name}%')
                   	{(gender != 'A' ? $"AND Gender = '{gender}'" : "")}
                   	AND ((DATEDIFF(MONTH, DateOfBirth, GETDATE()) / 12 -
                        CASE WHEN MONTH(DateOfBirth) = MONTH(GETDATE()) AND DAY(DateOfBirth) > DAY(GETDATE())
                            THEN 1 ELSE 0 END) >= '{minAge}'
                    AND (DATEDIFF(MONTH, DateOfBirth, GETDATE()) / 12 -
                        CASE WHEN MONTH(DateOfBirth) = MONTH(GETDATE()) AND DAY(DateOfBirth) > DAY(GETDATE())
                            THEN 1 ELSE 0 END) <= '{maxAge}');
                """;
            List<string[]> table = Database.Query(query);

            // Code written by Dave Laurence Tolentino - 06/15/2024
            dataGridView_Patients.Rows.Clear();
            if (string.IsNullOrEmpty(table[0][0])) return;
            for (int i = 0; i < table.Count; i++)
                dataGridView_Patients.Rows.Add(table[i]);
        }


        // EVENTS
        private void button_Search_Click(object sender, EventArgs e)
        {
            LoadPatientsList();
        }

        private void button_Select_Click(object sender, EventArgs e)
        {
            if (dataGridView_Patients.SelectedRows.Count <= 0) return;
            PatientID = dataGridView_Patients.SelectedRows[0].Cells[0].Value.ToString();
            this.Close();
        }

        private void button_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView_Patients_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;
            PatientID = dataGridView_Patients.Rows[e.RowIndex].Cells[0].Value.ToString();
            this.Close();
        }

        private void comboBox_SearchGender_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPatientsList();
        }
    }
}
