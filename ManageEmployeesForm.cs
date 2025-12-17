using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RetieersManagementDesktop1.Models;

namespace RetieersManagementDesktop1
{
    public partial class ManageEmployeesForm : Form
    {
        public ManageEmployeesForm()
        {
            InitializeComponent();
        }
        private void ManageEmployeesForm_Load(object sender, EventArgs e)
        {
            LoadEmployees();

            cmbRole.Items.AddRange(new string[] { "Admin", "Employee" });
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dataGridViewEmployees_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dataGridViewEmployees.Rows[e.RowIndex];
                txtUsername.Text = row.Cells["Username"].Value.ToString();
                cmbRole.Text = row.Cells["Role"].Value.ToString();
                selectedId = Convert.ToInt32(row.Cells["UserID"].Value);
            }

        }
        private void LoadEmployees()
        {
            using var context = new ApplicationDbContext();
            var employees = context.Employee
                .Select(emp => new { emp.UserId, emp.Username, emp.Role })
                .ToList();

            dataGridViewEmployees.DataSource = employees;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "" || txtPassword.Text == "" || cmbRole.Text == "")
            {
                MessageBox.Show("يرجى تعبئة جميع الحقول.");
                return;
            }

            using var context = new ApplicationDbContext();
            var exists = context.Employee.Any(u => u.Username == txtUsername.Text);
            if (exists)
            {
                MessageBox.Show("اسم المستخدم موجود مسبقًا.");
                return;
            }

            var newEmp = new Employee
            {
                Username = txtUsername.Text,
                Password = txtPassword.Text,
                Role = cmbRole.Text
            };

            context.Employee.Add(newEmp);
            context.SaveChanges();

            LoadEmployees();
            ClearFields();
            MessageBox.Show("تمت إضافة الموظف بنجاح ✅");
        }

        private int selectedId;

        private void btnEdit_Click(object sender, EventArgs e)
        {
            using var context = new ApplicationDbContext();
            var emp = context.Employee.Find(selectedId);
            if (emp != null)
            {
                emp.Username = txtUsername.Text;
                emp.Password = txtPassword.Text;
                emp.Role = cmbRole.Text;
                context.SaveChanges();

                LoadEmployees();
                ClearFields();
                MessageBox.Show("تم تعديل بيانات الموظف.");
            }

        }

        private void btnDeleteEmp_Click(object sender, EventArgs e)
        {
            using var context = new ApplicationDbContext();
            var emp = context.Employee.Find(selectedId);
            if (emp != null)
            {
                context.Employee.Remove(emp);
                context.SaveChanges();

                LoadEmployees();
                ClearFields();
                MessageBox.Show("تم حذف الموظف.");
            }
        }
        private void ClearFields()
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
            cmbRole.SelectedIndex = -1;
            selectedId = 0;
        }

    }
}
