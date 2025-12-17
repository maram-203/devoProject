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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("يرجى إدخال اسم المستخدم وكلمة المرور.");
                return;
            }

            using var context = new ApplicationDbContext();
            var user = context.Employee
                .FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user != null)
            {
                Form1 mainForm = new Form1(user);
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة ❌");
            }
        }
    }
}
