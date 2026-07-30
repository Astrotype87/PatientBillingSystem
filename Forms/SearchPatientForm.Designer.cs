namespace PatientBillingSystem.Forms
{
    partial class SearchPatientForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridView_Patients = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button_Select = new System.Windows.Forms.Button();
            this.button_Search = new System.Windows.Forms.Button();
            this.button_Cancel = new System.Windows.Forms.Button();
            this.comboBox_SearchGender = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox_SearchName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.numericUpDown_MaxAge = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown_MinAge = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Patients)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_MaxAge)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_MinAge)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView_Patients
            // 
            this.dataGridView_Patients.AllowUserToAddRows = false;
            this.dataGridView_Patients.AllowUserToDeleteRows = false;
            this.dataGridView_Patients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Patients.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4});
            this.dataGridView_Patients.GridColor = System.Drawing.SystemColors.ControlDarkDark;
            this.dataGridView_Patients.Location = new System.Drawing.Point(12, 98);
            this.dataGridView_Patients.MultiSelect = false;
            this.dataGridView_Patients.Name = "dataGridView_Patients";
            this.dataGridView_Patients.ReadOnly = true;
            this.dataGridView_Patients.RowHeadersVisible = false;
            this.dataGridView_Patients.RowHeadersWidth = 51;
            this.dataGridView_Patients.RowTemplate.Height = 30;
            this.dataGridView_Patients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_Patients.Size = new System.Drawing.Size(776, 329);
            this.dataGridView_Patients.TabIndex = 0;
            this.dataGridView_Patients.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView_Patients_CellMouseDoubleClick);
            // 
            // Column1
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.Column1.DefaultCellStyle = dataGridViewCellStyle4;
            this.Column1.HeaderText = "ID";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 80;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Full Name";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Width = 470;
            // 
            // Column3
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Column3.DefaultCellStyle = dataGridViewCellStyle5;
            this.Column3.HeaderText = "Gender";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 105;
            // 
            // Column4
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Column4.DefaultCellStyle = dataGridViewCellStyle6;
            this.Column4.HeaderText = "Age";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            this.Column4.Width = 75;
            // 
            // button_Select
            // 
            this.button_Select.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Select.Location = new System.Drawing.Point(608, 433);
            this.button_Select.Name = "button_Select";
            this.button_Select.Size = new System.Drawing.Size(180, 40);
            this.button_Select.TabIndex = 5;
            this.button_Select.Text = "SELECT PATIENT";
            this.button_Select.UseVisualStyleBackColor = true;
            this.button_Select.Click += new System.EventHandler(this.button_Select_Click);
            // 
            // button_Search
            // 
            this.button_Search.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Search.Location = new System.Drawing.Point(12, 48);
            this.button_Search.Name = "button_Search";
            this.button_Search.Size = new System.Drawing.Size(100, 40);
            this.button_Search.TabIndex = 5;
            this.button_Search.Text = "SEARCH";
            this.button_Search.UseVisualStyleBackColor = true;
            this.button_Search.Click += new System.EventHandler(this.button_Search_Click);
            // 
            // button_Cancel
            // 
            this.button_Cancel.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Cancel.Location = new System.Drawing.Point(477, 433);
            this.button_Cancel.Name = "button_Cancel";
            this.button_Cancel.Size = new System.Drawing.Size(125, 40);
            this.button_Cancel.TabIndex = 5;
            this.button_Cancel.Text = "CANCEL";
            this.button_Cancel.UseVisualStyleBackColor = true;
            this.button_Cancel.Click += new System.EventHandler(this.button_Cancel_Click);
            // 
            // comboBox_SearchGender
            // 
            this.comboBox_SearchGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_SearchGender.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.comboBox_SearchGender.FormattingEnabled = true;
            this.comboBox_SearchGender.Items.AddRange(new object[] {
            "All",
            "Male",
            "Female",
            "Intersex",
            "Other"});
            this.comboBox_SearchGender.Location = new System.Drawing.Point(462, 50);
            this.comboBox_SearchGender.Name = "comboBox_SearchGender";
            this.comboBox_SearchGender.Size = new System.Drawing.Size(121, 36);
            this.comboBox_SearchGender.TabIndex = 13;
            this.comboBox_SearchGender.SelectedIndexChanged += new System.EventHandler(this.comboBox_SearchGender_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.8F);
            this.label3.Location = new System.Drawing.Point(383, 56);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 25);
            this.label3.TabIndex = 11;
            this.label3.Text = "Gender:";
            // 
            // textBox_SearchName
            // 
            this.textBox_SearchName.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.textBox_SearchName.Location = new System.Drawing.Point(196, 50);
            this.textBox_SearchName.Name = "textBox_SearchName";
            this.textBox_SearchName.Size = new System.Drawing.Size(181, 34);
            this.textBox_SearchName.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.8F);
            this.label2.Location = new System.Drawing.Point(127, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 25);
            this.label2.TabIndex = 12;
            this.label2.Text = "Name:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(12, 14);
            this.label12.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(161, 31);
            this.label12.TabIndex = 58;
            this.label12.Text = "Search Patient";
            // 
            // numericUpDown_MaxAge
            // 
            this.numericUpDown_MaxAge.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.numericUpDown_MaxAge.Location = new System.Drawing.Point(728, 51);
            this.numericUpDown_MaxAge.Name = "numericUpDown_MaxAge";
            this.numericUpDown_MaxAge.Size = new System.Drawing.Size(60, 34);
            this.numericUpDown_MaxAge.TabIndex = 61;
            this.numericUpDown_MaxAge.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // numericUpDown_MinAge
            // 
            this.numericUpDown_MinAge.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.numericUpDown_MinAge.Location = new System.Drawing.Point(643, 51);
            this.numericUpDown_MinAge.Name = "numericUpDown_MinAge";
            this.numericUpDown_MinAge.Size = new System.Drawing.Size(60, 34);
            this.numericUpDown_MinAge.TabIndex = 62;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.8F);
            this.label1.Location = new System.Drawing.Point(706, 56);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(19, 25);
            this.label1.TabIndex = 59;
            this.label1.Text = "-";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10.8F);
            this.label6.Location = new System.Drawing.Point(589, 56);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(48, 25);
            this.label6.TabIndex = 60;
            this.label6.Text = "Age:";
            // 
            // SearchPatientForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 485);
            this.Controls.Add(this.numericUpDown_MaxAge);
            this.Controls.Add(this.numericUpDown_MinAge);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.comboBox_SearchGender);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBox_SearchName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.button_Search);
            this.Controls.Add(this.button_Cancel);
            this.Controls.Add(this.button_Select);
            this.Controls.Add(this.dataGridView_Patients);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "SearchPatientForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Search Patient";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Patients)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_MaxAge)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_MinAge)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView_Patients;
        private System.Windows.Forms.Button button_Select;
        private System.Windows.Forms.Button button_Search;
        private System.Windows.Forms.Button button_Cancel;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.ComboBox comboBox_SearchGender;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox_SearchName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.NumericUpDown numericUpDown_MaxAge;
        private System.Windows.Forms.NumericUpDown numericUpDown_MinAge;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
    }
}