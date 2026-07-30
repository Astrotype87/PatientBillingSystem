namespace PatientBillingSystem.Pages
{
    partial class InfoBillingPage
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
            this.label_Title = new System.Windows.Forms.Label();
            this.button_Update = new System.Windows.Forms.Button();
            this.textBox_ServiceCost = new System.Windows.Forms.TextBox();
            this.textBox_ServiceDesc = new System.Windows.Forms.TextBox();
            this.textBox_RegistrationID = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox_Name = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox_Age = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_Gender = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.textBox_BillingID = new System.Windows.Forms.TextBox();
            this.dataGridView_Services = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label6 = new System.Windows.Forms.Label();
            this.button_NewAddService = new System.Windows.Forms.Button();
            this.button_EditSave = new System.Windows.Forms.Button();
            this.button_Delete = new System.Windows.Forms.Button();
            this.comboBox_Service = new System.Windows.Forms.ComboBox();
            this.label_AddEditService = new System.Windows.Forms.Label();
            this.dateTimePicker_RegDateTime = new System.Windows.Forms.DateTimePicker();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.textBox_TotalAmount = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.textBox_TotalPaid = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.textBox_PaymentStatus = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Services)).BeginInit();
            this.SuspendLayout();
            // 
            // label_Title
            // 
            this.label_Title.AutoSize = true;
            this.label_Title.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Title.Location = new System.Drawing.Point(19, 26);
            this.label_Title.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label_Title.Name = "label_Title";
            this.label_Title.Size = new System.Drawing.Size(276, 41);
            this.label_Title.TabIndex = 8;
            this.label_Title.Text = "Billing Information";
            // 
            // button_Update
            // 
            this.button_Update.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button_Update.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Update.Location = new System.Drawing.Point(968, 661);
            this.button_Update.Name = "button_Update";
            this.button_Update.Size = new System.Drawing.Size(275, 60);
            this.button_Update.TabIndex = 34;
            this.button_Update.Text = "OK";
            this.button_Update.UseVisualStyleBackColor = true;
            this.button_Update.Click += new System.EventHandler(this.button_Update_Click);
            // 
            // textBox_ServiceCost
            // 
            this.textBox_ServiceCost.Font = new System.Drawing.Font("Consolas", 12F);
            this.textBox_ServiceCost.Location = new System.Drawing.Point(1043, 293);
            this.textBox_ServiceCost.Name = "textBox_ServiceCost";
            this.textBox_ServiceCost.Size = new System.Drawing.Size(200, 31);
            this.textBox_ServiceCost.TabIndex = 30;
            this.textBox_ServiceCost.Text = "0";
            this.textBox_ServiceCost.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_ServiceCost_KeyPress);
            // 
            // textBox_ServiceDesc
            // 
            this.textBox_ServiceDesc.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_ServiceDesc.Location = new System.Drawing.Point(687, 371);
            this.textBox_ServiceDesc.Name = "textBox_ServiceDesc";
            this.textBox_ServiceDesc.Size = new System.Drawing.Size(556, 34);
            this.textBox_ServiceDesc.TabIndex = 27;
            // 
            // textBox_RegistrationID
            // 
            this.textBox_RegistrationID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_RegistrationID.Location = new System.Drawing.Point(156, 125);
            this.textBox_RegistrationID.Name = "textBox_RegistrationID";
            this.textBox_RegistrationID.ReadOnly = true;
            this.textBox_RegistrationID.Size = new System.Drawing.Size(127, 34);
            this.textBox_RegistrationID.TabIndex = 26;
            this.textBox_RegistrationID.Text = "12";
            this.textBox_RegistrationID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(287, 94);
            this.label11.Margin = new System.Windows.Forms.Padding(3);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(117, 25);
            this.label11.TabIndex = 22;
            this.label11.Text = "Patient Name";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(1041, 262);
            this.label5.Margin = new System.Windows.Forms.Padding(3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 25);
            this.label5.TabIndex = 21;
            this.label5.Text = "Cost";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(685, 340);
            this.label4.Margin = new System.Windows.Forms.Padding(3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(102, 25);
            this.label4.TabIndex = 20;
            this.label4.Text = "Description";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(154, 94);
            this.label13.Margin = new System.Windows.Forms.Padding(3);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(129, 25);
            this.label13.TabIndex = 19;
            this.label13.Text = "Registration ID";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(685, 262);
            this.label3.Margin = new System.Windows.Forms.Padding(3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 25);
            this.label3.TabIndex = 13;
            this.label3.Text = "Service";
            // 
            // textBox_Name
            // 
            this.textBox_Name.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Name.Location = new System.Drawing.Point(289, 125);
            this.textBox_Name.Name = "textBox_Name";
            this.textBox_Name.ReadOnly = true;
            this.textBox_Name.Size = new System.Drawing.Size(350, 34);
            this.textBox_Name.TabIndex = 31;
            this.textBox_Name.Text = "Tolentino";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(749, 94);
            this.label1.Margin = new System.Windows.Forms.Padding(3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 25);
            this.label1.TabIndex = 14;
            this.label1.Text = "Age";
            // 
            // textBox_Age
            // 
            this.textBox_Age.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Age.Location = new System.Drawing.Point(751, 125);
            this.textBox_Age.Name = "textBox_Age";
            this.textBox_Age.ReadOnly = true;
            this.textBox_Age.Size = new System.Drawing.Size(80, 34);
            this.textBox_Age.TabIndex = 24;
            this.textBox_Age.Text = "19";
            this.textBox_Age.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(643, 94);
            this.label2.Margin = new System.Windows.Forms.Padding(3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 25);
            this.label2.TabIndex = 14;
            this.label2.Text = "Gender";
            // 
            // textBox_Gender
            // 
            this.textBox_Gender.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Gender.Location = new System.Drawing.Point(645, 125);
            this.textBox_Gender.Name = "textBox_Gender";
            this.textBox_Gender.ReadOnly = true;
            this.textBox_Gender.Size = new System.Drawing.Size(100, 34);
            this.textBox_Gender.TabIndex = 24;
            this.textBox_Gender.Text = "Male";
            this.textBox_Gender.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(21, 94);
            this.label14.Margin = new System.Windows.Forms.Padding(3);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(82, 25);
            this.label14.TabIndex = 19;
            this.label14.Text = "Billing ID";
            // 
            // textBox_BillingID
            // 
            this.textBox_BillingID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_BillingID.Location = new System.Drawing.Point(23, 125);
            this.textBox_BillingID.Name = "textBox_BillingID";
            this.textBox_BillingID.ReadOnly = true;
            this.textBox_BillingID.Size = new System.Drawing.Size(127, 34);
            this.textBox_BillingID.TabIndex = 26;
            this.textBox_BillingID.Text = "12";
            this.textBox_BillingID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // dataGridView_Services
            // 
            this.dataGridView_Services.AllowUserToAddRows = false;
            this.dataGridView_Services.AllowUserToDeleteRows = false;
            this.dataGridView_Services.AllowUserToResizeRows = false;
            this.dataGridView_Services.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Services.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn8,
            this.Column6});
            this.dataGridView_Services.Location = new System.Drawing.Point(26, 213);
            this.dataGridView_Services.MultiSelect = false;
            this.dataGridView_Services.Name = "dataGridView_Services";
            this.dataGridView_Services.ReadOnly = true;
            this.dataGridView_Services.RowHeadersVisible = false;
            this.dataGridView_Services.RowHeadersWidth = 51;
            this.dataGridView_Services.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dataGridView_Services.RowTemplate.Height = 30;
            this.dataGridView_Services.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_Services.Size = new System.Drawing.Size(640, 508);
            this.dataGridView_Services.TabIndex = 37;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.HeaderText = "Service";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            this.dataGridViewTextBoxColumn4.Width = 120;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.HeaderText = "Description";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            this.dataGridViewTextBoxColumn5.Width = 300;
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.HeaderText = "Cost";
            this.dataGridViewTextBoxColumn8.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.ReadOnly = true;
            this.dataGridViewTextBoxColumn8.Width = 90;
            // 
            // Column6
            // 
            this.Column6.HeaderText = "Paid";
            this.Column6.MinimumWidth = 6;
            this.Column6.Name = "Column6";
            this.Column6.ReadOnly = true;
            this.Column6.Width = 90;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(20, 179);
            this.label6.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(100, 31);
            this.label6.TabIndex = 36;
            this.label6.Text = "Services";
            // 
            // button_NewAddService
            // 
            this.button_NewAddService.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_NewAddService.Location = new System.Drawing.Point(1043, 425);
            this.button_NewAddService.Name = "button_NewAddService";
            this.button_NewAddService.Size = new System.Drawing.Size(200, 39);
            this.button_NewAddService.TabIndex = 38;
            this.button_NewAddService.Text = "NEW / ADD / SAVE";
            this.button_NewAddService.UseVisualStyleBackColor = true;
            this.button_NewAddService.Click += new System.EventHandler(this.button_NewAddSave_Click);
            // 
            // button_EditSave
            // 
            this.button_EditSave.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_EditSave.Location = new System.Drawing.Point(687, 425);
            this.button_EditSave.Name = "button_EditSave";
            this.button_EditSave.Size = new System.Drawing.Size(125, 39);
            this.button_EditSave.TabIndex = 38;
            this.button_EditSave.Text = "EDIT / DISC";
            this.button_EditSave.UseVisualStyleBackColor = true;
            this.button_EditSave.Click += new System.EventHandler(this.button_EditDiscard_Click);
            // 
            // button_Delete
            // 
            this.button_Delete.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Delete.Location = new System.Drawing.Point(818, 425);
            this.button_Delete.Name = "button_Delete";
            this.button_Delete.Size = new System.Drawing.Size(125, 39);
            this.button_Delete.TabIndex = 38;
            this.button_Delete.Text = "DELETE";
            this.button_Delete.UseVisualStyleBackColor = true;
            this.button_Delete.Click += new System.EventHandler(this.button_Delete_Click);
            // 
            // comboBox_Service
            // 
            this.comboBox_Service.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_Service.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_Service.FormattingEnabled = true;
            this.comboBox_Service.Items.AddRange(new object[] {
            "NEW PATIENT",
            "EXISTING PATIENT"});
            this.comboBox_Service.Location = new System.Drawing.Point(687, 293);
            this.comboBox_Service.Name = "comboBox_Service";
            this.comboBox_Service.Size = new System.Drawing.Size(350, 36);
            this.comboBox_Service.TabIndex = 39;
            // 
            // label_AddEditService
            // 
            this.label_AddEditService.AutoSize = true;
            this.label_AddEditService.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_AddEditService.Location = new System.Drawing.Point(681, 213);
            this.label_AddEditService.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label_AddEditService.Name = "label_AddEditService";
            this.label_AddEditService.Size = new System.Drawing.Size(201, 31);
            this.label_AddEditService.TabIndex = 36;
            this.label_AddEditService.Text = "Add / Edit Service";
            // 
            // dateTimePicker_RegDateTime
            // 
            this.dateTimePicker_RegDateTime.CalendarFont = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker_RegDateTime.CustomFormat = "MMMM dd, yyyy  -  hh:mm:ss tt";
            this.dateTimePicker_RegDateTime.Enabled = false;
            this.dateTimePicker_RegDateTime.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker_RegDateTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker_RegDateTime.Location = new System.Drawing.Point(837, 125);
            this.dateTimePicker_RegDateTime.Name = "dateTimePicker_RegDateTime";
            this.dateTimePicker_RegDateTime.Size = new System.Drawing.Size(406, 34);
            this.dateTimePicker_RegDateTime.TabIndex = 41;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(835, 94);
            this.label8.Margin = new System.Windows.Forms.Padding(3);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(163, 25);
            this.label8.TabIndex = 40;
            this.label8.Text = "Billing Date && Time";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(681, 503);
            this.label9.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(178, 31);
            this.label9.TabIndex = 36;
            this.label9.Text = "Payment Status:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(685, 551);
            this.label10.Margin = new System.Windows.Forms.Padding(3);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(119, 25);
            this.label10.TabIndex = 20;
            this.label10.Text = "Total Amount";
            // 
            // textBox_TotalAmount
            // 
            this.textBox_TotalAmount.Font = new System.Drawing.Font("Consolas", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_TotalAmount.Location = new System.Drawing.Point(690, 582);
            this.textBox_TotalAmount.Name = "textBox_TotalAmount";
            this.textBox_TotalAmount.ReadOnly = true;
            this.textBox_TotalAmount.Size = new System.Drawing.Size(272, 34);
            this.textBox_TotalAmount.TabIndex = 27;
            this.textBox_TotalAmount.Text = "1,000";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(966, 551);
            this.label12.Margin = new System.Windows.Forms.Padding(3);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(87, 25);
            this.label12.TabIndex = 20;
            this.label12.Text = "Total Paid";
            // 
            // textBox_TotalPaid
            // 
            this.textBox_TotalPaid.Font = new System.Drawing.Font("Consolas", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_TotalPaid.Location = new System.Drawing.Point(968, 582);
            this.textBox_TotalPaid.Name = "textBox_TotalPaid";
            this.textBox_TotalPaid.ReadOnly = true;
            this.textBox_TotalPaid.Size = new System.Drawing.Size(275, 34);
            this.textBox_TotalPaid.TabIndex = 27;
            this.textBox_TotalPaid.Text = "0";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.panel1.Location = new System.Drawing.Point(687, 486);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(556, 4);
            this.panel1.TabIndex = 42;
            // 
            // textBox_PaymentStatus
            // 
            this.textBox_PaymentStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_PaymentStatus.Location = new System.Drawing.Point(876, 503);
            this.textBox_PaymentStatus.Name = "textBox_PaymentStatus";
            this.textBox_PaymentStatus.ReadOnly = true;
            this.textBox_PaymentStatus.Size = new System.Drawing.Size(224, 34);
            this.textBox_PaymentStatus.TabIndex = 27;
            this.textBox_PaymentStatus.Text = "NOT PAID";
            // 
            // InfoBillingPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dateTimePicker_RegDateTime);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.comboBox_Service);
            this.Controls.Add(this.button_Delete);
            this.Controls.Add(this.button_EditSave);
            this.Controls.Add(this.button_NewAddService);
            this.Controls.Add(this.dataGridView_Services);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label_AddEditService);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.button_Update);
            this.Controls.Add(this.textBox_ServiceCost);
            this.Controls.Add(this.textBox_TotalPaid);
            this.Controls.Add(this.textBox_PaymentStatus);
            this.Controls.Add(this.textBox_TotalAmount);
            this.Controls.Add(this.textBox_ServiceDesc);
            this.Controls.Add(this.textBox_BillingID);
            this.Controls.Add(this.textBox_RegistrationID);
            this.Controls.Add(this.textBox_Gender);
            this.Controls.Add(this.textBox_Age);
            this.Controls.Add(this.textBox_Name);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label_Title);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "InfoBillingPage";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Size = new System.Drawing.Size(1262, 740);
            this.VisibleChanged += new System.EventHandler(this.InfoBillingPage_VisibleChanged);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Services)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_Title;
        private System.Windows.Forms.Button button_Update;
        private System.Windows.Forms.TextBox textBox_ServiceCost;
        private System.Windows.Forms.TextBox textBox_ServiceDesc;
        private System.Windows.Forms.TextBox textBox_RegistrationID;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox_Name;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox_Age;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox_Gender;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox textBox_BillingID;
        private System.Windows.Forms.DataGridView dataGridView_Services;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button button_NewAddService;
        private System.Windows.Forms.Button button_EditSave;
        private System.Windows.Forms.Button button_Delete;
        private System.Windows.Forms.ComboBox comboBox_Service;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.Label label_AddEditService;
        private System.Windows.Forms.DateTimePicker dateTimePicker_RegDateTime;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox textBox_TotalAmount;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox textBox_TotalPaid;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox textBox_PaymentStatus;
    }
}
