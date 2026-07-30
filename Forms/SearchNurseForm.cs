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
    public partial class SearchNurseForm : Form
    {
        public string NurseID { get; private set; } = null;

        public SearchNurseForm()
        {
            InitializeComponent();
            LoadNursesList();
        }

        private void LoadNursesList()
        {
            string name = textBox_SearchName.Text;

            string query = $"""
                SELECT NurseID,
                    LastName + ', ' + FirstName + ' ' + CASE WHEN MiddleName IN (NULL, '') THEN ''
                        ELSE UPPER(SUBSTRING(MiddleName, 1, 1)) + '.' END AS FullName,
                    CASE WHEN Gender = 'M' THEN 'Male'
                        WHEN Gender = 'F' THEN 'Female'
                        WHEN Gender = 'I' THEN 'Intersex'
                        WHEN Gender = 'O' THEN 'Other' END AS Gender
                FROM Nurses
                WHERE (LastName LIKE '%{name}%' OR FirstName LIKE '%{name}%' OR MiddleName LIKE '%{name}%');
                """;
            List<string[]> table = Database.Query(query);

            dataGridView_Nurses.Rows.Clear();
            if (string.IsNullOrEmpty(table[0][0])) return;
            for (int i = 0; i < table.Count; i++)
                dataGridView_Nurses.Rows.Add(table[i]);
        }


        // EVENTS
        private void button_Search_Click(object sender, EventArgs e)
        {
            LoadNursesList();
        }

        private void button_Select_Click(object sender, EventArgs e)
        {
            if (dataGridView_Nurses.SelectedRows.Count <= 0) return;
            NurseID = dataGridView_Nurses.SelectedRows[0].Cells[0].Value.ToString();
            this.Close();
        }

        private void button_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView_Nurses_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;
            NurseID = dataGridView_Nurses.Rows[e.RowIndex].Cells[0].Value.ToString();
            this.Close();
        }


    }
}
