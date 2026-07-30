namespace PatientBillingSystem.Pages
{
    partial class ViewDoctorAccountsPage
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
            this.button_RemoveDoc = new System.Windows.Forms.Button();
            this.button_SelectChangeDoc = new System.Windows.Forms.Button();
            this.label_AddEditAccount = new System.Windows.Forms.Label();
            this.textBox_DoctorID = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_Username = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView_DoctorAccounts = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.textBox_DoctorName = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_DoctorAccounts)).BeginInit();
            this.SuspendLayout();
            // 
            // button_Confirm
            // 
            this.button_Confirm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button_Confirm.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Confirm.Location = new System.Drawing.Point(968, 661);
            this.button_Confirm.Name = "button_Confirm";
            this.button_Confirm.Size = new System.Drawing.Size(275, 60);
            this.button_Confirm.TabIndex = 64;
            this.button_Confirm.Text = "OK";
            this.button_Confirm.UseVisualStyleBackColor = true;
            this.button_Confirm.Click += new System.EventHandler(this.button_Confirm_Click);
            // 
            // button_RemoveDoc
            // 
            this.button_RemoveDoc.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_RemoveDoc.Location = new System.Drawing.Point(1057, 233);
            this.button_RemoveDoc.Name = "button_RemoveDoc";
            this.button_RemoveDoc.Size = new System.Drawing.Size(186, 39);
            this.button_RemoveDoc.TabIndex = 61;
            this.button_RemoveDoc.Text = "REMOVE DOCTOR";
            this.button_RemoveDoc.UseVisualStyleBackColor = true;
            this.button_RemoveDoc.Click += new System.EventHandler(this.button_RemoveDoc_Click);
            // 
            // button_SelectChangeDoc
            // 
            this.button_SelectChangeDoc.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_SelectChangeDoc.Location = new System.Drawing.Point(865, 233);
            this.button_SelectChangeDoc.Name = "button_SelectChangeDoc";
            this.button_SelectChangeDoc.Size = new System.Drawing.Size(186, 39);
            this.button_SelectChangeDoc.TabIndex = 62;
            this.button_SelectChangeDoc.Text = "SELECT DOCTOR";
            this.button_SelectChangeDoc.UseVisualStyleBackColor = true;
            this.button_SelectChangeDoc.Click += new System.EventHandler(this.button_SelectChangeDoc_Click);
            // 
            // label_AddEditAccount
            // 
            this.label_AddEditAccount.AutoSize = true;
            this.label_AddEditAccount.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_AddEditAccount.Location = new System.Drawing.Point(733, 70);
            this.label_AddEditAccount.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.label_AddEditAccount.Name = "label_AddEditAccount";
            this.label_AddEditAccount.Size = new System.Drawing.Size(56, 31);
            this.label_AddEditAccount.TabIndex = 59;
            this.label_AddEditAccount.Text = "Info";
            // 
            // textBox_DoctorID
            // 
            this.textBox_DoctorID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_DoctorID.Location = new System.Drawing.Point(739, 235);
            this.textBox_DoctorID.Name = "textBox_DoctorID";
            this.textBox_DoctorID.ReadOnly = true;
            this.textBox_DoctorID.Size = new System.Drawing.Size(120, 34);
            this.textBox_DoctorID.TabIndex = 57;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(737, 204);
            this.label2.Margin = new System.Windows.Forms.Padding(3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 25);
            this.label2.TabIndex = 55;
            this.label2.Text = "Doctor ID";
            // 
            // textBox_Username
            // 
            this.textBox_Username.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_Username.Location = new System.Drawing.Point(739, 151);
            this.textBox_Username.Name = "textBox_Username";
            this.textBox_Username.ReadOnly = true;
            this.textBox_Username.Size = new System.Drawing.Size(504, 34);
            this.textBox_Username.TabIndex = 58;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(737, 120);
            this.label4.Margin = new System.Windows.Forms.Padding(3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(91, 25);
            this.label4.TabIndex = 56;
            this.label4.Text = "Username";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(13, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(236, 31);
            this.label1.TabIndex = 53;
            this.label1.Text = "Link Doctor Accounts";
            // 
            // dataGridView_DoctorAccounts
            // 
            this.dataGridView_DoctorAccounts.AllowUserToAddRows = false;
            this.dataGridView_DoctorAccounts.AllowUserToDeleteRows = false;
            this.dataGridView_DoctorAccounts.AllowUserToResizeRows = false;
            this.dataGridView_DoctorAccounts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_DoctorAccounts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column3,
            this.Column2});
            this.dataGridView_DoctorAccounts.Location = new System.Drawing.Point(19, 70);
            this.dataGridView_DoctorAccounts.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridView_DoctorAccounts.Name = "dataGridView_DoctorAccounts";
            this.dataGridView_DoctorAccounts.ReadOnly = true;
            this.dataGridView_DoctorAccounts.RowHeadersVisible = false;
            this.dataGridView_DoctorAccounts.RowHeadersWidth = 51;
            this.dataGridView_DoctorAccounts.RowTemplate.Height = 30;
            this.dataGridView_DoctorAccounts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_DoctorAccounts.Size = new System.Drawing.Size(708, 650);
            this.dataGridView_DoctorAccounts.TabIndex = 52;
            this.dataGridView_DoctorAccounts.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView_DoctorAccounts_CellMouseClick);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Username";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 200;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "DoctorID";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 125;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Doctor";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Width = 350;
            // 
            // textBox_DoctorName
            // 
            this.textBox_DoctorName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_DoctorName.Location = new System.Drawing.Point(739, 319);
            this.textBox_DoctorName.Name = "textBox_DoctorName";
            this.textBox_DoctorName.ReadOnly = true;
            this.textBox_DoctorName.Size = new System.Drawing.Size(504, 34);
            this.textBox_DoctorName.TabIndex = 66;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(737, 288);
            this.label3.Margin = new System.Windows.Forms.Padding(3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(119, 25);
            this.label3.TabIndex = 65;
            this.label3.Text = "Doctor Name";
            // 
            // ViewDoctorAccountsPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.textBox_DoctorName);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.button_Confirm);
            this.Controls.Add(this.button_RemoveDoc);
            this.Controls.Add(this.button_SelectChangeDoc);
            this.Controls.Add(this.label_AddEditAccount);
            this.Controls.Add(this.textBox_DoctorID);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox_Username);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView_DoctorAccounts);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "ViewDoctorAccountsPage";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Size = new System.Drawing.Size(1262, 740);
            this.VisibleChanged += new System.EventHandler(this.ViewDoctorAccountsPage_VisibleChanged);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_DoctorAccounts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button button_Confirm;
        private System.Windows.Forms.Button button_RemoveDoc;
        private System.Windows.Forms.Button button_SelectChangeDoc;
        private System.Windows.Forms.Label label_AddEditAccount;
        private System.Windows.Forms.TextBox textBox_DoctorID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox_Username;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView_DoctorAccounts;
        private System.Windows.Forms.TextBox textBox_DoctorName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
    }
}
