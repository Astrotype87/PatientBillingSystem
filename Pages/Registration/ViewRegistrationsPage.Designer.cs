namespace PatientBillingSystem.Pages
{
    partial class ViewRegistrationsPage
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.numericUpDown_MaxAge = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown_MinAge = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.checkBox_Archived = new System.Windows.Forms.CheckBox();
            this.button_Clear = new System.Windows.Forms.Button();
            this.button_Search = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.comboBox_SearchStatus = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox_SearchName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridView_Patients = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_MaxAge)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_MinAge)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Patients)).BeginInit();
            this.SuspendLayout();
            // 
            // numericUpDown_MaxAge
            // 
            this.numericUpDown_MaxAge.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.numericUpDown_MaxAge.Location = new System.Drawing.Point(833, 47);
            this.numericUpDown_MaxAge.Name = "numericUpDown_MaxAge";
            this.numericUpDown_MaxAge.Size = new System.Drawing.Size(60, 34);
            this.numericUpDown_MaxAge.TabIndex = 17;
            this.numericUpDown_MaxAge.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // numericUpDown_MinAge
            // 
            this.numericUpDown_MinAge.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.numericUpDown_MinAge.Location = new System.Drawing.Point(748, 47);
            this.numericUpDown_MinAge.Name = "numericUpDown_MinAge";
            this.numericUpDown_MinAge.Size = new System.Drawing.Size(60, 34);
            this.numericUpDown_MinAge.TabIndex = 17;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(269, 31);
            this.label1.TabIndex = 16;
            this.label1.Text = "Registration Records List";
            // 
            // checkBox_Archived
            // 
            this.checkBox_Archived.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.checkBox_Archived.AutoSize = true;
            this.checkBox_Archived.Font = new System.Drawing.Font("Segoe UI", 10.8F);
            this.checkBox_Archived.Location = new System.Drawing.Point(929, 51);
            this.checkBox_Archived.Name = "checkBox_Archived";
            this.checkBox_Archived.Size = new System.Drawing.Size(103, 29);
            this.checkBox_Archived.TabIndex = 8;
            this.checkBox_Archived.Text = "Archived";
            this.checkBox_Archived.UseVisualStyleBackColor = true;
            this.checkBox_Archived.CheckedChanged += new System.EventHandler(this.checkBox_Archived_CheckedChanged);
            // 
            // button_Clear
            // 
            this.button_Clear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_Clear.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold);
            this.button_Clear.Location = new System.Drawing.Point(1127, 44);
            this.button_Clear.Name = "button_Clear";
            this.button_Clear.Size = new System.Drawing.Size(100, 40);
            this.button_Clear.TabIndex = 5;
            this.button_Clear.Text = "CLEAR";
            this.button_Clear.UseVisualStyleBackColor = true;
            this.button_Clear.Click += new System.EventHandler(this.button_Clear_Click);
            // 
            // button_Search
            // 
            this.button_Search.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold);
            this.button_Search.Location = new System.Drawing.Point(3, 44);
            this.button_Search.Name = "button_Search";
            this.button_Search.Size = new System.Drawing.Size(100, 40);
            this.button_Search.TabIndex = 0;
            this.button_Search.Text = "SEARCH";
            this.button_Search.UseVisualStyleBackColor = true;
            this.button_Search.Click += new System.EventHandler(this.button_Search_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.numericUpDown_MaxAge);
            this.panel1.Controls.Add(this.numericUpDown_MinAge);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.checkBox_Archived);
            this.panel1.Controls.Add(this.button_Clear);
            this.panel1.Controls.Add(this.comboBox_SearchStatus);
            this.panel1.Controls.Add(this.button_Search);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.textBox_SearchName);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(16, 16);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1230, 90);
            this.panel1.TabIndex = 7;
            // 
            // comboBox_SearchStatus
            // 
            this.comboBox_SearchStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_SearchStatus.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.comboBox_SearchStatus.FormattingEnabled = true;
            this.comboBox_SearchStatus.Items.AddRange(new object[] {
            "All",
            "Male",
            "Female",
            "Intersex",
            "Other"});
            this.comboBox_SearchStatus.Location = new System.Drawing.Point(567, 46);
            this.comboBox_SearchStatus.Name = "comboBox_SearchStatus";
            this.comboBox_SearchStatus.Size = new System.Drawing.Size(121, 36);
            this.comboBox_SearchStatus.TabIndex = 4;
            this.comboBox_SearchStatus.SelectedIndexChanged += new System.EventHandler(this.comboBox_SearchGender_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.8F);
            this.label5.Location = new System.Drawing.Point(811, 52);
            this.label5.Margin = new System.Windows.Forms.Padding(0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(19, 25);
            this.label5.TabIndex = 2;
            this.label5.Text = "-";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.8F);
            this.label4.Location = new System.Drawing.Point(694, 52);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(48, 25);
            this.label4.TabIndex = 2;
            this.label4.Text = "Age:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.8F);
            this.label3.Location = new System.Drawing.Point(497, 52);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Status:";
            // 
            // textBox_SearchName
            // 
            this.textBox_SearchName.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.textBox_SearchName.Location = new System.Drawing.Point(182, 46);
            this.textBox_SearchName.Name = "textBox_SearchName";
            this.textBox_SearchName.Size = new System.Drawing.Size(300, 34);
            this.textBox_SearchName.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.8F);
            this.label2.Location = new System.Drawing.Point(113, 52);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = "Name:";
            // 
            // dataGridView_Patients
            // 
            this.dataGridView_Patients.AllowUserToAddRows = false;
            this.dataGridView_Patients.AllowUserToDeleteRows = false;
            this.dataGridView_Patients.AllowUserToResizeRows = false;
            this.dataGridView_Patients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Patients.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5,
            this.Column6,
            this.Column7});
            this.dataGridView_Patients.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView_Patients.Location = new System.Drawing.Point(16, 106);
            this.dataGridView_Patients.MultiSelect = false;
            this.dataGridView_Patients.Name = "dataGridView_Patients";
            this.dataGridView_Patients.ReadOnly = true;
            this.dataGridView_Patients.RowHeadersVisible = false;
            this.dataGridView_Patients.RowHeadersWidth = 51;
            this.dataGridView_Patients.RowTemplate.Height = 30;
            this.dataGridView_Patients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_Patients.Size = new System.Drawing.Size(1230, 618);
            this.dataGridView_Patients.TabIndex = 6;
            this.dataGridView_Patients.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView_Patients_CellMouseDoubleClick);
            // 
            // Column1
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.Column1.DefaultCellStyle = dataGridViewCellStyle6;
            this.Column1.HeaderText = "ID";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 70;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Full Name";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Width = 300;
            // 
            // Column3
            // 
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Column3.DefaultCellStyle = dataGridViewCellStyle7;
            this.Column3.HeaderText = "Gender";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 90;
            // 
            // Column4
            // 
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Column4.DefaultCellStyle = dataGridViewCellStyle8;
            this.Column4.HeaderText = "Age";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            this.Column4.Width = 60;
            // 
            // Column5
            // 
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle9.Format = "MM/dd/yyyy";
            dataGridViewCellStyle9.NullValue = null;
            this.Column5.DefaultCellStyle = dataGridViewCellStyle9;
            this.Column5.HeaderText = "Date Of Birth";
            this.Column5.MinimumWidth = 6;
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            this.Column5.Width = 150;
            // 
            // Column6
            // 
            this.Column6.HeaderText = "Address";
            this.Column6.MinimumWidth = 6;
            this.Column6.Name = "Column6";
            this.Column6.ReadOnly = true;
            this.Column6.Width = 380;
            // 
            // Column7
            // 
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Column7.DefaultCellStyle = dataGridViewCellStyle10;
            this.Column7.HeaderText = "Contact Number";
            this.Column7.MinimumWidth = 6;
            this.Column7.Name = "Column7";
            this.Column7.ReadOnly = true;
            this.Column7.Width = 150;
            // 
            // ViewRegistrationsPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dataGridView_Patients);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "ViewRegistrationsPage";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Size = new System.Drawing.Size(1262, 740);
            this.VisibleChanged += new System.EventHandler(this.ViewRegistrationsPage_VisibleChanged);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_MaxAge)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_MinAge)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Patients)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.NumericUpDown numericUpDown_MaxAge;
        private System.Windows.Forms.NumericUpDown numericUpDown_MinAge;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox checkBox_Archived;
        private System.Windows.Forms.Button button_Clear;
        private System.Windows.Forms.Button button_Search;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox comboBox_SearchStatus;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox_SearchName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridView_Patients;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
    }
}
