namespace RetieersManagementDesktop1
{
    partial class AuditLogForm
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
            cmbUsers = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnFilter = new Button();
            dtFrom = new DateTimePicker();
            dtTo = new DateTimePicker();
            label4 = new Label();
            dataGridViewLogs = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLogs).BeginInit();
            SuspendLayout();
            // 
            // cmbUsers
            // 
            cmbUsers.FormattingEnabled = true;
            cmbUsers.Location = new Point(542, 71);
            cmbUsers.Name = "cmbUsers";
            cmbUsers.Size = new Size(144, 23);
            cmbUsers.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(703, 79);
            label1.Name = "label1";
            label1.Size = new Size(72, 15);
            label1.TabIndex = 1;
            label1.Text = "اسم الموظف";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(723, 122);
            label2.Name = "label2";
            label2.Size = new Size(52, 15);
            label2.TabIndex = 2;
            label2.Text = "تاريخ من ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.BorderStyle = BorderStyle.Fixed3D;
            label3.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(341, 26);
            label3.Name = "label3";
            label3.Size = new Size(71, 32);
            label3.TabIndex = 3;
            label3.Text = "السجل";
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(611, 197);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(75, 23);
            btnFilter.TabIndex = 4;
            btnFilter.Text = "تصفية";
            btnFilter.UseVisualStyleBackColor = true;
            // 
            // dtFrom
            // 
            dtFrom.Location = new Point(486, 114);
            dtFrom.Name = "dtFrom";
            dtFrom.Size = new Size(200, 23);
            dtFrom.TabIndex = 5;
            // 
            // dtTo
            // 
            dtTo.Location = new Point(486, 153);
            dtTo.Name = "dtTo";
            dtTo.Size = new Size(200, 23);
            dtTo.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(723, 161);
            label4.Name = "label4";
            label4.Size = new Size(51, 15);
            label4.TabIndex = 7;
            label4.Text = "تاريخ إلى";
            // 
            // dataGridViewLogs
            // 
            dataGridViewLogs.BackgroundColor = Color.FromArgb(246, 240, 240);
            dataGridViewLogs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewLogs.Location = new Point(-1, 236);
            dataGridViewLogs.Name = "dataGridViewLogs";
            dataGridViewLogs.Size = new Size(799, 212);
            dataGridViewLogs.TabIndex = 8;
            // 
            // AuditLogForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 226, 177);
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewLogs);
            Controls.Add(label4);
            Controls.Add(dtTo);
            Controls.Add(dtFrom);
            Controls.Add(btnFilter);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbUsers);
            Name = "AuditLogForm";
            Text = "AuditLogForm";
            Load += AuditLogForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewLogs).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbUsers;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnFilter;
        private DateTimePicker dtFrom;
        private DateTimePicker dtTo;
        private Label label4;
        private DataGridView dataGridViewLogs;
    }
}