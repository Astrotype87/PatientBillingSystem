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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void button_Login_Click(object sender, EventArgs e)
        {
            string inputUser = textBox_Username.Text.Trim();
            string inputPass = textBox_Password.Text.Trim();

            if (inputUser == string.Empty)
            {
                label_Username.Text = "Username *";
                return;
            }

            string query = $"SELECT * FROM Accounts WHERE Username = '{inputUser}'";
            string[] accountRow = Database.Query(query)[0];

            if (accountRow[0] == string.Empty || inputPass == string.Empty)
            {
                if (accountRow[0] == string.Empty) label_Username.Text = "Username (does not exist)";
                if (inputPass == string.Empty) label_Password.Text = "Password *";
                return;
            }

            if (inputPass == accountRow[1])
            {
                switch (accountRow[2])
                {
                    case "ADM": Program.AccountMode = AccountMode.Administrator; break;
                    case "REG": Program.AccountMode = AccountMode.Registrar; break;
                    case "NUR": Program.AccountMode = AccountMode.Nurse; break;
                    case "DOC": Program.AccountMode = AccountMode.Doctor; break;
                    case "CAS": Program.AccountMode = AccountMode.Cashier; break;
                    case "PAT": Program.AccountMode = AccountMode.Patient; break;
                    default: Program.AccountMode = AccountMode.Administrator; break;
                }
                Program.LoggedUsername = accountRow[0];

                MessageBox.Show($"Logged in as {Program.AccountMode}.", "Login Successful");

                HomeForm homeForm = new HomeForm();
                this.Hide();
                homeForm.ShowDialog();
                this.Close();
            }
            else
            {
                label_Password.Text = "Password (incorrect)";
            }
        }

        private void button_Close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void textBox_Username_TextChanged(object sender, EventArgs e)
        {
            label_Username.Text = "Username";
        }

        private void textBox_Password_TextChanged(object sender, EventArgs e)
        {
            label_Password.Text = "Password";
        }

    }
}
//Astrotype ^_^