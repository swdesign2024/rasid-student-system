using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Tools;
using System.Drawing;

namespace Rasid
{
    public partial class Students : UserControl
    {
        string connStr => funcHelper.GetConnectionString();

        private CDataGridView dataGridStudents;
        private ComboBox comboStatus;
        private ComboBox comboGrade;
        private TextBox inputSearch;
        private bool isAdmin_User;
        public Students(bool isAdmin)
        {
            isAdmin_User = isAdmin;
            InitializeUI();
            RefreshAllUI(); // تحميل كل شيء عند البدء
        }

        private void InitializeUI()
        {
            dataGridStudents = new CDataGridView();

            var stduentsTitle = funcHelper.CreateLabel("قائمـــة أسماء الطلاب", new Point(500, 6), 13, SystemColors.ControlDark, true);
            inputSearch = funcHelper.CreateNormalTextBox(new Size(600, 24), new Point(350, 48), 10, true);
            inputSearch.TextChanged += (s, e) => LoadStudents(comboStatus.SelectedItem?.ToString(), comboGrade.SelectedItem?.ToString(), inputSearch.Text);

            var stduentNameLabel = funcHelper.CreateLabel("أسم الطالــب:", new Point(950, 45), 14, SystemColors.ControlDark, true);

            var StudentsTable = funcHelper.CreateDataGridView(new Point(-1, 85), new Size(1120, 300), Color.LightBlue, Color.White);
            dataGridStudents = StudentsTable;

            var PrintStudent_button = funcHelper.CreateNormalButton("طباعة كشف دراسي", new Size(260, 35), new Point(280, 390), 12);
            var ModifyStudent_button = funcHelper.CreateNormalButton("تعـــديل الطالب", new Size(260, 35), new Point(550, 390), 12);
            var DeleteStudent_button = funcHelper.CreateNormalButton("حـــذف الطالب", new Size(260, 35), new Point(820, 390), 12);
            var AddStudent_button = funcHelper.CreateNormalButton("أضافة طالب", new Size(260, 35), new Point(10, 390), 12);
            PrintStudent_button.Visible = ModifyStudent_button.Visible = DeleteStudent_button.Visible = AddStudent_button.Visible = isAdmin_User;

            comboStatus = funcHelper.CreateCcomoBox(new Size(120, 24), new Point(140, 48));
            comboStatus.Items.AddRange(new object[] { "الكل", "ابتدائي", "أساسي", "عدادي", "ثانوي" });
            comboStatus.SelectedIndex = 0;
            comboStatus.SelectedIndexChanged += (s, e) =>
                LoadStudents(comboStatus.SelectedItem?.ToString(), comboGrade.SelectedItem?.ToString(), inputSearch.Text);

            comboGrade = funcHelper.CreateCcomoBox(new Size(120, 24), new Point(10, 48));
            comboGrade.Items.Add("الكل");
            comboGrade.SelectedIndex = 0;
            comboGrade.SelectedIndexChanged += (s, e) =>
                LoadStudents(comboStatus.SelectedItem?.ToString(), comboGrade.SelectedItem?.ToString(), inputSearch.Text);

            DeleteStudent_button.Click += DeleteStudent_button_Click;

            Control[] controlsToAdd =
            {
                stduentsTitle, inputSearch, stduentNameLabel, StudentsTable,
                PrintStudent_button, ModifyStudent_button, DeleteStudent_button, AddStudent_button,
                comboStatus, comboGrade
            };
            this.Controls.Add(funcHelper.CreateLabel("فرز حســب:", new Point(270, 48), 10, SystemColors.ControlDark, true));
            this.Controls.Add(funcHelper.CreateLabel("الحالة الدراسية:", new Point(150, 20), 10, SystemColors.ControlDark, true));
            this.Controls.Add(funcHelper.CreateLabel("الفصل الدراسي:", new Point(25, 20), 10, SystemColors.ControlDark, true));
            this.Controls.AddRange(controlsToAdd);

            // إضافة طالب
            AddStudent_button.Click += (s, e) =>
            {
                StudentForm studentForm = new StudentForm();
                studentForm.ShowDialog();
                RefreshAllUI(); // تحديث الواجهة بالكامل
            };

            // تعديل طالب
            ModifyStudent_button.Click += (s, e) =>
            {
                if (dataGridStudents.SelectedRows.Count > 0)
                {
                    int studentId = Convert.ToInt32(dataGridStudents.SelectedRows[0].Cells["الرقم_المدرسي"].Value);
                    StudentForm studentForm = new StudentForm(studentId);
                    studentForm.ShowDialog();
                    RefreshAllUI(); // تحديث الواجهة بالكامل
                }
                else
                {
                    MessageBox.Show("يرجى تحديد طالب أولاً لتعديله.");
                }
            };
        }

        // تحديث شامل للواجهة
        public void RefreshAllUI()
        {
            inputSearch.Text = "";
            comboStatus.SelectedIndex = 0;
            comboGrade.Items.Clear();
            comboGrade.Items.Add("الكل");
            comboGrade.SelectedIndex = 0;
            LoadGradeOptions();
            LoadStudents();
        }

        private void LoadStudents(string حالة = "الكل", string صف = "الكل", string اسم = "")
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM Students WHERE 1=1";

                if (حالة != "الكل")
                    query += " AND الحالة_الدراسية = @حالة";

                if (صف != "الكل")
                    query += " AND الصف_الدراسي = @صف";

                if (!string.IsNullOrWhiteSpace(اسم))
                    query += " AND الاسم LIKE @الاسم";

                SqlCommand cmd = new SqlCommand(query, conn);

                if (حالة != "الكل")
                    cmd.Parameters.AddWithValue("@حالة", حالة);

                if (صف != "الكل")
                    cmd.Parameters.AddWithValue("@صف", صف);

                if (!string.IsNullOrWhiteSpace(اسم))
                    cmd.Parameters.AddWithValue("@الاسم", "%" + اسم + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridStudents.DataSource = dt;
            }
        }

        private void LoadGradeOptions()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT DISTINCT الصف_الدراسي FROM Students ORDER BY الصف_الدراسي";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    comboGrade.Items.Add(reader.GetString(0));
                }
                reader.Close();
            }
        }

        private void DeleteStudent_button_Click(object sender, EventArgs e)
        {
            if (dataGridStudents.SelectedRows.Count > 0)
            {
                int studentId = Convert.ToInt32(dataGridStudents.SelectedRows[0].Cells["الرقم_المدرسي"].Value);

                DialogResult dialogResult = MessageBox.Show("هل أنت متأكد أنك تريد حذف هذا الطالب؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dialogResult == DialogResult.Yes)
                {
                    DeleteStudent(studentId);
                }
            }
            else
            {
                MessageBox.Show("يرجى تحديد طالب أولاً لحذفه.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DeleteStudent(int studentId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "DELETE FROM Students WHERE الرقم_المدرسي = @studentId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@studentId", studentId);

                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("تم حذف الطالب بنجاح", "حذف الطالب", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshAllUI(); // تحديث الواجهة بالكامل بعد الحذف
            }
        }
    }
}
