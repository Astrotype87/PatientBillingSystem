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
    public partial class SearchSpecialtyForm : Form
    {
        public string SpecialtyCode { get; private set; } = null;

        public SearchSpecialtyForm()
        {
            InitializeComponent();
            LoadSpecialtiesList();
        }


        // INFORMATION
        private void LoadSpecialtiesList()
        {
            string name = textBox_SearchName.Text;

            string query = $"""
                SELECT
                	s.SpecialtyCode,
                	s.SpecialtyName,
                	s.Description,
                	COUNT(d.DoctorID) AS Doctors,
                	s.SortID
                FROM Specialties s
                	LEFT JOIN Doctors d ON s.SpecialtyCode = d.SpecialtyCode
                WHERE (s.SpecialtyCode LIKE '%{name}%' OR s.SpecialtyName LIKE '%{name}%' OR s.Description LIKE '%{name}%')
                GROUP BY s.SpecialtyCode, s.SpecialtyName, s.Description, s.SortID
                ORDER BY s.SortID
                """;
            List<string[]> table = Database.Query(query);

            dataGridView_Specialties.Rows.Clear();
            if (string.IsNullOrEmpty(table[0][0])) return;
            for (int i = 0; i < table.Count; i++)
            {
                dataGridView_Specialties.Rows.Add(table[i]);
            }
        }




        // EVENTS
        private void button_Search_Click(object sender, EventArgs e)
        {
            LoadSpecialtiesList();
        }

        private void button_Select_Click(object sender, EventArgs e)
        {
            if (dataGridView_Specialties.SelectedRows.Count <= 0) return;
            SpecialtyCode = dataGridView_Specialties.SelectedRows[0].Cells[0].Value.ToString();
            this.Close();
        }

        private void button_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView_Specialties_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;
            SpecialtyCode = dataGridView_Specialties.Rows[e.RowIndex].Cells[0].Value.ToString();
            this.Close();
        }
    }
}
