namespace PatientBillingSystem.Pages
{
    partial class NotificationsPage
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button_Delete = new System.Windows.Forms.Button();
            this.button_MarkAsRead = new System.Windows.Forms.Button();
            this.textBox_PageNumber = new System.Windows.Forms.TextBox();
            this.button_Prev = new System.Windows.Forms.Button();
            this.button_Next = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView_Notifications = new System.Windows.Forms.DataGridView();
            this.Column9 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Notifications)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.button_Delete);
            this.panel1.Controls.Add(this.button_MarkAsRead);
            this.panel1.Controls.Add(this.textBox_PageNumber);
            this.panel1.Controls.Add(this.button_Prev);
            this.panel1.Controls.Add(this.button_Next);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(16, 16);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1230, 90);
            this.panel1.TabIndex = 20;
            // 
            // button_Delete
            // 
            this.button_Delete.Font = new System.Drawing.Font("Segoe UI", 10.8F);
            this.button_Delete.Location = new System.Drawing.Point(157, 44);
            this.button_Delete.Name = "button_Delete";
            this.button_Delete.Size = new System.Drawing.Size(118, 40);
            this.button_Delete.TabIndex = 22;
            this.button_Delete.Text = "Delete";
            this.button_Delete.UseVisualStyleBackColor = true;
            this.button_Delete.Click += new System.EventHandler(this.button_Delete_Click);
            // 
            // button_MarkAsRead
            // 
            this.button_MarkAsRead.Font = new System.Drawing.Font("Segoe UI", 10.8F);
            this.button_MarkAsRead.Location = new System.Drawing.Point(3, 44);
            this.button_MarkAsRead.Name = "button_MarkAsRead";
            this.button_MarkAsRead.Size = new System.Drawing.Size(148, 40);
            this.button_MarkAsRead.TabIndex = 21;
            this.button_MarkAsRead.Text = "Mark As Read";
            this.button_MarkAsRead.UseVisualStyleBackColor = true;
            this.button_MarkAsRead.Click += new System.EventHandler(this.button_MarkAsRead_Click);
            // 
            // textBox_PageNumber
            // 
            this.textBox_PageNumber.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.textBox_PageNumber.Location = new System.Drawing.Point(1087, 44);
            this.textBox_PageNumber.Name = "textBox_PageNumber";
            this.textBox_PageNumber.Size = new System.Drawing.Size(84, 39);
            this.textBox_PageNumber.TabIndex = 20;
            this.textBox_PageNumber.Text = "1";
            this.textBox_PageNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // button_Prev
            // 
            this.button_Prev.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.button_Prev.Location = new System.Drawing.Point(1031, 44);
            this.button_Prev.Name = "button_Prev";
            this.button_Prev.Size = new System.Drawing.Size(50, 40);
            this.button_Prev.TabIndex = 19;
            this.button_Prev.Text = "<";
            this.button_Prev.UseVisualStyleBackColor = true;
            this.button_Prev.Click += new System.EventHandler(this.button_Prev_Click);
            // 
            // button_Next
            // 
            this.button_Next.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.button_Next.Location = new System.Drawing.Point(1177, 44);
            this.button_Next.Name = "button_Next";
            this.button_Next.Size = new System.Drawing.Size(50, 40);
            this.button_Next.TabIndex = 18;
            this.button_Next.Text = ">";
            this.button_Next.UseVisualStyleBackColor = true;
            this.button_Next.Click += new System.EventHandler(this.button_Next_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(148, 31);
            this.label1.TabIndex = 16;
            this.label1.Text = "Notifications";
            // 
            // dataGridView_Notifications
            // 
            this.dataGridView_Notifications.AllowUserToAddRows = false;
            this.dataGridView_Notifications.AllowUserToDeleteRows = false;
            this.dataGridView_Notifications.AllowUserToResizeRows = false;
            this.dataGridView_Notifications.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dataGridView_Notifications.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView_Notifications.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dataGridView_Notifications.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Notifications.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column9,
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4});
            this.dataGridView_Notifications.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView_Notifications.GridColor = System.Drawing.SystemColors.Control;
            this.dataGridView_Notifications.Location = new System.Drawing.Point(16, 106);
            this.dataGridView_Notifications.MultiSelect = false;
            this.dataGridView_Notifications.Name = "dataGridView_Notifications";
            this.dataGridView_Notifications.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dataGridView_Notifications.RowHeadersVisible = false;
            this.dataGridView_Notifications.RowHeadersWidth = 51;
            this.dataGridView_Notifications.RowTemplate.Height = 30;
            this.dataGridView_Notifications.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_Notifications.Size = new System.Drawing.Size(1230, 618);
            this.dataGridView_Notifications.TabIndex = 21;
            this.dataGridView_Notifications.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_Notifications_CellContentClick);
            this.dataGridView_Notifications.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView_Notifications_CellMouseClick);
            // 
            // Column9
            // 
            this.Column9.HeaderText = "";
            this.Column9.MinimumWidth = 6;
            this.Column9.Name = "Column9";
            this.Column9.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column9.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Column9.Width = 60;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Title";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 300;
            // 
            // Column2
            // 
            this.Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column2.HeaderText = "Description";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // Column3
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Column3.DefaultCellStyle = dataGridViewCellStyle1;
            this.Column3.HeaderText = "Sent";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 250;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "Read?";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            this.Column4.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Column4.Width = 60;
            // 
            // NotificationsPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dataGridView_Notifications);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "NotificationsPage";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Size = new System.Drawing.Size(1262, 740);
            this.VisibleChanged += new System.EventHandler(this.NotificationsPage_VisibleChanged);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Notifications)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView_Notifications;
        private System.Windows.Forms.Button button_Next;
        private System.Windows.Forms.Button button_Prev;
        private System.Windows.Forms.TextBox textBox_PageNumber;
        private System.Windows.Forms.Button button_MarkAsRead;
        private System.Windows.Forms.Button button_Delete;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Column9;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Column4;
    }
}
