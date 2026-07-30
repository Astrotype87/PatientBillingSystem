namespace PatientBillingSystem.Pages
{
    partial class ViewDoctorsPage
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
            this.button_Confirm = new System.Windows.Forms.Button();
            this.comboBox_Gender = new System.Windows.Forms.ComboBox();
            this.button_Delete = new System.Windows.Forms.Button();
            this.button_EditDisc = new System.Windows.Forms.Button();
            this.button_NewAddUpdate = new System.Windows.Forms.Button();
            this.label_AddEditNurse = new System.Windows.Forms.Label();
            this.textBox_MiddleName = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.textBox_FirstName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_DoctorID = new System.Windows.Forms.TextBox();
            this.textBox_LastName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView_Doctors = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label4 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.textBox_Specialization = new System.Windows.Forms.TextBox();
            this.button_SearchSpecialization = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Doctors)).BeginInit();
            this.SuspendLayout();
            // 
            // button_Confirm
            // 
            this.button_Confirm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button_Confirm.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Confirm.Location = new System.Drawing.Point(968, 661);
            this.button_Confirm.Name = "button_Confirm";
            this.button_Confirm.Size = new System.Drawing.Size(275, 60);
            this.button_Confirm.TabIndex = 9;
            this.button_Confirm.Text = "OK";
            this.button_Confirm.UseVisualStyleBackColor = true;
            this.button_Confirm.Click += new System.EventHandler(this.button_Confirm_Click);
            // 
            // comboBox_Gender
            // 
            this.comboBox_Gender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_Gender.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_Gender.FormattingEnabled = true;
            this.comboBox_Gender.Items.AddRange(new object[] {
            "MALE",
            "FEMALE",
            "INTERSEX",
            "OTHER"});
            this.comboBox_Gender.Location = new System.Drawing.Point(739, 405);
            this.comboBox_Gender.Name = "comboBox_Gender";
            this.comboBox_Gender.Size = new System.Drawing.Size(504, 36);
            this.comboBox_Gender.TabIndex = 4;
            // 
            // button_Delete
            // 
            this.button_Delete.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Delete.Location = new System.Drawing.Point(870, 547);
            this.button_Delete.Name = "button_Delete";
            this.button_Delete.Size = new System.Drawing.Size(125, 39);
            this.button_Delete.TabIndex = 7;
            this.button_Delete.Text = "DELETE";
            this.button_Delete.UseVisualStyleBackColor = true;
            this.button_Delete.Click += new System.EventHandler(this.button_Delete_Click);
            // 
            // button_EditDisc
            // 
            this.button_EditDisc.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_EditDisc.Location = new System.Drawing.Point(739, 547);
            this.button_EditDisc.Name = "button_EditDisc";
            this.button_EditDisc.Size = new System.Drawing.Size(125, 39);
            this.button_EditDisc.TabIndex = 6;
            this.button_EditDisc.Text = "EDIT / DISC";
            this.button_EditDisc.UseVisualStyleBackColor = true;
            this.button_EditDisc.Click += new System.EventHandler(this.button_EditDisc_Click);
            // 
            // button_NewAddUpdate
            // 
            this.button_NewAddUpdate.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_NewAddUpdate.Location = new System.Drawing.Point(1043, 547);
            this.button_NewAddUpdate.Name = "button_NewAddUpdate";
            this.button_NewAddUpdate.Size = new System.Drawing.Size(200, 39);
            this.button_NewAddUpdate.TabIndex = 8;
            this.button_NewAddUpdate.Text = "NEW / ADD / UPDATE";
            this.button_NewAddUpdate.UseVisualStyleBackColor = true;
            this.button_NewAddUpdate.Click += new System.EventHandler(this.button_NewAddUpdate_Click);
            // 
            // label_AddEditNurse
            // 
            this.label_AddEditNurse.AutoSize = true;
            this.label_AddEditNurse.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_AddEditNurse.Location = new System.Drawing.Point(733, 70);
            this.label_AddEditNurse.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label_AddEditNurse.Name = "label_AddEditNurse";
            this.label_AddEditNurse.Size = new System.Drawing.Size(222, 31);
            this.label_AddEditNurse.TabIndex = 76;
            this.label_AddEditNurse.Text = "Create / Edit Doctor";
            // 
            // textBox_MiddleName
            // 
            this.textBox_MiddleName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_MiddleName.Location = new System.Drawing.Point(739, 321);
            this.textBox_MiddleName.Name = "textBox_MiddleName";
            this.textBox_MiddleName.Size = new System.Drawing.Size(504, 34);
            this.textBox_MiddleName.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(737, 290);
            this.label6.Margin = new System.Windows.Forms.Padding(3);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(119, 25);
            this.label6.TabIndex = 72;
            this.label6.Text = "Middle Name";
            // 
            // textBox_FirstName
            // 
            this.textBox_FirstName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_FirstName.Location = new System.Drawing.Point(739, 235);
            this.textBox_FirstName.Name = "textBox_FirstName";
            this.textBox_FirstName.Size = new System.Drawing.Size(504, 34);
            this.textBox_FirstName.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(737, 204);
            this.label2.Margin = new System.Windows.Forms.Padding(3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 25);
            this.label2.TabIndex = 71;
            this.label2.Text = "First Name";
            // 
            // textBox_DoctorID
            // 
            this.textBox_DoctorID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_DoctorID.Location = new System.Drawing.Point(1136, 91);
            this.textBox_DoctorID.Name = "textBox_DoctorID";
            this.textBox_DoctorID.ReadOnly = true;
            this.textBox_DoctorID.Size = new System.Drawing.Size(104, 34);
            this.textBox_DoctorID.TabIndex = 75;
            // 
            // textBox_LastName
            // 
            this.textBox_LastName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_LastName.Location = new System.Drawing.Point(739, 151);
            this.textBox_LastName.Name = "textBox_LastName";
            this.textBox_LastName.Size = new System.Drawing.Size(504, 34);
            this.textBox_LastName.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(1038, 97);
            this.label5.Margin = new System.Windows.Forms.Padding(3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(94, 25);
            this.label5.TabIndex = 73;
            this.label5.Text = "Doctor ID:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(737, 374);
            this.label3.Margin = new System.Windows.Forms.Padding(3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 25);
            this.label3.TabIndex = 70;
            this.label3.Text = "Gender";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(13, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(138, 31);
            this.label1.TabIndex = 69;
            this.label1.Text = "Doctors List";
            // 
            // dataGridView_Doctors
            // 
            this.dataGridView_Doctors.AllowUserToAddRows = false;
            this.dataGridView_Doctors.AllowUserToDeleteRows = false;
            this.dataGridView_Doctors.AllowUserToResizeRows = false;
            this.dataGridView_Doctors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Doctors.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4});
            this.dataGridView_Doctors.Location = new System.Drawing.Point(19, 70);
            this.dataGridView_Doctors.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridView_Doctors.Name = "dataGridView_Doctors";
            this.dataGridView_Doctors.ReadOnly = true;
            this.dataGridView_Doctors.RowHeadersVisible = false;
            this.dataGridView_Doctors.RowHeadersWidth = 51;
            this.dataGridView_Doctors.RowTemplate.Height = 30;
            this.dataGridView_Doctors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_Doctors.Size = new System.Drawing.Size(708, 650);
            this.dataGridView_Doctors.TabIndex = 68;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Doctor ID";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 110;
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
            this.Column3.HeaderText = "Gender";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 90;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "Specialization";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            this.Column4.Width = 180;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(737, 120);
            this.label4.Margin = new System.Windows.Forms.Padding(3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(95, 25);
            this.label4.TabIndex = 74;
            this.label4.Text = "Last Name";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(737, 458);
            this.label7.Margin = new System.Windows.Forms.Padding(3);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(119, 25);
            this.label7.TabIndex = 72;
            this.label7.Text = "Specialization";
            // 
            // textBox_Specialization
            // 
            this.textBox_Specialization.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Specialization.Location = new System.Drawing.Point(739, 489);
            this.textBox_Specialization.Name = "textBox_Specialization";
            this.textBox_Specialization.ReadOnly = true;
            this.textBox_Specialization.Size = new System.Drawing.Size(361, 34);
            this.textBox_Specialization.TabIndex = 5;
            // 
            // button_SearchSpecialization
            // 
            this.button_SearchSpecialization.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_SearchSpecialization.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_SearchSpecialization.Location = new System.Drawing.Point(1106, 488);
            this.button_SearchSpecialization.Name = "button_SearchSpecialization";
            this.button_SearchSpecialization.Size = new System.Drawing.Size(137, 39);
            this.button_SearchSpecialization.TabIndex = 104;
            this.button_SearchSpecialization.Text = "SELECT";
            this.button_SearchSpecialization.UseVisualStyleBackColor = true;
            this.button_SearchSpecialization.Click += new System.EventHandler(this.button_SearchSpecialization_Click);
            // 
            // ViewDoctorsPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.button_SearchSpecialization);
            this.Controls.Add(this.button_Confirm);
            this.Controls.Add(this.comboBox_Gender);
            this.Controls.Add(this.button_Delete);
            this.Controls.Add(this.button_EditDisc);
            this.Controls.Add(this.button_NewAddUpdate);
            this.Controls.Add(this.label_AddEditNurse);
            this.Controls.Add(this.textBox_Specialization);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.textBox_MiddleName);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.textBox_FirstName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox_DoctorID);
            this.Controls.Add(this.textBox_LastName);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView_Doctors);
            this.Controls.Add(this.label4);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "ViewDoctorsPage";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Size = new System.Drawing.Size(1262, 740);
            this.VisibleChanged += new System.EventHandler(this.ViewDoctorsPage_VisibleChanged);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Doctors)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button_Confirm;
        private System.Windows.Forms.ComboBox comboBox_Gender;
        private System.Windows.Forms.Button button_Delete;
        private System.Windows.Forms.Button button_EditDisc;
        private System.Windows.Forms.Button button_NewAddUpdate;
        private System.Windows.Forms.Label label_AddEditNurse;
        private System.Windows.Forms.TextBox textBox_MiddleName;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBox_FirstName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox_DoctorID;
        private System.Windows.Forms.TextBox textBox_LastName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView_Doctors;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBox_Specialization;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.Button button_SearchSpecialization;
    }
}
