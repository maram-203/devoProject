using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.ApplicationServices;
using RetieersManagementDesktop1.Models;

namespace RetieersManagementDesktop1
{
    public partial class AuditLogForm : Form

    {
        private readonly Employee _currentUser;

        public AuditLogForm(Employee user)
        {
            InitializeComponent();
            _currentUser = user;
        }

        private void AuditLogForm_Load(object sender, EventArgs e)
        {
            using var context = new ApplicationDbContext();
            if (_currentUser.Role.ToLower() != "admin")
            {
                MessageBox.Show("غير مصرح لك بالوصول إلى هذه الصفحة ❌");
                this.Close();
            }
            else
            {

                //  تحميل المستخدمين من قاعدة البيانات
                var users = context.Employee
                    .Select(u => new { u.UserId, u.Username })
                    .ToList();

                // إضافة خيار "الكل" في أول القائمة
                users.Insert(0, new { UserId = 0, Username = "الكل" });

                //  ربط ComboBox بالمصدر
                cmbUsers.DataSource = users;
                cmbUsers.DisplayMember = "Username";
                cmbUsers.ValueMember = "UserId";


                LoadAuditLogs();
            }
        }
        private void LoadAuditLogs()
        {
            using var context = new ApplicationDbContext();

            int? selectedUserId = cmbUsers.SelectedValue as int?;
            DateTime fromDate = dtFrom.Value.Date;
            DateTime toDate = dtTo.Value.Date.AddDays(1); // يشمل نهاية اليوم

            var query = context.AuditLogs
                .Include(log => log.User)
                .Where(log => log.ActionDate >= fromDate && log.ActionDate < toDate);

            if (selectedUserId.HasValue && selectedUserId.Value != 0)
            {
                query = query.Where(log => log.UserId == selectedUserId.Value);
            }

            var logs = query
                .OrderByDescending(log => log.ActionDate)
                .Select(log => new
                {
                    المستخدم = log.User != null ? log.User.Username : "غير معروف",
                    العملية = log.Action,
                    التاريخ = log.ActionDate
                })
                .ToList();

            dataGridViewLogs.DataSource = logs;
        }
        private void btnFilter_Click(object sender, EventArgs e)
        {
            LoadAuditLogs();
        }


    }
}
