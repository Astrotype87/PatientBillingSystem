using PatientBillingSystem.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PatientBillingSystem.Pages
{
    public partial class ViewAppointmentsPage : UserControl
    {
        public ViewAppointmentsPage()
        {
            InitializeComponent();
        }

        // INFORMATION
        private void LoadAppointmentsList()
        {
            string name = textBox_SearchName.Text;
            string status = comboBox_SearchStatus.Text;
            bool searchDate = checkBox_Date.Checked;
            string dateFrom = dateTimePicker_From.Value.ToString("yyyy-MM-dd");
            string dateTo = dateTimePicker_To.Value.ToString("yyyy-MM-dd");

            string query = $"""
                SELECT AppointmentID,
                	p.LastName + ', ' + p.FirstName + ' ' + CASE WHEN p.MiddleName IN (NULL, '') THEN ''
                        ELSE UPPER(SUBSTRING(p.MiddleName, 1, 1)) + '.' END AS PatientName,
                    'Dr. ' + d.LastName + ', ' + d.FirstName + ' ' + CASE WHEN d.MiddleName IN (NULL, '') THEN ''
                        ELSE UPPER(SUBSTRING(d.MiddleName, 1, 1)) + '.' END AS DoctorName,
                	a.Date, a.Time, a.Status
                FROM Appointments a
                	LEFT JOIN Patients p ON a.PatientID = p.PatientID
                	LEFT JOIN Doctors d ON a.DoctorID = d.DoctorID
                WHERE
                	(p.LastName LIKE '%{name}%' OR d.LastName LIKE '%{name}%'
                		OR p.FirstName LIKE '%{name}%' OR d.FirstName LIKE '%{name}%'
                		OR p.MiddleName LIKE '%{name}%' OR d.MiddleName LIKE '%{name}%')
                    {(searchDate
                        ? $"AND a.Date BETWEEN '{dateFrom}' and '{dateTo}'"
                        : "")}
                    {(status != "All"
                        ? $"AND Status = '{status}'"
                        : "")}
                ORDER BY a.Date DESC, a.Time ASC
                """;
            List<string[]> table = Database.Query(query);

            dataGridView_Appointments.Rows.Clear();
            if (string.IsNullOrEmpty(table[0][0])) return;
            for (int i = 0; i < table.Count; i++)
            {
                if (!string.IsNullOrEmpty(table[i][3]))
                    table[i][3] = DateTime.Parse(table[i][3]).ToString("MMMM dd, yyyy");
                if (!string.IsNullOrEmpty(table[i][4]))
                    table[i][4] = DateTime.Parse(table[i][4]).ToString("hh:mm tt");
                dataGridView_Appointments.Rows.Add(table[i]);
            }
        }


        // EVENTS
        private void dataGridView_Appointments_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                comboBox_SearchStatus.SelectedIndex = 0;
                checkBox_Date.Checked = false;
                LoadAppointmentsList();
            }
        }

        private void button_Search_Click(object sender, EventArgs e)
        {
            LoadAppointmentsList();
        }

        private void button_Clear_Click(object sender, EventArgs e)
        {
            textBox_SearchName.Text = string.Empty;
            comboBox_SearchStatus.SelectedIndex = 0;
            checkBox_Date.Checked = false;
            LoadAppointmentsList();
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

        private void dataGridView_Appointments_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            HomeForm.Instance.ViewPage(Page.InfoAppointmentPage);

            if (e.RowIndex < 0) return;
            (HomeForm.Instance.Pages[Page.InfoAppointmentPage] as InfoAppointmentPage)
                .SetInfoState(dataGridView_Appointments.Rows[e.RowIndex].Cells[0].Value.ToString());
        }

        private void comboBox_SearchStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAppointmentsList();
        }
    }
}
