using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PatientBillingSystem.Forms
{
    public partial class SearchDoctorForm : Form
    {
        public string DoctorID { get; private set; } = null;

        public SearchDoctorForm()
        {
            InitializeComponent();
            LoadDoctorsList();
        }

        private void LoadDoctorsList()
        {
            string name = textBox_SearchName.Text;
            string specialization = textBox_SearchSpecialization.Text;

            string query = $"""
                SELECT DoctorID,
                    LastName + ', ' + FirstName + ' ' + CASE WHEN MiddleName IN (NULL, '') THEN ''
                        ELSE UPPER(SUBSTRING(MiddleName, 1, 1)) + '.' END AS FullName,
                    CASE WHEN Gender = 'M' THEN 'Male'
                        WHEN Gender = 'F' THEN 'Female'
                        WHEN Gender = 'I' THEN 'Intersex'
                        WHEN Gender = 'O' THEN 'Other' END AS Gender,
                    s.SpecialtyName
                FROM Doctors d
                    JOIN Specialties s ON d.SpecialtyCode = s.SpecialtyCode
                WHERE (LastName LIKE '%{name}%' OR FirstName LIKE '%{name}%' OR MiddleName LIKE '%{name}%')
                    AND (s.SpecialtyName LIKE '%{specialization}%')
                """;
            List<string[]> table = Database.Query(query);

            dataGridView_Doctors.Rows.Clear();
            if (string.IsNullOrEmpty(table[0][0])) return;
            for (int i = 0; i < table.Count; i++)
                dataGridView_Doctors.Rows.Add(table[i]);
        }


        // EVENTS
        private void button_Search_Click(object sender, EventArgs e)
        {
            LoadDoctorsList();
        }

        private void button_Select_Click(object sender, EventArgs e)
        {
            if (dataGridView_Doctors.SelectedRows.Count <= 0) return;
            DoctorID = dataGridView_Doctors.SelectedRows[0].Cells[0].Value.ToString();
            this.Close();
        }

        private void button_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView_Doctors_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DoctorID = dataGridView_Doctors.Rows[e.RowIndex].Cells[0].Value.ToString();
            this.Close();
        }
    }
}
