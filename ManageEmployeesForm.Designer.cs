namespace RetieersManagementDesktop1
{
    partial class ManageEmployeesForm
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            dataGridViewEmployees = new DataGridView();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            cmbRole = new ComboBox();
            btnAdd = new Button();
            btnDeleteEmp = new Button();
            btnEdit = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEmployees).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(310, 23);
            label1.Name = "label1";
            label1.Size = new Size(145, 32);
            label1.TabIndex = 0;
            label1.Text = "إدارة الموظفين";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(696, 72);
            label2.Name = "label2";
            label2.Size = new Size(87, 17);
            label2.TabIndex = 1;
            label2.Text = "اسم المستخدم";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(705, 111);
            label3.Name = "label3";
            label3.Size = new Size(69, 17);
            label3.TabIndex = 2;
            label3.Text = "كلمة المرور";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label4.Location = new Point(731, 154);
            label4.Name = "label4";
            label4.Size = new Size(34, 17);
            label4.TabIndex = 3;
            label4.Text = "الدور";
            // 
            // dataGridViewEmployees
            // 
            dataGridViewEmployees.BackgroundColor = Color.FromArgb(246, 240, 240);
            dataGridViewEmployees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewEmployees.Location = new Point(2, 184);
            dataGridViewEmployees.Name = "dataGridViewEmployees";
            dataGridViewEmployees.Size = new Size(797, 265);
            dataGridViewEmployees.TabIndex = 4;
            dataGridViewEmployees.CellContentClick += dataGridViewEmployees_CellContentClick;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(554, 71);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(118, 23);
            txtUsername.TabIndex = 5;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(554, 110);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(118, 23);
            txtPassword.TabIndex = 6;
            // 
            // cmbRole
            // 
            cmbRole.FormattingEnabled = true;
            cmbRole.Location = new Point(551, 148);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(121, 23);
            cmbRole.TabIndex = 7;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(435, 147);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "إضافة";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDeleteEmp
            // 
            btnDeleteEmp.Location = new Point(273, 147);
            btnDeleteEmp.Name = "btnDeleteEmp";
            btnDeleteEmp.Size = new Size(75, 23);
            btnDeleteEmp.TabIndex = 9;
            btnDeleteEmp.Text = "حذف";
            btnDeleteEmp.UseVisualStyleBackColor = true;
            btnDeleteEmp.Click += btnDeleteEmp_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(354, 147);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(75, 23);
            btnEdit.TabIndex = 10;
            btnEdit.Text = "تعديل";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // ManageEmployeesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 226, 177);
            ClientSize = new Size(800, 450);
            Controls.Add(btnEdit);
            Controls.Add(btnDeleteEmp);
            Controls.Add(btnAdd);
            Controls.Add(cmbRole);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(dataGridViewEmployees);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ManageEmployeesForm";
            Text = "ManageEmployeesForm";
            Load += ManageEmployeesForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewEmployees).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private DataGridView dataGridViewEmployees;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private ComboBox cmbRole;
        private Button btnAdd;
        private Button btnDeleteEmp;
        private Button btnEdit;
    }
}