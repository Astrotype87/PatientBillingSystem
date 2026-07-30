namespace PatientBillingSystem.Pages
{
    partial class ProcessPaymentPage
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label9 = new System.Windows.Forms.Label();
            this.label_InfoTitle = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.textBox_PaymentStatus = new System.Windows.Forms.TextBox();
            this.dataGridView_Services = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button_Pay = new System.Windows.Forms.Button();
            this.label_Title = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox_Cash = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.textBox_CurAmtToPay = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.button_Cancel = new System.Windows.Forms.Button();
            this.comboBox_PayMethod = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox_MiddleName = new System.Windows.Forms.TextBox();
            this.textBox_FirstName = new System.Windows.Forms.TextBox();
            this.textBox_PatientID = new System.Windows.Forms.TextBox();
            this.textBox_LastName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.textBox_Gender = new System.Windows.Forms.TextBox();
            this.textBox_Age = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.textBox_Amount = new System.Windows.Forms.TextBox();
            this.textBox_Paid = new System.Windows.Forms.TextBox();
            this.textBox_Category = new System.Windows.Forms.TextBox();
            this.textBox_Service = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Services)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.panel1.Location = new System.Drawing.Point(684, 435);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(556, 4);
            this.panel1.TabIndex = 75;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(913, 219);
            this.label9.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(137, 25);
            this.label9.TabIndex = 67;
            this.label9.Text = "Payment Status:";
            // 
            // label_InfoTitle
            // 
            this.label_InfoTitle.AutoSize = true;
            this.label_InfoTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_InfoTitle.Location = new System.Drawing.Point(681, 213);
            this.label_InfoTitle.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label_InfoTitle.Name = "label_InfoTitle";
            this.label_InfoTitle.Size = new System.Drawing.Size(138, 31);
            this.label_InfoTitle.TabIndex = 66;
            this.label_InfoTitle.Text = "Service Info";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(20, 179);
            this.label6.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(181, 31);
            this.label6.TabIndex = 65;
            this.label6.Text = "Unpaid Services";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(682, 348);
            this.label12.Margin = new System.Windows.Forms.Padding(3);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(67, 25);
            this.label12.TabIndex = 51;
            this.label12.Text = "Service";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(682, 266);
            this.label10.Margin = new System.Windows.Forms.Padding(3);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(84, 25);
            this.label10.TabIndex = 50;
            this.label10.Text = "Category";
            // 
            // textBox_PaymentStatus
            // 
            this.textBox_PaymentStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_PaymentStatus.Location = new System.Drawing.Point(1056, 213);
            this.textBox_PaymentStatus.Name = "textBox_PaymentStatus";
            this.textBox_PaymentStatus.ReadOnly = true;
            this.textBox_PaymentStatus.Size = new System.Drawing.Size(187, 34);
            this.textBox_PaymentStatus.TabIndex = 58;
            // 
            // dataGridView_Services
            // 
            this.dataGridView_Services.AllowUserToAddRows = false;
            this.dataGridView_Services.AllowUserToDeleteRows = false;
            this.dataGridView_Services.AllowUserToResizeRows = false;
            this.dataGridView_Services.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView_Services.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Services.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn8,
            this.Column6});
            this.dataGridView_Services.Location = new System.Drawing.Point(26, 213);
            this.dataGridView_Services.MultiSelect = false;
            this.dataGridView_Services.Name = "dataGridView_Services";
            this.dataGridView_Services.RowHeadersVisible = false;
            this.dataGridView_Services.RowHeadersWidth = 51;
            this.dataGridView_Services.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dataGridView_Services.RowTemplate.Height = 30;
            this.dataGridView_Services.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_Services.Size = new System.Drawing.Size(640, 508);
            this.dataGridView_Services.TabIndex = 68;
            this.dataGridView_Services.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView_Services_CellMouseClick);
            this.dataGridView_Services.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView_Services_CellMouseDoubleClick);
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.FillWeight = 120F;
            this.dataGridViewTextBoxColumn4.HeaderText = "Category";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.FillWeight = 300F;
            this.dataGridViewTextBoxColumn5.HeaderText = "Service";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.dataGridViewTextBoxColumn8.DefaultCellStyle = dataGridViewCellStyle5;
            this.dataGridViewTextBoxColumn8.FillWeight = 90F;
            this.dataGridViewTextBoxColumn8.HeaderText = "Amount";
            this.dataGridViewTextBoxColumn8.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.ReadOnly = true;
            // 
            // Column6
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.Column6.DefaultCellStyle = dataGridViewCellStyle6;
            this.Column6.FillWeight = 90F;
            this.Column6.HeaderText = "Paid";
            this.Column6.MinimumWidth = 6;
            this.Column6.Name = "Column6";
            this.Column6.ReadOnly = true;
            // 
            // button_Pay
            // 
            this.button_Pay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button_Pay.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Pay.Location = new System.Drawing.Point(968, 661);
            this.button_Pay.Name = "button_Pay";
            this.button_Pay.Size = new System.Drawing.Size(275, 60);
            this.button_Pay.TabIndex = 64;
            this.button_Pay.Text = "PAY";
            this.button_Pay.UseVisualStyleBackColor = true;
            this.button_Pay.Click += new System.EventHandler(this.button_Pay_Click);
            // 
            // label_Title
            // 
            this.label_Title.AutoSize = true;
            this.label_Title.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Title.Location = new System.Drawing.Point(19, 26);
            this.label_Title.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label_Title.Name = "label_Title";
            this.label_Title.Size = new System.Drawing.Size(249, 41);
            this.label_Title.TabIndex = 43;
            this.label_Title.Text = "Process Payment";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(681, 452);
            this.label3.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(103, 31);
            this.label3.TabIndex = 66;
            this.label3.Text = "Payment";
            // 
            // textBox_Cash
            // 
            this.textBox_Cash.Font = new System.Drawing.Font("Consolas", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Cash.Location = new System.Drawing.Point(1033, 603);
            this.textBox_Cash.Name = "textBox_Cash";
            this.textBox_Cash.Size = new System.Drawing.Size(210, 39);
            this.textBox_Cash.TabIndex = 78;
            this.textBox_Cash.Text = "0";
            this.textBox_Cash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.textBox_Cash.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox_Cash_KeyPress);
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(959, 608);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(68, 28);
            this.label21.TabIndex = 76;
            this.label21.Text = "CASH:";
            // 
            // textBox_CurAmtToPay
            // 
            this.textBox_CurAmtToPay.Font = new System.Drawing.Font("Consolas", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_CurAmtToPay.Location = new System.Drawing.Point(1033, 551);
            this.textBox_CurAmtToPay.Name = "textBox_CurAmtToPay";
            this.textBox_CurAmtToPay.ReadOnly = true;
            this.textBox_CurAmtToPay.Size = new System.Drawing.Size(210, 39);
            this.textBox_CurAmtToPay.TabIndex = 79;
            this.textBox_CurAmtToPay.Text = "0";
            this.textBox_CurAmtToPay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(741, 556);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(284, 28);
            this.label20.TabIndex = 77;
            this.label20.Text = "TOTAL AMOUNT LEFT TO PAY:";
            // 
            // button_Cancel
            // 
            this.button_Cancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button_Cancel.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Cancel.Location = new System.Drawing.Point(684, 661);
            this.button_Cancel.Name = "button_Cancel";
            this.button_Cancel.Size = new System.Drawing.Size(275, 60);
            this.button_Cancel.TabIndex = 64;
            this.button_Cancel.Text = "CANCEL";
            this.button_Cancel.UseVisualStyleBackColor = true;
            this.button_Cancel.Click += new System.EventHandler(this.button_Cancel_Click);
            // 
            // comboBox_PayMethod
            // 
            this.comboBox_PayMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_PayMethod.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_PayMethod.FormattingEnabled = true;
            this.comboBox_PayMethod.Items.AddRange(new object[] {
            "CASH",
            "CREDIT",
            "CHEQUE",
            "MOBILE PAYMENT",
            "DIGITAL WALLET"});
            this.comboBox_PayMethod.Location = new System.Drawing.Point(1033, 500);
            this.comboBox_PayMethod.Name = "comboBox_PayMethod";
            this.comboBox_PayMethod.Size = new System.Drawing.Size(210, 36);
            this.comboBox_PayMethod.TabIndex = 80;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(831, 503);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(194, 28);
            this.label4.TabIndex = 77;
            this.label4.Text = "PAYMENT METHOD:";
            // 
            // textBox_MiddleName
            // 
            this.textBox_MiddleName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_MiddleName.Location = new System.Drawing.Point(780, 125);
            this.textBox_MiddleName.Name = "textBox_MiddleName";
            this.textBox_MiddleName.ReadOnly = true;
            this.textBox_MiddleName.Size = new System.Drawing.Size(267, 34);
            this.textBox_MiddleName.TabIndex = 98;
            this.textBox_MiddleName.Text = "Carlos";
            // 
            // textBox_FirstName
            // 
            this.textBox_FirstName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_FirstName.Location = new System.Drawing.Point(443, 125);
            this.textBox_FirstName.Name = "textBox_FirstName";
            this.textBox_FirstName.ReadOnly = true;
            this.textBox_FirstName.Size = new System.Drawing.Size(331, 34);
            this.textBox_FirstName.TabIndex = 97;
            this.textBox_FirstName.Text = "Dave Laurence";
            // 
            // textBox_PatientID
            // 
            this.textBox_PatientID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_PatientID.Location = new System.Drawing.Point(23, 125);
            this.textBox_PatientID.Name = "textBox_PatientID";
            this.textBox_PatientID.ReadOnly = true;
            this.textBox_PatientID.Size = new System.Drawing.Size(127, 34);
            this.textBox_PatientID.TabIndex = 103;
            this.textBox_PatientID.Text = "16";
            this.textBox_PatientID.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // textBox_LastName
            // 
            this.textBox_LastName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_LastName.Location = new System.Drawing.Point(156, 125);
            this.textBox_LastName.Name = "textBox_LastName";
            this.textBox_LastName.ReadOnly = true;
            this.textBox_LastName.Size = new System.Drawing.Size(281, 34);
            this.textBox_LastName.TabIndex = 96;
            this.textBox_LastName.Text = "Tolentino";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(778, 94);
            this.label1.Margin = new System.Windows.Forms.Padding(3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 25);
            this.label1.TabIndex = 101;
            this.label1.Text = "Middle Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(441, 94);
            this.label2.Margin = new System.Windows.Forms.Padding(3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 25);
            this.label2.TabIndex = 100;
            this.label2.Text = "First Name";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(21, 94);
            this.label7.Margin = new System.Windows.Forms.Padding(3);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(88, 25);
            this.label7.TabIndex = 99;
            this.label7.Text = "Patient ID";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(154, 94);
            this.label8.Margin = new System.Windows.Forms.Padding(3);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(95, 25);
            this.label8.TabIndex = 102;
            this.label8.Text = "Last Name";
            // 
            // textBox_Gender
            // 
            this.textBox_Gender.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Gender.Location = new System.Drawing.Point(1053, 125);
            this.textBox_Gender.Name = "textBox_Gender";
            this.textBox_Gender.ReadOnly = true;
            this.textBox_Gender.Size = new System.Drawing.Size(100, 34);
            this.textBox_Gender.TabIndex = 94;
            this.textBox_Gender.Text = "Male";
            this.textBox_Gender.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox_Age
            // 
            this.textBox_Age.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Age.Location = new System.Drawing.Point(1159, 125);
            this.textBox_Age.Name = "textBox_Age";
            this.textBox_Age.ReadOnly = true;
            this.textBox_Age.Size = new System.Drawing.Size(80, 34);
            this.textBox_Age.TabIndex = 95;
            this.textBox_Age.Text = "19";
            this.textBox_Age.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(1051, 94);
            this.label13.Margin = new System.Windows.Forms.Padding(3);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(69, 25);
            this.label13.TabIndex = 92;
            this.label13.Text = "Gender";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(1157, 94);
            this.label14.Margin = new System.Windows.Forms.Padding(3);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(44, 25);
            this.label14.TabIndex = 93;
            this.label14.Text = "Age";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(966, 266);
            this.label5.Margin = new System.Windows.Forms.Padding(3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 25);
            this.label5.TabIndex = 50;
            this.label5.Text = "Amount";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(966, 348);
            this.label11.Margin = new System.Windows.Forms.Padding(3);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(45, 25);
            this.label11.TabIndex = 51;
            this.label11.Text = "Paid";
            // 
            // textBox_Amount
            // 
            this.textBox_Amount.Font = new System.Drawing.Font("Consolas", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Amount.Location = new System.Drawing.Point(968, 297);
            this.textBox_Amount.Name = "textBox_Amount";
            this.textBox_Amount.ReadOnly = true;
            this.textBox_Amount.Size = new System.Drawing.Size(275, 34);
            this.textBox_Amount.TabIndex = 60;
            this.textBox_Amount.Text = "0";
            // 
            // textBox_Paid
            // 
            this.textBox_Paid.Font = new System.Drawing.Font("Consolas", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Paid.Location = new System.Drawing.Point(968, 379);
            this.textBox_Paid.Name = "textBox_Paid";
            this.textBox_Paid.ReadOnly = true;
            this.textBox_Paid.Size = new System.Drawing.Size(275, 34);
            this.textBox_Paid.TabIndex = 61;
            this.textBox_Paid.Text = "0";
            // 
            // textBox_Category
            // 
            this.textBox_Category.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Category.Location = new System.Drawing.Point(684, 297);
            this.textBox_Category.Name = "textBox_Category";
            this.textBox_Category.ReadOnly = true;
            this.textBox_Category.Size = new System.Drawing.Size(267, 34);
            this.textBox_Category.TabIndex = 98;
            // 
            // textBox_Service
            // 
            this.textBox_Service.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Service.Location = new System.Drawing.Point(684, 379);
            this.textBox_Service.Name = "textBox_Service";
            this.textBox_Service.ReadOnly = true;
            this.textBox_Service.Size = new System.Drawing.Size(267, 34);
            this.textBox_Service.TabIndex = 98;
            // 
            // ProcessPaymentPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.textBox_Service);
            this.Controls.Add(this.textBox_Category);
            this.Controls.Add(this.textBox_MiddleName);
            this.Controls.Add(this.textBox_FirstName);
            this.Controls.Add(this.textBox_PatientID);
            this.Controls.Add(this.textBox_LastName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.textBox_Gender);
            this.Controls.Add(this.textBox_Age);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.comboBox_PayMethod);
            this.Controls.Add(this.textBox_Cash);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.textBox_CurAmtToPay);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label_InfoTitle);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.textBox_Paid);
            this.Controls.Add(this.textBox_Amount);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.textBox_PaymentStatus);
            this.Controls.Add(this.dataGridView_Services);
            this.Controls.Add(this.button_Cancel);
            this.Controls.Add(this.button_Pay);
            this.Controls.Add(this.label_Title);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "ProcessPaymentPage";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Size = new System.Drawing.Size(1262, 740);
            this.VisibleChanged += new System.EventHandler(this.ProcessPaymentPage_VisibleChanged);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Services)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label_InfoTitle;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox textBox_PaymentStatus;
        private System.Windows.Forms.DataGridView dataGridView_Services;
        private System.Windows.Forms.Button button_Pay;
        private System.Windows.Forms.Label label_Title;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox_Cash;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox textBox_CurAmtToPay;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Button button_Cancel;
        private System.Windows.Forms.ComboBox comboBox_PayMethod;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox_MiddleName;
        private System.Windows.Forms.TextBox textBox_FirstName;
        private System.Windows.Forms.TextBox textBox_PatientID;
        private System.Windows.Forms.TextBox textBox_LastName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox textBox_Gender;
        private System.Windows.Forms.TextBox textBox_Age;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox textBox_Amount;
        private System.Windows.Forms.TextBox textBox_Paid;
        private System.Windows.Forms.TextBox textBox_Category;
        private System.Windows.Forms.TextBox textBox_Service;
    }
}
