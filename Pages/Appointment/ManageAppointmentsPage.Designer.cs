namespace PatientBillingSystem.Pages
{
    partial class ManageAppointmentsPage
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.button_Confirm = new System.Windows.Forms.Button();
            this.label_Title = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.textBox_Specialization = new System.Windows.Forms.TextBox();
            this.textBox_DoctorID = new System.Windows.Forms.TextBox();
            this.textBox_DoctorName = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.button_SelectDoctor = new System.Windows.Forms.Button();
            this.tabPage_Schedule = new System.Windows.Forms.TabPage();
            this.label17 = new System.Windows.Forms.Label();
            this.dataGridView_Schedule = new System.Windows.Forms.DataGridView();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.textBox_DateRange = new System.Windows.Forms.TextBox();
            this.button_NextWeek = new System.Windows.Forms.Button();
            this.button_LastWeek = new System.Windows.Forms.Button();
            this.button_ThisWeek = new System.Windows.Forms.Button();
            this.dataGridView_ApprovedAppointments = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn15 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPage_Pending = new System.Windows.Forms.TabPage();
            this.dataGridView_PendingAppointments = new System.Windows.Forms.DataGridView();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.button_ApproveAppointment = new System.Windows.Forms.Button();
            this.button_CancelAppointment = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tabControl_Approved = new System.Windows.Forms.TabControl();
            this.tabPage_Schedule.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Schedule)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_ApprovedAppointments)).BeginInit();
            this.tabPage_Pending.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_PendingAppointments)).BeginInit();
            this.tabControl_Approved.SuspendLayout();
            this.SuspendLayout();
            // 
            // button_Confirm
            // 
            this.button_Confirm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button_Confirm.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Confirm.Location = new System.Drawing.Point(943, 661);
            this.button_Confirm.Name = "button_Confirm";
            this.button_Confirm.Size = new System.Drawing.Size(300, 60);
            this.button_Confirm.TabIndex = 103;
            this.button_Confirm.Text = "OK";
            this.button_Confirm.UseVisualStyleBackColor = true;
            this.button_Confirm.Click += new System.EventHandler(this.button_Confirm_Click);
            // 
            // label_Title
            // 
            this.label_Title.AutoSize = true;
            this.label_Title.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Title.Location = new System.Drawing.Point(19, 26);
            this.label_Title.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label_Title.Name = "label_Title";
            this.label_Title.Size = new System.Drawing.Size(436, 41);
            this.label_Title.TabIndex = 106;
            this.label_Title.Text = "Manage Doctor Appointments";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(1056, 431);
            this.label12.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(91, 31);
            this.label12.TabIndex = 109;
            this.label12.Text = "Actions";
            // 
            // textBox_Specialization
            // 
            this.textBox_Specialization.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Specialization.Location = new System.Drawing.Point(769, 125);
            this.textBox_Specialization.Name = "textBox_Specialization";
            this.textBox_Specialization.ReadOnly = true;
            this.textBox_Specialization.Size = new System.Drawing.Size(464, 34);
            this.textBox_Specialization.TabIndex = 116;
            this.textBox_Specialization.Text = "Dave Laurence";
            // 
            // textBox_DoctorID
            // 
            this.textBox_DoctorID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_DoctorID.Location = new System.Drawing.Point(144, 125);
            this.textBox_DoctorID.Name = "textBox_DoctorID";
            this.textBox_DoctorID.ReadOnly = true;
            this.textBox_DoctorID.Size = new System.Drawing.Size(127, 34);
            this.textBox_DoctorID.TabIndex = 123;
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
            this.textBox_DoctorName.TabIndex = 115;
            this.textBox_DoctorName.Text = "Tolentino";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(767, 94);
            this.label4.Margin = new System.Windows.Forms.Padding(3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(119, 25);
            this.label4.TabIndex = 120;
            this.label4.Text = "Specialization";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(142, 94);
            this.label1.Margin = new System.Windows.Forms.Padding(3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 25);
            this.label1.TabIndex = 119;
            this.label1.Text = "Doctor ID";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(275, 94);
            this.label3.Margin = new System.Windows.Forms.Padding(3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(119, 25);
            this.label3.TabIndex = 122;
            this.label3.Text = "Doctor Name";
            // 
            // button_SelectDoctor
            // 
            this.button_SelectDoctor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_SelectDoctor.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_SelectDoctor.Location = new System.Drawing.Point(19, 87);
            this.button_SelectDoctor.Name = "button_SelectDoctor";
            this.button_SelectDoctor.Size = new System.Drawing.Size(115, 72);
            this.button_SelectDoctor.TabIndex = 124;
            this.button_SelectDoctor.Text = "SELECT DOCTOR";
            this.button_SelectDoctor.UseVisualStyleBackColor = true;
            this.button_SelectDoctor.Click += new System.EventHandler(this.button_SelectDoctor_Click);
            // 
            // tabPage_Schedule
            // 
            this.tabPage_Schedule.Controls.Add(this.dataGridView_ApprovedAppointments);
            this.tabPage_Schedule.Controls.Add(this.button_ThisWeek);
            this.tabPage_Schedule.Controls.Add(this.button_LastWeek);
            this.tabPage_Schedule.Controls.Add(this.button_NextWeek);
            this.tabPage_Schedule.Controls.Add(this.textBox_DateRange);
            this.tabPage_Schedule.Controls.Add(this.dataGridView_Schedule);
            this.tabPage_Schedule.Controls.Add(this.label17);
            this.tabPage_Schedule.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tabPage_Schedule.Location = new System.Drawing.Point(4, 40);
            this.tabPage_Schedule.Name = "tabPage_Schedule";
            this.tabPage_Schedule.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_Schedule.Size = new System.Drawing.Size(1216, 427);
            this.tabPage_Schedule.TabIndex = 3;
            this.tabPage_Schedule.Text = "Approved";
            this.tabPage_Schedule.UseVisualStyleBackColor = true;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(6, 10);
            this.label17.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(271, 31);
            this.label17.TabIndex = 147;
            this.label17.Text = "Approved Appointments";
            // 
            // dataGridView_Schedule
            // 
            this.dataGridView_Schedule.AllowUserToAddRows = false;
            this.dataGridView_Schedule.AllowUserToDeleteRows = false;
            this.dataGridView_Schedule.AllowUserToResizeRows = false;
            this.dataGridView_Schedule.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Schedule.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn10,
            this.dataGridViewTextBoxColumn11,
            this.Column5,
            this.dataGridViewTextBoxColumn12,
            this.Column3});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView_Schedule.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView_Schedule.Location = new System.Drawing.Point(6, 138);
            this.dataGridView_Schedule.MultiSelect = false;
            this.dataGridView_Schedule.Name = "dataGridView_Schedule";
            this.dataGridView_Schedule.ReadOnly = true;
            this.dataGridView_Schedule.RowHeadersVisible = false;
            this.dataGridView_Schedule.RowHeadersWidth = 51;
            this.dataGridView_Schedule.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dataGridView_Schedule.RowTemplate.Height = 30;
            this.dataGridView_Schedule.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_Schedule.Size = new System.Drawing.Size(494, 283);
            this.dataGridView_Schedule.TabIndex = 148;
            this.dataGridView_Schedule.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView_Schedule_CellMouseClick);
            // 
            // Column3
            // 
            this.Column3.FillWeight = 169.2428F;
            this.Column3.HeaderText = "Apts";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 80;
            // 
            // dataGridViewTextBoxColumn12
            // 
            this.dataGridViewTextBoxColumn12.FillWeight = 76.5454F;
            this.dataGridViewTextBoxColumn12.HeaderText = "Cutoff";
            this.dataGridViewTextBoxColumn12.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
            this.dataGridViewTextBoxColumn12.ReadOnly = true;
            this.dataGridViewTextBoxColumn12.Width = 80;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "End";
            this.Column5.MinimumWidth = 6;
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            this.Column5.Width = 80;
            // 
            // dataGridViewTextBoxColumn11
            // 
            this.dataGridViewTextBoxColumn11.FillWeight = 65.0477F;
            this.dataGridViewTextBoxColumn11.HeaderText = "Start";
            this.dataGridViewTextBoxColumn11.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            this.dataGridViewTextBoxColumn11.ReadOnly = true;
            this.dataGridViewTextBoxColumn11.Width = 80;
            // 
            // dataGridViewTextBoxColumn10
            // 
            this.dataGridViewTextBoxColumn10.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn10.FillWeight = 76.86427F;
            this.dataGridViewTextBoxColumn10.HeaderText = "Date";
            this.dataGridViewTextBoxColumn10.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            this.dataGridViewTextBoxColumn10.ReadOnly = true;
            // 
            // textBox_DateRange
            // 
            this.textBox_DateRange.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_DateRange.Location = new System.Drawing.Point(6, 98);
            this.textBox_DateRange.Name = "textBox_DateRange";
            this.textBox_DateRange.ReadOnly = true;
            this.textBox_DateRange.Size = new System.Drawing.Size(494, 34);
            this.textBox_DateRange.TabIndex = 154;
            this.textBox_DateRange.Text = "December 01, 2024 - December 07, 2024";
            this.textBox_DateRange.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // button_NextWeek
            // 
            this.button_NextWeek.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_NextWeek.Location = new System.Drawing.Point(340, 53);
            this.button_NextWeek.Name = "button_NextWeek";
            this.button_NextWeek.Size = new System.Drawing.Size(160, 39);
            this.button_NextWeek.TabIndex = 156;
            this.button_NextWeek.Text = "NEXT WEEK >";
            this.button_NextWeek.UseVisualStyleBackColor = true;
            this.button_NextWeek.Click += new System.EventHandler(this.button_NextWeek_Click);
            // 
            // button_LastWeek
            // 
            this.button_LastWeek.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_LastWeek.Location = new System.Drawing.Point(6, 53);
            this.button_LastWeek.Name = "button_LastWeek";
            this.button_LastWeek.Size = new System.Drawing.Size(160, 39);
            this.button_LastWeek.TabIndex = 155;
            this.button_LastWeek.Text = "< LAST WEEK";
            this.button_LastWeek.UseVisualStyleBackColor = true;
            this.button_LastWeek.Click += new System.EventHandler(this.button_LastWeek_Click);
            // 
            // button_ThisWeek
            // 
            this.button_ThisWeek.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_ThisWeek.Location = new System.Drawing.Point(172, 53);
            this.button_ThisWeek.Name = "button_ThisWeek";
            this.button_ThisWeek.Size = new System.Drawing.Size(162, 39);
            this.button_ThisWeek.TabIndex = 159;
            this.button_ThisWeek.Text = "THIS WEEK";
            this.button_ThisWeek.UseVisualStyleBackColor = true;
            this.button_ThisWeek.Click += new System.EventHandler(this.button_ThisWeek_Click);
            // 
            // dataGridView_ApprovedAppointments
            // 
            this.dataGridView_ApprovedAppointments.AllowUserToAddRows = false;
            this.dataGridView_ApprovedAppointments.AllowUserToDeleteRows = false;
            this.dataGridView_ApprovedAppointments.AllowUserToResizeRows = false;
            this.dataGridView_ApprovedAppointments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_ApprovedAppointments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn13,
            this.dataGridViewTextBoxColumn9,
            this.dataGridViewTextBoxColumn15});
            this.dataGridView_ApprovedAppointments.Location = new System.Drawing.Point(506, 6);
            this.dataGridView_ApprovedAppointments.MultiSelect = false;
            this.dataGridView_ApprovedAppointments.Name = "dataGridView_ApprovedAppointments";
            this.dataGridView_ApprovedAppointments.ReadOnly = true;
            this.dataGridView_ApprovedAppointments.RowHeadersVisible = false;
            this.dataGridView_ApprovedAppointments.RowHeadersWidth = 51;
            this.dataGridView_ApprovedAppointments.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dataGridView_ApprovedAppointments.RowTemplate.Height = 30;
            this.dataGridView_ApprovedAppointments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_ApprovedAppointments.Size = new System.Drawing.Size(704, 415);
            this.dataGridView_ApprovedAppointments.TabIndex = 160;
            // 
            // dataGridViewTextBoxColumn15
            // 
            this.dataGridViewTextBoxColumn15.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn15.FillWeight = 46.69962F;
            this.dataGridViewTextBoxColumn15.HeaderText = "Reason";
            this.dataGridViewTextBoxColumn15.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn15.Name = "dataGridViewTextBoxColumn15";
            this.dataGridViewTextBoxColumn15.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.FillWeight = 150.7907F;
            this.dataGridViewTextBoxColumn9.HeaderText = "Patient Name";
            this.dataGridViewTextBoxColumn9.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.ReadOnly = true;
            this.dataGridViewTextBoxColumn9.Width = 300;
            // 
            // dataGridViewTextBoxColumn13
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataGridViewTextBoxColumn13.DefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewTextBoxColumn13.FillWeight = 84.4883F;
            this.dataGridViewTextBoxColumn13.HeaderText = "Queue";
            this.dataGridViewTextBoxColumn13.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn13.Name = "dataGridViewTextBoxColumn13";
            this.dataGridViewTextBoxColumn13.ReadOnly = true;
            this.dataGridViewTextBoxColumn13.Width = 80;
            // 
            // tabPage_Pending
            // 
            this.tabPage_Pending.Controls.Add(this.label5);
            this.tabPage_Pending.Controls.Add(this.label2);
            this.tabPage_Pending.Controls.Add(this.button_CancelAppointment);
            this.tabPage_Pending.Controls.Add(this.button_ApproveAppointment);
            this.tabPage_Pending.Controls.Add(this.dataGridView_PendingAppointments);
            this.tabPage_Pending.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tabPage_Pending.Location = new System.Drawing.Point(4, 40);
            this.tabPage_Pending.Name = "tabPage_Pending";
            this.tabPage_Pending.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_Pending.Size = new System.Drawing.Size(1216, 427);
            this.tabPage_Pending.TabIndex = 0;
            this.tabPage_Pending.Text = "Pending";
            this.tabPage_Pending.UseVisualStyleBackColor = true;
            // 
            // dataGridView_PendingAppointments
            // 
            this.dataGridView_PendingAppointments.AllowUserToAddRows = false;
            this.dataGridView_PendingAppointments.AllowUserToDeleteRows = false;
            this.dataGridView_PendingAppointments.AllowUserToResizeRows = false;
            this.dataGridView_PendingAppointments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_PendingAppointments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column4});
            this.dataGridView_PendingAppointments.Location = new System.Drawing.Point(308, 6);
            this.dataGridView_PendingAppointments.MultiSelect = false;
            this.dataGridView_PendingAppointments.Name = "dataGridView_PendingAppointments";
            this.dataGridView_PendingAppointments.RowHeadersVisible = false;
            this.dataGridView_PendingAppointments.RowHeadersWidth = 51;
            this.dataGridView_PendingAppointments.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dataGridView_PendingAppointments.RowTemplate.Height = 30;
            this.dataGridView_PendingAppointments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_PendingAppointments.Size = new System.Drawing.Size(902, 415);
            this.dataGridView_PendingAppointments.TabIndex = 18;
            // 
            // Column4
            // 
            this.Column4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column4.HeaderText = "Reason";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.FillWeight = 10F;
            this.Column2.HeaderText = "Patient Name";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Width = 400;
            // 
            // Column1
            // 
            this.Column1.FillWeight = 10F;
            this.Column1.HeaderText = "";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.Width = 40;
            // 
            // button_ApproveAppointment
            // 
            this.button_ApproveAppointment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_ApproveAppointment.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_ApproveAppointment.Location = new System.Drawing.Point(12, 131);
            this.button_ApproveAppointment.Name = "button_ApproveAppointment";
            this.button_ApproveAppointment.Size = new System.Drawing.Size(285, 39);
            this.button_ApproveAppointment.TabIndex = 76;
            this.button_ApproveAppointment.Text = "APPROVE APPOINTMENT";
            this.button_ApproveAppointment.UseVisualStyleBackColor = true;
            this.button_ApproveAppointment.Click += new System.EventHandler(this.button_ApproveAppointment_Click);
            // 
            // button_CancelAppointment
            // 
            this.button_CancelAppointment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_CancelAppointment.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_CancelAppointment.Location = new System.Drawing.Point(12, 176);
            this.button_CancelAppointment.Name = "button_CancelAppointment";
            this.button_CancelAppointment.Size = new System.Drawing.Size(285, 39);
            this.button_CancelAppointment.TabIndex = 77;
            this.button_CancelAppointment.Text = "CANCEL APPOINTMENT";
            this.button_CancelAppointment.UseVisualStyleBackColor = true;
            this.button_CancelAppointment.Click += new System.EventHandler(this.button_CancelAppointment_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 13);
            this.label2.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(251, 31);
            this.label2.TabIndex = 78;
            this.label2.Text = "Pending Appointments";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(8, 56);
            this.label5.Margin = new System.Windows.Forms.Padding(3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(281, 40);
            this.label5.TabIndex = 125;
            this.label5.Text = "Select pending appointments to approve\r\nor cancel.\r\n";
            // 
            // tabControl_Approved
            // 
            this.tabControl_Approved.Controls.Add(this.tabPage_Pending);
            this.tabControl_Approved.Controls.Add(this.tabPage_Schedule);
            this.tabControl_Approved.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl_Approved.ItemSize = new System.Drawing.Size(120, 36);
            this.tabControl_Approved.Location = new System.Drawing.Point(19, 180);
            this.tabControl_Approved.Name = "tabControl_Approved";
            this.tabControl_Approved.Padding = new System.Drawing.Point(20, 3);
            this.tabControl_Approved.SelectedIndex = 0;
            this.tabControl_Approved.Size = new System.Drawing.Size(1224, 471);
            this.tabControl_Approved.TabIndex = 110;
            this.tabControl_Approved.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // ManageAppointmentsPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.button_SelectDoctor);
            this.Controls.Add(this.textBox_Specialization);
            this.Controls.Add(this.textBox_DoctorID);
            this.Controls.Add(this.textBox_DoctorName);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tabControl_Approved);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label_Title);
            this.Controls.Add(this.button_Confirm);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "ManageAppointmentsPage";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Size = new System.Drawing.Size(1262, 740);
            this.VisibleChanged += new System.EventHandler(this.ManageAppointmentsPage_VisibleChanged);
            this.tabPage_Schedule.ResumeLayout(false);
            this.tabPage_Schedule.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Schedule)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_ApprovedAppointments)).EndInit();
            this.tabPage_Pending.ResumeLayout(false);
            this.tabPage_Pending.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_PendingAppointments)).EndInit();
            this.tabControl_Approved.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button button_Confirm;
        private System.Windows.Forms.Label label_Title;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox textBox_Specialization;
        private System.Windows.Forms.TextBox textBox_DoctorID;
        private System.Windows.Forms.TextBox textBox_DoctorName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button_SelectDoctor;
        private System.Windows.Forms.TabPage tabPage_Schedule;
        private System.Windows.Forms.DataGridView dataGridView_ApprovedAppointments;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn13;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn15;
        private System.Windows.Forms.Button button_ThisWeek;
        private System.Windows.Forms.Button button_LastWeek;
        private System.Windows.Forms.Button button_NextWeek;
        private System.Windows.Forms.TextBox textBox_DateRange;
        private System.Windows.Forms.DataGridView dataGridView_Schedule;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TabPage tabPage_Pending;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button_CancelAppointment;
        private System.Windows.Forms.Button button_ApproveAppointment;
        private System.Windows.Forms.DataGridView dataGridView_PendingAppointments;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.TabControl tabControl_Approved;
    }
}
