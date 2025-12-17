namespace RetieersManagementDesktop1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            dataGridView1 = new DataGridView();
            btnSave = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtFullName = new TextBox();
            cmbType = new ComboBox();
            dtRetirementDate = new DateTimePicker();
            txtNationalID = new TextBox();
            txtPension = new TextBox();
            txtNotes = new TextBox();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnPrint = new Button();
            btnPrintSingle = new Button();
            btnExportToPdf = new Button();
            label7 = new Label();
            btnViewLogs = new Button();
            btnManageEmployees = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.BackgroundColor = Color.FromArgb(246, 240, 240);
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(-1, 227);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(806, 220);
            dataGridView1.TabIndex = 0;
            //dataGridView1.AutoSizeColumnModeChanged += ColumnHeader;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Transparent;
            btnSave.Location = new Point(438, 161);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 1;
            btnSave.Text = "حفظ";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(357, 188);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "حذف";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(438, 189);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 3;
            btnUpdate.Text = "تعديل";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(722, 31);
            label1.Name = "label1";
            label1.Padding = new Padding(3, 2, 3, 2);
            label1.Size = new Size(81, 19);
            label1.TabIndex = 4;
            label1.Text = "الأسم بالكامل ";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(718, 59);
            label2.Name = "label2";
            label2.Padding = new Padding(3, 2, 3, 2);
            label2.Size = new Size(77, 19);
            label2.TabIndex = 5;
            label2.Text = "الرقم الوطني";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(728, 91);
            label3.Name = "label3";
            label3.Padding = new Padding(3, 2, 3, 2);
            label3.Size = new Size(66, 19);
            label3.TabIndex = 6;
            label3.Text = "نوع التقاعد";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(722, 128);
            label4.Name = "label4";
            label4.Padding = new Padding(3, 2, 3, 2);
            label4.Size = new Size(73, 19);
            label4.TabIndex = 7;
            label4.Text = "تاريخ التقاعد";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(709, 161);
            label5.Name = "label5";
            label5.Padding = new Padding(3, 2, 3, 2);
            label5.Size = new Size(90, 19);
            label5.TabIndex = 8;
            label5.Text = "المعاش الشهري";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.Location = new Point(736, 193);
            label6.Name = "label6";
            label6.Padding = new Padding(3, 2, 3, 2);
            label6.Size = new Size(58, 19);
            label6.TabIndex = 9;
            label6.Text = "ملاحظات";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(519, 28);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(121, 23);
            txtFullName.TabIndex = 10;
            txtFullName.TextChanged += textBox1_TextChanged;
            // 
            // cmbType
            // 
            cmbType.FormattingEnabled = true;
            cmbType.Items.AddRange(new object[] { "طبي", "بلوغ السن", "مُبكر ", "إعفاء " });
            cmbType.Location = new Point(519, 91);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(121, 23);
            cmbType.TabIndex = 11;
            // 
            // dtRetirementDate
            // 
            dtRetirementDate.Location = new Point(515, 126);
            dtRetirementDate.Name = "dtRetirementDate";
            dtRetirementDate.Size = new Size(200, 23);
            dtRetirementDate.TabIndex = 12;
            // 
            // txtNationalID
            // 
            txtNationalID.Location = new Point(519, 59);
            txtNationalID.Name = "txtNationalID";
            txtNationalID.Size = new Size(121, 23);
            txtNationalID.TabIndex = 13;
            // 
            // txtPension
            // 
            txtPension.Location = new Point(519, 161);
            txtPension.Name = "txtPension";
            txtPension.Size = new Size(121, 23);
            txtPension.TabIndex = 14;
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(519, 189);
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(121, 23);
            txtNotes.TabIndex = 15;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 178);
            lblSearch.Location = new Point(12, 193);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(89, 15);
            lblSearch.TabIndex = 16;
            lblSearch.Text = "المراد البحث عنه ";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(107, 190);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(154, 23);
            txtSearch.TabIndex = 17;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(267, 190);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 22);
            btnSearch.TabIndex = 18;
            btnSearch.Text = "بحث";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnPrint
            // 
            btnPrint.Location = new Point(357, 161);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(75, 23);
            btnPrint.TabIndex = 19;
            btnPrint.Text = "طباعة";
            btnPrint.UseVisualStyleBackColor = true;
            btnPrint.Click += btnPrint_Click;
            // 
            // btnPrintSingle
            // 
            btnPrintSingle.Location = new Point(346, 132);
            btnPrintSingle.Name = "btnPrintSingle";
            btnPrintSingle.Size = new Size(86, 23);
            btnPrintSingle.TabIndex = 20;
            btnPrintSingle.Text = "طباعة متقاعد";
            btnPrintSingle.UseVisualStyleBackColor = true;
            btnPrintSingle.Click += btnPrintSingle_Click;
            // 
            // btnExportToPdf
            // 
            btnExportToPdf.Location = new Point(438, 132);
            btnExportToPdf.Name = "btnExportToPdf";
            btnExportToPdf.Size = new Size(75, 23);
            btnExportToPdf.TabIndex = 21;
            btnExportToPdf.Text = "تصدير";
            btnExportToPdf.UseVisualStyleBackColor = true;
            btnExportToPdf.Click += btnExportToPdf_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.White;
            label7.BorderStyle = BorderStyle.Fixed3D;
            label7.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(303, 19);
            label7.Name = "label7";
            label7.Size = new Size(177, 34);
            label7.TabIndex = 22;
            label7.Text = "سجل المتقاعدين";
            // 
            // btnViewLogs
            // 
            btnViewLogs.Location = new Point(172, 161);
            btnViewLogs.Name = "btnViewLogs";
            btnViewLogs.Size = new Size(89, 23);
            btnViewLogs.TabIndex = 23;
            btnViewLogs.Text = "عرض السجل";
            btnViewLogs.UseVisualStyleBackColor = true;
            btnViewLogs.Click += btnViewLogs_Click;
            // 
            // btnManageEmployees
            // 
            btnManageEmployees.Location = new Point(172, 132);
            btnManageEmployees.Name = "btnManageEmployees";
            btnManageEmployees.Size = new Size(89, 23);
            btnManageEmployees.TabIndex = 24;
            btnManageEmployees.Text = "إدارة الموظفين";
            btnManageEmployees.UseVisualStyleBackColor = true;
            btnManageEmployees.Click += btnManageEmployees_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 226, 177);
            ClientSize = new Size(808, 450);
            Controls.Add(btnManageEmployees);
            Controls.Add(btnViewLogs);
            Controls.Add(label7);
            Controls.Add(btnExportToPdf);
            Controls.Add(btnPrintSingle);
            Controls.Add(btnPrint);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(txtNotes);
            Controls.Add(txtPension);
            Controls.Add(txtNationalID);
            Controls.Add(dtRetirementDate);
            Controls.Add(cmbType);
            Controls.Add(txtFullName);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnSave);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            Text = "Retirees Management System";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnSave;
        private Button btnDelete;
        private Button btnUpdate;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtFullName;
        private ComboBox cmbType;
        private DateTimePicker dtRetirementDate;
        private TextBox txtNationalID;
        private TextBox txtPension;
        private TextBox txtNotes;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnPrint;
        private Button btnPrintSingle;
        private Button btnExportToPdf;
        private Label label7;
        private Button btnViewLogs;
        private Button btnManageEmployees;
    }
}
