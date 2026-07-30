namespace PatientBillingSystem.Pages
{
    partial class InfoVitalsPage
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
            this.button_Cancel = new System.Windows.Forms.Button();
            this.button_Confirm = new System.Windows.Forms.Button();
            this.button_SearchNurse = new System.Windows.Forms.Button();
            this.button_SearchPatient = new System.Windows.Forms.Button();
            this.dateTimePicker_CheckDateTime = new System.Windows.Forms.DateTimePicker();
            this.label8 = new System.Windows.Forms.Label();
            this.textBox_PatientID = new System.Windows.Forms.TextBox();
            this.textBox_Gender = new System.Windows.Forms.TextBox();
            this.textBox_Age = new System.Windows.Forms.TextBox();
            this.textBox_PatientName = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label_Title = new System.Windows.Forms.Label();
            this.textBox_Temperature = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox_PulseRate = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.textBox_BreathingRate = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.textBox_BloodPressure = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.textBox_NurseName = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.textBox_NurseID = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox_VitalID = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // button_Cancel
            // 
            this.button_Cancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button_Cancel.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Cancel.Location = new System.Drawing.Point(617, 641);
            this.button_Cancel.Name = "button_Cancel";
            this.button_Cancel.Size = new System.Drawing.Size(300, 60);
            this.button_Cancel.TabIndex = 54;
            this.button_Cancel.Text = "CANCEL / EDIT / DISCARD";
            this.button_Cancel.UseVisualStyleBackColor = true;
            this.button_Cancel.Click += new System.EventHandler(this.button_Cancel_Click);
            // 
            // button_Confirm
            // 
            this.button_Confirm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button_Confirm.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Confirm.Location = new System.Drawing.Point(923, 641);
            this.button_Confirm.Name = "button_Confirm";
            this.button_Confirm.Size = new System.Drawing.Size(300, 60);
            this.button_Confirm.TabIndex = 53;
            this.button_Confirm.Text = "SUBMIT / OK / UPDATE";
            this.button_Confirm.UseVisualStyleBackColor = true;
            this.button_Confirm.Click += new System.EventHandler(this.button_Confirm_Click);
            // 
            // button_SearchNurse
            // 
            this.button_SearchNurse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_SearchNurse.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_SearchNurse.Location = new System.Drawing.Point(725, 165);
            this.button_SearchNurse.Name = "button_SearchNurse";
            this.button_SearchNurse.Size = new System.Drawing.Size(200, 39);
            this.button_SearchNurse.TabIndex = 55;
            this.button_SearchNurse.Text = "SEARCH NURSE";
            this.button_SearchNurse.UseVisualStyleBackColor = true;
            this.button_SearchNurse.Click += new System.EventHandler(this.button_SearchNurse_Click);
            // 
            // button_SearchPatient
            // 
            this.button_SearchPatient.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_SearchPatient.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_SearchPatient.Location = new System.Drawing.Point(23, 165);
            this.button_SearchPatient.Name = "button_SearchPatient";
            this.button_SearchPatient.Size = new System.Drawing.Size(200, 39);
            this.button_SearchPatient.TabIndex = 56;
            this.button_SearchPatient.Text = "SEARCH PATIENT";
            this.button_SearchPatient.UseVisualStyleBackColor = true;
            this.button_SearchPatient.Click += new System.EventHandler(this.button_SearchPatient_Click);
            // 
            // dateTimePicker_CheckDateTime
            // 
            this.dateTimePicker_CheckDateTime.CalendarFont = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker_CheckDateTime.CustomFormat = "MMMM dd, yyyy  -  hh:mm:ss tt";
            this.dateTimePicker_CheckDateTime.Enabled = false;
            this.dateTimePicker_CheckDateTime.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker_CheckDateTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker_CheckDateTime.Location = new System.Drawing.Point(23, 499);
            this.dateTimePicker_CheckDateTime.Name = "dateTimePicker_CheckDateTime";
            this.dateTimePicker_CheckDateTime.Size = new System.Drawing.Size(485, 34);
            this.dateTimePicker_CheckDateTime.TabIndex = 69;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(21, 468);
            this.label8.Margin = new System.Windows.Forms.Padding(3);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(163, 25);
            this.label8.TabIndex = 68;
            this.label8.Text = "Check Date && Time";
            // 
            // textBox_PatientID
            // 
            this.textBox_PatientID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_PatientID.Location = new System.Drawing.Point(23, 125);
            this.textBox_PatientID.Name = "textBox_PatientID";
            this.textBox_PatientID.ReadOnly = true;
            this.textBox_PatientID.Size = new System.Drawing.Size(127, 34);
            this.textBox_PatientID.TabIndex = 65;
            this.textBox_PatientID.Text = "12";
            this.textBox_PatientID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // textBox_Gender
            // 
            this.textBox_Gender.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Gender.Location = new System.Drawing.Point(533, 125);
            this.textBox_Gender.Name = "textBox_Gender";
            this.textBox_Gender.ReadOnly = true;
            this.textBox_Gender.Size = new System.Drawing.Size(100, 34);
            this.textBox_Gender.TabIndex = 63;
            this.textBox_Gender.Text = "Male";
            this.textBox_Gender.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox_Age
            // 
            this.textBox_Age.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Age.Location = new System.Drawing.Point(639, 125);
            this.textBox_Age.Name = "textBox_Age";
            this.textBox_Age.ReadOnly = true;
            this.textBox_Age.Size = new System.Drawing.Size(80, 34);
            this.textBox_Age.TabIndex = 64;
            this.textBox_Age.Text = "19";
            this.textBox_Age.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox_PatientName
            // 
            this.textBox_PatientName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_PatientName.Location = new System.Drawing.Point(156, 125);
            this.textBox_PatientName.Name = "textBox_PatientName";
            this.textBox_PatientName.ReadOnly = true;
            this.textBox_PatientName.Size = new System.Drawing.Size(371, 34);
            this.textBox_PatientName.TabIndex = 67;
            this.textBox_PatientName.Text = "Tolentino";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(154, 94);
            this.label11.Margin = new System.Windows.Forms.Padding(3);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(117, 25);
            this.label11.TabIndex = 62;
            this.label11.Text = "Patient Name";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(21, 94);
            this.label14.Margin = new System.Windows.Forms.Padding(3);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(88, 25);
            this.label14.TabIndex = 60;
            this.label14.Text = "Patient ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(531, 94);
            this.label2.Margin = new System.Windows.Forms.Padding(3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 25);
            this.label2.TabIndex = 58;
            this.label2.Text = "Gender";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(637, 94);
            this.label1.Margin = new System.Windows.Forms.Padding(3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 25);
            this.label1.TabIndex = 59;
            this.label1.Text = "Age";
            // 
            // label_Title
            // 
            this.label_Title.AutoSize = true;
            this.label_Title.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Title.Location = new System.Drawing.Point(19, 26);
            this.label_Title.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label_Title.Name = "label_Title";
            this.label_Title.Size = new System.Drawing.Size(264, 41);
            this.label_Title.TabIndex = 57;
            this.label_Title.Text = "New Vitals Report";
            // 
            // textBox_Temperature
            // 
            this.textBox_Temperature.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Temperature.Location = new System.Drawing.Point(156, 330);
            this.textBox_Temperature.Name = "textBox_Temperature";
            this.textBox_Temperature.Size = new System.Drawing.Size(350, 34);
            this.textBox_Temperature.TabIndex = 71;
            this.textBox_Temperature.Text = "36";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(154, 299);
            this.label4.Margin = new System.Windows.Forms.Padding(3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(136, 25);
            this.label4.TabIndex = 70;
            this.label4.Text = "Temperature (C)";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(510, 299);
            this.label5.Margin = new System.Windows.Forms.Padding(3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(144, 25);
            this.label5.TabIndex = 70;
            this.label5.Text = "Pulse Rate (BPM)";
            // 
            // textBox_PulseRate
            // 
            this.textBox_PulseRate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_PulseRate.Location = new System.Drawing.Point(512, 330);
            this.textBox_PulseRate.Name = "textBox_PulseRate";
            this.textBox_PulseRate.Size = new System.Drawing.Size(350, 34);
            this.textBox_PulseRate.TabIndex = 71;
            this.textBox_PulseRate.Text = "80";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(154, 383);
            this.label6.Margin = new System.Windows.Forms.Padding(3);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(178, 25);
            this.label6.TabIndex = 70;
            this.label6.Text = "Breathing Rate (BPM)";
            // 
            // textBox_BreathingRate
            // 
            this.textBox_BreathingRate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_BreathingRate.Location = new System.Drawing.Point(156, 414);
            this.textBox_BreathingRate.Name = "textBox_BreathingRate";
            this.textBox_BreathingRate.Size = new System.Drawing.Size(350, 34);
            this.textBox_BreathingRate.TabIndex = 71;
            this.textBox_BreathingRate.Text = "18";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(510, 383);
            this.label7.Margin = new System.Windows.Forms.Padding(3);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(196, 25);
            this.label7.TabIndex = 70;
            this.label7.Text = "Blood Pressure (##/##)";
            // 
            // textBox_BloodPressure
            // 
            this.textBox_BloodPressure.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_BloodPressure.Location = new System.Drawing.Point(512, 414);
            this.textBox_BloodPressure.Name = "textBox_BloodPressure";
            this.textBox_BloodPressure.Size = new System.Drawing.Size(350, 34);
            this.textBox_BloodPressure.TabIndex = 71;
            this.textBox_BloodPressure.Text = "120/80";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(856, 94);
            this.label9.Margin = new System.Windows.Forms.Padding(3);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(110, 25);
            this.label9.TabIndex = 62;
            this.label9.Text = "Nurse Name";
            // 
            // textBox_NurseName
            // 
            this.textBox_NurseName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_NurseName.Location = new System.Drawing.Point(858, 125);
            this.textBox_NurseName.Name = "textBox_NurseName";
            this.textBox_NurseName.ReadOnly = true;
            this.textBox_NurseName.Size = new System.Drawing.Size(365, 34);
            this.textBox_NurseName.TabIndex = 67;
            this.textBox_NurseName.Text = "Tolentino";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(723, 94);
            this.label10.Margin = new System.Windows.Forms.Padding(3);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(81, 25);
            this.label10.TabIndex = 60;
            this.label10.Text = "Nurse ID";
            // 
            // textBox_NurseID
            // 
            this.textBox_NurseID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_NurseID.Location = new System.Drawing.Point(725, 125);
            this.textBox_NurseID.Name = "textBox_NurseID";
            this.textBox_NurseID.ReadOnly = true;
            this.textBox_NurseID.Size = new System.Drawing.Size(127, 34);
            this.textBox_NurseID.TabIndex = 65;
            this.textBox_NurseID.Text = "12";
            this.textBox_NurseID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(19, 256);
            this.label12.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(71, 31);
            this.label12.TabIndex = 57;
            this.label12.Text = "Vitals";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(21, 299);
            this.label3.Margin = new System.Windows.Forms.Padding(3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 25);
            this.label3.TabIndex = 60;
            this.label3.Text = "Vital ID";
            // 
            // textBox_VitalID
            // 
            this.textBox_VitalID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_VitalID.Location = new System.Drawing.Point(23, 330);
            this.textBox_VitalID.Name = "textBox_VitalID";
            this.textBox_VitalID.ReadOnly = true;
            this.textBox_VitalID.Size = new System.Drawing.Size(127, 34);
            this.textBox_VitalID.TabIndex = 65;
            this.textBox_VitalID.Text = "12";
            this.textBox_VitalID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // InfoVitalsPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.textBox_BloodPressure);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.textBox_BreathingRate);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.textBox_PulseRate);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textBox_Temperature);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dateTimePicker_CheckDateTime);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.textBox_NurseID);
            this.Controls.Add(this.textBox_VitalID);
            this.Controls.Add(this.textBox_PatientID);
            this.Controls.Add(this.textBox_Gender);
            this.Controls.Add(this.textBox_Age);
            this.Controls.Add(this.textBox_NurseName);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.textBox_PatientName);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label_Title);
            this.Controls.Add(this.button_SearchNurse);
            this.Controls.Add(this.button_SearchPatient);
            this.Controls.Add(this.button_Cancel);
            this.Controls.Add(this.button_Confirm);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "InfoVitalsPage";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Size = new System.Drawing.Size(1262, 740);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button_Cancel;
        private System.Windows.Forms.Button button_Confirm;
        private System.Windows.Forms.Button button_SearchNurse;
        private System.Windows.Forms.Button button_SearchPatient;
        private System.Windows.Forms.DateTimePicker dateTimePicker_CheckDateTime;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox textBox_PatientID;
        private System.Windows.Forms.TextBox textBox_Gender;
        private System.Windows.Forms.TextBox textBox_Age;
        private System.Windows.Forms.TextBox textBox_PatientName;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label_Title;
        private System.Windows.Forms.TextBox textBox_Temperature;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox_PulseRate;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBox_BreathingRate;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBox_BloodPressure;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox textBox_NurseName;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox textBox_NurseID;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox_VitalID;
    }
}
