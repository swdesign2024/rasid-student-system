using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Tools;

namespace Rasid
{
    public partial class Grades : UserControl
    {
        string connStr => funcHelper.GetConnectionString();

        private CDataGridView dataGridGrades;
        private ComboBox comboGrade;
        private ComboBox comboCourse;
        private TextBox inputSearch;
        private bool isAdmin_User;
        public Grades(bool isAdmin)
        {
            isAdmin_User = isAdmin;
            InitializeUI();
            RefreshAllUI();
        }

        private void InitializeUI()
        {
            var title = funcHelper.CreateLabel("قائمـــة الدرجات", new Point(500, 6), 13, SystemColors.ControlDark, true);
            inputSearch = funcHelper.CreateNormalTextBox(new Size(600, 24), new Point(350, 48), 10, true);
            inputSearch.TextChanged += (s, e) => LoadGrades(comboGrade.Text, comboCourse.Text, inputSearch.Text);

            var labelSearch = funcHelper.CreateLabel("اسم الطالب:", new Point(950, 45), 14, SystemColors.ControlDark, true);
            dataGridGrades = funcHelper.CreateDataGridView(new Point(-1, 85), new Size(1120, 300), Color.Wheat, Color.White);

            var addButton = funcHelper.CreateNormalButton("إضافة درجة", new Size(260, 35), new Point(10, 390), 12);
            var modifyButton = funcHelper.CreateNormalButton("تعديل الدرجة", new Size(260, 35), new Point(550, 390), 12);
            var deleteButton = funcHelper.CreateNormalButton("حذف الدرجة", new Size(260, 35), new Point(820, 390), 12);
            addButton.Visible = modifyButton.Visible = deleteButton.Visible = isAdmin_User;

            comboGrade = funcHelper.CreateCcomoBox(new Size(120, 24), new Point(140, 48));
            comboGrade.Items.Add("الكل");
            comboGrade.SelectedIndexChanged += (s, e) => LoadGrades(comboGrade.Text, comboCourse.Text, inputSearch.Text);

            comboCourse = funcHelper.CreateCcomoBox(new Size(120, 24), new Point(10, 48));
            comboCourse.Items.Add("الكل");
            comboCourse.SelectedIndexChanged += (s, e) => LoadGrades(comboGrade.Text, comboCourse.Text, inputSearch.Text);

            deleteButton.Click += DeleteGrade_button_Click;
            var printButton = funcHelper.CreateNormalButton("طباعة كشف درجات", new Size(260, 35), new Point(280, 390), 12);
            printButton.Visible = isAdmin_User;
            Controls.AddRange(new Control[] {
                title, inputSearch, labelSearch, dataGridGrades, addButton, modifyButton, deleteButton,
                comboGrade, comboCourse,printButton,
                funcHelper.CreateLabel("الصف الدراسي:", new Point(150, 20), 10, SystemColors.ControlDark, true),
                funcHelper.CreateLabel("اسم المقرر:", new Point(25, 20), 10, SystemColors.ControlDark, true),
                funcHelper.CreateLabel("فرز حسب:", new Point(270, 48), 10, SystemColors.ControlDark, true),
            });

            addButton.Click += (s, e) =>
            {
                GradeForm form = new GradeForm();
                form.ShowDialog();
                RefreshAllUI();
            };

            modifyButton.Click += (s, e) =>
            {
                if (dataGridGrades.SelectedRows.Count > 0)
                {
                    int studentId = Convert.ToInt32(dataGridGrades.SelectedRows[0].Cells["الرقم_المدرسي"].Value);
                    string courseCode = dataGridGrades.SelectedRows[0].Cells["كود_المقرر"].Value.ToString();
                    GradeForm form = new GradeForm(studentId, courseCode);
                    form.ShowDialog();
                    RefreshAllUI();
                }
                else MessageBox.Show("يرجى تحديد درجة أولاً لتعديلها.");
            };
        }

        private void LoadGrades(string الصف = "الكل", string المقرر = "الكل", string الاسم = "")
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
                    SELECT g.الرقم_المدرسي, s.الاسم, g.كود_المقرر, c.اسم_المقرر, g.الدرجة, s.الصف_الدراسي  -- استخدام الصف_الدراسي من جدول الطلاب
                    FROM Grades g
                    JOIN Students s ON g.الرقم_المدرسي = s.الرقم_المدرسي
                    JOIN Courses c ON g.كود_المقرر = c.كود_المقرر
                    WHERE 1=1";

                if (الصف != "الكل") query += " AND s.الصف_الدراسي = @Grade";  // استخدام الصف_الدراسي من جدول الطلاب
                if (المقرر != "الكل") query += " AND c.اسم_المقرر = @Course";
                if (!string.IsNullOrWhiteSpace(الاسم)) query += " AND s.الاسم LIKE @Name";

                SqlCommand cmd = new SqlCommand(query, conn);
                if (الصف != "الكل") cmd.Parameters.AddWithValue("@Grade", الصف);  // استخدام الصف_الدراسي من جدول الطلاب
                if (المقرر != "الكل") cmd.Parameters.AddWithValue("@Course", المقرر);
                if (!string.IsNullOrWhiteSpace(الاسم)) cmd.Parameters.AddWithValue("@Name", "%" + الاسم + "%");

                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                dataGridGrades.DataSource = dt;
            }
        }

        private void LoadOptions()
        {
            comboGrade.Items.Clear(); comboGrade.Items.Add("الكل");
            comboCourse.Items.Clear(); comboCourse.Items.Add("الكل");

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // الصفوف الدراسية (استخراجها من جدول Students)
                var cmdGrade = new SqlCommand("SELECT DISTINCT الصف_الدراسي FROM Students", conn);  // من جدول Students
                var r1 = cmdGrade.ExecuteReader();
                while (r1.Read()) comboGrade.Items.Add(r1.GetString(0));
                r1.Close();

                // أسماء المقررات
                var cmdCourse = new SqlCommand("SELECT DISTINCT اسم_المقرر FROM Courses", conn);
                var r2 = cmdCourse.ExecuteReader();
                while (r2.Read()) comboCourse.Items.Add(r2.GetString(0));
                r2.Close();
            }

            comboGrade.SelectedIndex = 0;
            comboCourse.SelectedIndex = 0;
        }

        private void RefreshAllUI()
        {
            inputSearch.Text = "";
            LoadOptions();
            LoadGrades();
        }

        private void DeleteGrade_button_Click(object sender, EventArgs e)
        {
            if (dataGridGrades.SelectedRows.Count > 0)
            {
                int studentId = Convert.ToInt32(dataGridGrades.SelectedRows[0].Cells["الرقم_المدرسي"].Value);
                string courseCode = dataGridGrades.SelectedRows[0].Cells["كود_المقرر"].Value.ToString();

                if (MessageBox.Show("هل أنت متأكد من حذف هذه الدرجة؟", "تأكيد الحذف", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        SqlCommand cmd = new SqlCommand("DELETE FROM Grades WHERE الرقم_المدرسي = @student AND كود_المقرر = @course", conn);
                        cmd.Parameters.AddWithValue("@student", studentId);
                        cmd.Parameters.AddWithValue("@course", courseCode);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("تم حذف الدرجة بنجاح.");
                        RefreshAllUI();
                    }
                }
            }
            else MessageBox.Show("يرجى تحديد صف لحذفه.");
        }
    }
}
