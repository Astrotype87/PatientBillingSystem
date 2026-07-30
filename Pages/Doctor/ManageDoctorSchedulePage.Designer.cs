namespace PatientBillingSystem.Pages
{
    partial class ManageDoctorSchedulePage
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label3 = new System.Windows.Forms.Label();
            this.button_Confirm = new System.Windows.Forms.Button();
            this.label_AddEditSchedule = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dataGridView_DoctorSchedules = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button_SelectDoctor = new System.Windows.Forms.Button();
            this.textBox_Specialization = new System.Windows.Forms.TextBox();
            this.textBox_DoctorID = new System.Windows.Forms.TextBox();
            this.textBox_DoctorName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label_Title = new System.Windows.Forms.Label();
            this.comboBox_Weekday = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.button_StartAmPm = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.button_EndAmPm = new System.Windows.Forms.Button();
            this.numericUpDown_Cutoff = new System.Windows.Forms.NumericUpDown();
            this.button_Delete = new System.Windows.Forms.Button();
            this.button_EditDisc = new System.Windows.Forms.Button();
            this.button_NewAddUpdate = new System.Windows.Forms.Button();
            this.numUpDown_EndMin = new PatientBillingSystem.Controls.FormattedNumericUpDown();
            this.numUpDown_EndHour = new PatientBillingSystem.Controls.FormattedNumericUpDown();
            this.numUpDown_StartMin = new PatientBillingSystem.Controls.FormattedNumericUpDown();
            this.numUpDown_StartHour = new PatientBillingSystem.Controls.FormattedNumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_DoctorSchedules)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_Cutoff)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUpDown_EndMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUpDown_EndHour)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUpDown_StartMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUpDown_StartHour)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(737, 319);
            this.label3.Margin = new System.Windows.Forms.Padding(3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 25);
            this.label3.TabIndex = 77;
            this.label3.Text = "Cutoff";
            // 
            // button_Confirm
            // 
            this.button_Confirm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button_Confirm.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Confirm.Location = new System.Drawing.Point(968, 661);
            this.button_Confirm.Name = "button_Confirm";
            this.button_Confirm.Size = new System.Drawing.Size(275, 60);
            this.button_Confirm.TabIndex = 76;
            this.button_Confirm.Text = "OK";
            this.button_Confirm.UseVisualStyleBackColor = true;
            // 
            // label_AddEditSchedule
            // 
            this.label_AddEditSchedule.AutoSize = true;
            this.label_AddEditSchedule.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_AddEditSchedule.Location = new System.Drawing.Point(733, 183);
            this.label_AddEditSchedule.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label_AddEditSchedule.Name = "label_AddEditSchedule";
            this.label_AddEditSchedule.Size = new System.Drawing.Size(232, 31);
            this.label_AddEditSchedule.TabIndex = 73;
            this.label_AddEditSchedule.Text = "Schedule Day Details";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(737, 233);
            this.label4.Margin = new System.Windows.Forms.Padding(3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(84, 25);
            this.label4.TabIndex = 70;
            this.label4.Text = "Weekday";
            // 
            // dataGridView_DoctorSchedules
            // 
            this.dataGridView_DoctorSchedules.AllowUserToAddRows = false;
            this.dataGridView_DoctorSchedules.AllowUserToDeleteRows = false;
            this.dataGridView_DoctorSchedules.AllowUserToResizeRows = false;
            this.dataGridView_DoctorSchedules.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_DoctorSchedules.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column3,
            this.Column2});
            this.dataGridView_DoctorSchedules.Location = new System.Drawing.Point(19, 183);
            this.dataGridView_DoctorSchedules.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridView_DoctorSchedules.Name = "dataGridView_DoctorSchedules";
            this.dataGridView_DoctorSchedules.ReadOnly = true;
            this.dataGridView_DoctorSchedules.RowHeadersVisible = false;
            this.dataGridView_DoctorSchedules.RowHeadersWidth = 51;
            this.dataGridView_DoctorSchedules.RowTemplate.Height = 30;
            this.dataGridView_DoctorSchedules.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_DoctorSchedules.Size = new System.Drawing.Size(708, 537);
            this.dataGridView_DoctorSchedules.TabIndex = 67;
            this.dataGridView_DoctorSchedules.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView_DoctorSchedules_CellMouseClick);
            // 
            // Column1
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Column1.DefaultCellStyle = dataGridViewCellStyle4;
            this.Column1.HeaderText = "Weekday";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 200;
            // 
            // Column3
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Column3.DefaultCellStyle = dataGridViewCellStyle5;
            this.Column3.HeaderText = "Time";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 250;
            // 
            // Column2
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Column2.DefaultCellStyle = dataGridViewCellStyle6;
            this.Column2.HeaderText = "Cutoff";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Width = 125;
            // 
            // button_SelectDoctor
            // 
            this.button_SelectDoctor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_SelectDoctor.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_SelectDoctor.Location = new System.Drawing.Point(19, 87);
            this.button_SelectDoctor.Name = "button_SelectDoctor";
            this.button_SelectDoctor.Size = new System.Drawing.Size(115, 72);
            this.button_SelectDoctor.TabIndex = 132;
            this.button_SelectDoctor.Text = "SELECT DOCTOR";
            this.button_SelectDoctor.UseVisualStyleBackColor = true;
            this.button_SelectDoctor.Click += new System.EventHandler(this.button_SelectDoctor_Click);
            // 
            // textBox_Specialization
            // 
            this.textBox_Specialization.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Specialization.Location = new System.Drawing.Point(769, 125);
            this.textBox_Specialization.Name = "textBox_Specialization";
            this.textBox_Specialization.ReadOnly = true;
            this.textBox_Specialization.Size = new System.Drawing.Size(464, 34);
            this.textBox_Specialization.TabIndex = 127;
            this.textBox_Specialization.Text = "Dave Laurence";
            // 
            // textBox_DoctorID
            // 
            this.textBox_DoctorID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_DoctorID.Location = new System.Drawing.Point(144, 125);
            this.textBox_DoctorID.Name = "textBox_DoctorID";
            this.textBox_DoctorID.ReadOnly = true;
            this.textBox_DoctorID.Size = new System.Drawing.Size(127, 34);
            this.textBox_DoctorID.TabIndex = 131;
            this.textBox_DoctorID.Text = "16";
            this.textBox_DoctorID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // textBox_DoctorName
            // 
            this.textBox_DoctorName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_DoctorName.Location = new System.Drawing.Point(277, 125);
            this.textBox_DoctorName.Name = "textBox_DoctorName";
            this.textBox_DoctorName.ReadOnly = true;
            this.textBox_DoctorName.Size = new System.Drawing.Size(486, 34);
            this.textBox_DoctorName.TabIndex = 126;
            this.textBox_DoctorName.Text = "Tolentino";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(767, 94);
            this.label1.Margin = new System.Windows.Forms.Padding(3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 25);
            this.label1.TabIndex = 129;
            this.label1.Text = "Specialization";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(142, 94);
            this.label5.Margin = new System.Windows.Forms.Padding(3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(90, 25);
            this.label5.TabIndex = 128;
            this.label5.Text = "Doctor ID";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(275, 94);
            this.label6.Margin = new System.Windows.Forms.Padding(3);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(119, 25);
            this.label6.TabIndex = 130;
            this.label6.Text = "Doctor Name";
            // 
            // label_Title
            // 
            this.label_Title.AutoSize = true;
            this.label_Title.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Title.Location = new System.Drawing.Point(19, 26);
            this.label_Title.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label_Title.Name = "label_Title";
            this.label_Title.Size = new System.Drawing.Size(363, 41);
            this.label_Title.TabIndex = 125;
            this.label_Title.Text = "Manage Doctor Schedule";
            // 
            // comboBox_Weekday
            // 
            this.comboBox_Weekday.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_Weekday.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_Weekday.FormattingEnabled = true;
            this.comboBox_Weekday.Items.AddRange(new object[] {
            "MON",
            "TUE",
            "WED",
            "THU",
            "FRI",
            "SAT",
            "SUN"});
            this.comboBox_Weekday.Location = new System.Drawing.Point(739, 264);
            this.comboBox_Weekday.Name = "comboBox_Weekday";
            this.comboBox_Weekday.Size = new System.Drawing.Size(120, 36);
            this.comboBox_Weekday.TabIndex = 133;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(888, 232);
            this.label7.Margin = new System.Windows.Forms.Padding(3);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(91, 25);
            this.label7.TabIndex = 139;
            this.label7.Text = "Start Time";
            // 
            // button_StartAmPm
            // 
            this.button_StartAmPm.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.button_StartAmPm.Location = new System.Drawing.Point(1049, 263);
            this.button_StartAmPm.Name = "button_StartAmPm";
            this.button_StartAmPm.Size = new System.Drawing.Size(64, 38);
            this.button_StartAmPm.TabIndex = 75;
            this.button_StartAmPm.Text = "AM";
            this.button_StartAmPm.UseVisualStyleBackColor = true;
            this.button_StartAmPm.Click += new System.EventHandler(this.button_StartAmPm_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(888, 317);
            this.label2.Margin = new System.Windows.Forms.Padding(3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 25);
            this.label2.TabIndex = 143;
            this.label2.Text = "End Time";
            // 
            // button_EndAmPm
            // 
            this.button_EndAmPm.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.button_EndAmPm.Location = new System.Drawing.Point(1049, 348);
            this.button_EndAmPm.Name = "button_EndAmPm";
            this.button_EndAmPm.Size = new System.Drawing.Size(64, 38);
            this.button_EndAmPm.TabIndex = 140;
            this.button_EndAmPm.Text = "AM";
            this.button_EndAmPm.UseVisualStyleBackColor = true;
            this.button_EndAmPm.Click += new System.EventHandler(this.button_EndAmPm_Click);
            // 
            // numericUpDown_Cutoff
            // 
            this.numericUpDown_Cutoff.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.numericUpDown_Cutoff.Location = new System.Drawing.Point(739, 350);
            this.numericUpDown_Cutoff.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numericUpDown_Cutoff.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown_Cutoff.Name = "numericUpDown_Cutoff";
            this.numericUpDown_Cutoff.Size = new System.Drawing.Size(120, 34);
            this.numericUpDown_Cutoff.TabIndex = 144;
            this.numericUpDown_Cutoff.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // button_Delete
            // 
            this.button_Delete.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Delete.Location = new System.Drawing.Point(870, 411);
            this.button_Delete.Name = "button_Delete";
            this.button_Delete.Size = new System.Drawing.Size(103, 39);
            this.button_Delete.TabIndex = 147;
            this.button_Delete.Text = "DELETE";
            this.button_Delete.UseVisualStyleBackColor = true;
            this.button_Delete.Click += new System.EventHandler(this.button_Delete_Click);
            // 
            // button_EditDisc
            // 
            this.button_EditDisc.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_EditDisc.Location = new System.Drawing.Point(739, 411);
            this.button_EditDisc.Name = "button_EditDisc";
            this.button_EditDisc.Size = new System.Drawing.Size(125, 39);
            this.button_EditDisc.TabIndex = 146;
            this.button_EditDisc.Text = "EDIT / DISC";
            this.button_EditDisc.UseVisualStyleBackColor = true;
            this.button_EditDisc.Click += new System.EventHandler(this.button_EditDisc_Click);
            // 
            // button_NewAddUpdate
            // 
            this.button_NewAddUpdate.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_NewAddUpdate.Location = new System.Drawing.Point(1033, 411);
            this.button_NewAddUpdate.Name = "button_NewAddUpdate";
            this.button_NewAddUpdate.Size = new System.Drawing.Size(200, 39);
            this.button_NewAddUpdate.TabIndex = 145;
            this.button_NewAddUpdate.Text = "NEW / ADD / SAVE";
            this.button_NewAddUpdate.UseVisualStyleBackColor = true;
            this.button_NewAddUpdate.Click += new System.EventHandler(this.button_NewAddUpdate_Click);
            // 
            // numUpDown_EndMin
            // 
            this.numUpDown_EndMin.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.numUpDown_EndMin.Location = new System.Drawing.Point(971, 350);
            this.numUpDown_EndMin.Maximum = new decimal(new int[] {
            59,
            0,
            0,
            0});
            this.numUpDown_EndMin.Name = "numUpDown_EndMin";
            this.numUpDown_EndMin.Size = new System.Drawing.Size(72, 34);
            this.numUpDown_EndMin.TabIndex = 142;
            this.numUpDown_EndMin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numUpDown_EndMin.ZeroPadding = 2;
            // 
            // numUpDown_EndHour
            // 
            this.numUpDown_EndHour.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.numUpDown_EndHour.Location = new System.Drawing.Point(893, 350);
            this.numUpDown_EndHour.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.numUpDown_EndHour.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numUpDown_EndHour.Name = "numUpDown_EndHour";
            this.numUpDown_EndHour.Size = new System.Drawing.Size(72, 34);
            this.numUpDown_EndHour.TabIndex = 141;
            this.numUpDown_EndHour.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numUpDown_EndHour.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numUpDown_EndHour.ZeroPadding = 2;
            // 
            // numUpDown_StartMin
            // 
            this.numUpDown_StartMin.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.numUpDown_StartMin.Location = new System.Drawing.Point(971, 265);
            this.numUpDown_StartMin.Maximum = new decimal(new int[] {
            59,
            0,
            0,
            0});
            this.numUpDown_StartMin.Name = "numUpDown_StartMin";
            this.numUpDown_StartMin.Size = new System.Drawing.Size(72, 34);
            this.numUpDown_StartMin.TabIndex = 138;
            this.numUpDown_StartMin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numUpDown_StartMin.ZeroPadding = 2;
            // 
            // numUpDown_StartHour
            // 
            this.numUpDown_StartHour.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.numUpDown_StartHour.Location = new System.Drawing.Point(893, 265);
            this.numUpDown_StartHour.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.numUpDown_StartHour.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numUpDown_StartHour.Name = "numUpDown_StartHour";
            this.numUpDown_StartHour.Size = new System.Drawing.Size(72, 34);
            this.numUpDown_StartHour.TabIndex = 137;
            this.numUpDown_StartHour.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numUpDown_StartHour.Value = new decimal(new int[] {
            8,
            0,
            0,
            0});
            this.numUpDown_StartHour.ZeroPadding = 2;
            // 
            // ManageDoctorSchedulePage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.button_Delete);
            this.Controls.Add(this.button_EditDisc);
            this.Controls.Add(this.button_NewAddUpdate);
            this.Controls.Add(this.numericUpDown_Cutoff);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.numUpDown_EndMin);
            this.Controls.Add(this.numUpDown_EndHour);
            this.Controls.Add(this.button_EndAmPm);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.numUpDown_StartMin);
            this.Controls.Add(this.numUpDown_StartHour);
            this.Controls.Add(this.comboBox_Weekday);
            this.Controls.Add(this.button_SelectDoctor);
            this.Controls.Add(this.textBox_Specialization);
            this.Controls.Add(this.textBox_DoctorID);
            this.Controls.Add(this.textBox_DoctorName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label_Title);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.button_Confirm);
            this.Controls.Add(this.button_StartAmPm);
            this.Controls.Add(this.label_AddEditSchedule);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dataGridView_DoctorSchedules);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "ManageDoctorSchedulePage";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Size = new System.Drawing.Size(1262, 740);
            this.VisibleChanged += new System.EventHandler(this.ManageDoctorSchedulePage_VisibleChanged);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_DoctorSchedules)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_Cutoff)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUpDown_EndMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUpDown_EndHour)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUpDown_StartMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUpDown_StartHour)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button_Confirm;
        private System.Windows.Forms.Label label_AddEditSchedule;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dataGridView_DoctorSchedules;
        private System.Windows.Forms.Button button_SelectDoctor;
        private System.Windows.Forms.TextBox textBox_Specialization;
        private System.Windows.Forms.TextBox textBox_DoctorID;
        private System.Windows.Forms.TextBox textBox_DoctorName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label_Title;
        private System.Windows.Forms.ComboBox comboBox_Weekday;
        private Controls.FormattedNumericUpDown numUpDown_StartHour;
        private Controls.FormattedNumericUpDown numUpDown_StartMin;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button button_StartAmPm;
        private System.Windows.Forms.Label label2;
        private Controls.FormattedNumericUpDown numUpDown_EndMin;
        private Controls.FormattedNumericUpDown numUpDown_EndHour;
        private System.Windows.Forms.Button button_EndAmPm;
        private System.Windows.Forms.NumericUpDown numericUpDown_Cutoff;
        private System.Windows.Forms.Button button_Delete;
        private System.Windows.Forms.Button button_EditDisc;
        private System.Windows.Forms.Button button_NewAddUpdate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
    }
}
