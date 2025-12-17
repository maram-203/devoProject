using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using RetieersManagementDesktop1.Models;
using System.Data.SqlClient;

namespace RetieersManagementDesktop1
{
    public partial class Form1 : Form
    {
        // إضافة ? للمتغيرات التي قد تكون فارغة عند بدء التشغيل
        private readonly Employee? _currentUser;
        private int selectedId = -1;
        private int currentRow = 0;
        private PrintDocument printDocument = new PrintDocument();

        public Form1(Employee user)
        {
            InitializeComponent();
            _currentUser = user;
            printDocument.PrintPage += printDocument_PrintPage;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadRetirees();
            ApplyPermissions();
        }

        private void ApplyPermissions()
        {
            // التحقق من أن المستخدم ليس فارغاً قبل فحص الأدوار لضمان عدم الانهيار
            if (_currentUser == null) return;

            bool isEmployee = _currentUser.Role?.ToLower() == "employee";
            btnSave.Enabled = isEmployee;
            btnUpdate.Enabled = isEmployee;
            btnDelete.Enabled = isEmployee;

            bool isAdmin = _currentUser.Role?.ToLower() == "admin";
            btnManageEmployees.Visible = isAdmin;
            btnViewLogs.Visible = isAdmin;
        }

        private void LoadRetirees(string search = "")
        {
            try
            {
                using (var context = new ApplicationDbContext())
                {
                    // معالجة البحث بشكل آمن من الـ null
                    var data = context.Retirees
                        .Where(r => string.IsNullOrEmpty(search) ||
                                    (r.FullName != null && r.FullName.Contains(search)) ||
                                    (r.NationalId != null && r.NationalId.Contains(search)))
                        .ToList();
                    dataGridView1.DataSource = data;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل البيانات: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // استخدام ?? "" يضمن أن النص لن يكون null أبداً
                selectedId = Convert.ToInt32(row.Cells["RetireeId"].Value ?? 0);
                txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
                txtNationalID.Text = row.Cells["NationalId"].Value?.ToString() ?? "";
                cmbType.Text = row.Cells["RetirementType"].Value?.ToString() ?? "";

                // معالجة التاريخ بشكل آمن تماماً
                string? dateStr = row.Cells["RetirementDate"].Value?.ToString();
                if (!string.IsNullOrEmpty(dateStr) && DateTime.TryParse(dateStr, out DateTime resultDate))
                {
                    dtRetirementDate.Value = resultDate;
                }
                else
                {
                    dtRetirementDate.Value = DateTime.Now;
                }

                txtPension.Text = row.Cells["MonthlyPension"].Value?.ToString() ?? "0";
                txtNotes.Text = row.Cells["Notes"].Value?.ToString() ?? "";
            }
        }

        private void printDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (e.Graphics == null) return; // تأمين ضد null

            float y = 100;
            float x = e.MarginBounds.Right;
            Font font = new Font("Arial", 12, FontStyle.Bold);

            StringFormat sf = new StringFormat
            {
                FormatFlags = StringFormatFlags.DirectionRightToLeft,
                Alignment = StringAlignment.Near
            };

            e.Graphics.DrawString("الاسم", font, Brushes.Black, x, y, sf);
            e.Graphics.DrawString("الرقم الوطني", font, Brushes.Black, x - 200, y, sf);
            e.Graphics.DrawString("النوع", font, Brushes.Black, x - 350, y, sf);
            e.Graphics.DrawString("المعاش", font, Brushes.Black, x - 450, y, sf);

            y += 40;
            e.Graphics.DrawLine(Pens.Black, e.MarginBounds.Left, y, e.MarginBounds.Right, y);

            while (currentRow < dataGridView1.Rows.Count)
            {
                var row = dataGridView1.Rows[currentRow];
                if (row.IsNewRow) break;

                y += 30;
                // استخدام ?? "" لمنع تحذير null في الطباعة
                e.Graphics.DrawString(row.Cells["FullName"].Value?.ToString() ?? "", font, Brushes.Black, x, y, sf);
                e.Graphics.DrawString(row.Cells["NationalId"].Value?.ToString() ?? "", font, Brushes.Black, x - 200, y, sf);
                e.Graphics.DrawString(row.Cells["RetirementType"].Value?.ToString() ?? "", font, Brushes.Black, x - 350, y, sf);
                e.Graphics.DrawString(row.Cells["MonthlyPension"].Value?.ToString() ?? "0", font, Brushes.Black, x - 450, y, sf);

                currentRow++;
                if (y >= e.MarginBounds.Bottom - 50)
                {
                    e.HasMorePages = true;
                    return;
                }
            }
            e.HasMorePages = false;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadRetirees(txtSearch.Text.Trim());
        }
    }
}