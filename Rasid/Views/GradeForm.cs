using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Tools;

namespace Rasid
{
    public class GradeForm : BaseForm
    {
        string connStr => funcHelper.GetConnectionString();

        private CcomoBox comboStudent, comboCourse, comboGrade;
        private NumericalTextBox txtGrade;
        private Button btnSave, closeButton;
        private TextBox txtCourseName, txtClassName, txtStudent;

        private int? studentId;
        private string courseCode;

        public GradeForm(int? id = null, string cd = null)
        {
            this.studentId = id;
            this.courseCode = cd;

            InitializeUI();

            if (studentId != null && courseCode != null)
                LoadGradeData();
        }

        private void InitializeUI()
        {
            try { this.Icon = new Icon("images/icon.ico"); } catch { }

            var leftPanel = funcHelper.CreatePanel(DockStyle.Left, new Size(Width / 3 + 30, 0), Color.FromArgb(6, 123, 164));
            leftPanel.Controls.AddRange(new Control[] {
                funcHelper.CreatePictureBox(new Size(150, 150), new Point(50, 80), "images/mark.png"),
                funcHelper.CreateLabel("بيـانات الدرجـة", new Point(60,220), 18, Color.White),
                funcHelper.CreatePanel(new Size(150, 5), new Point(55,270), Color.White)
            });
            Controls.Add(leftPanel);

            Controls.Add(funcHelper.CreateLabel("الصف الدراسي:", new Point(580, 80), 12, Color.Black, true));

            // ترتيب الحقول في وضع التعديل
            Controls.Add(funcHelper.CreateLabel("المقرر:", new Point(620, 130), 12, Color.Black, true));
            Controls.Add(funcHelper.CreateLabel("الطالب:", new Point(620, 180), 12, Color.Black, true));
            Controls.Add(funcHelper.CreateLabel("الدرجة:", new Point(620, 230), 12, Color.Black, true));

            comboGrade = funcHelper.CreateCcomoBox(new Size(250, 24), new Point(300, 80)); // لا نحتاجه في وضع التعديل، لذا سيختفي
            comboStudent = funcHelper.CreateCcomoBox(new Size(250, 24), new Point(300, 180));
            comboCourse = funcHelper.CreateCcomoBox(new Size(250, 24), new Point(300, 130));

            txtGrade = funcHelper.CreateNumericalTextBox(new Size(250, 24), new Point(300, 230), 10, true);

            txtCourseName = funcHelper.CreatecharacterTextBox(new Size(250, 24), new Point(300, 130), 12, true);
            txtCourseName.Visible = false; // إخفاء في وضع الإضافة
            Controls.Add(txtCourseName);

            txtClassName = funcHelper.CreatecharacterTextBox(new Size(250, 24), new Point(300, 80), 12, true);
            txtClassName.Visible = false; // إخفاء في وضع الإضافة
            Controls.Add(txtClassName);

            txtStudent = funcHelper.CreatecharacterTextBox(new Size(250, 24), new Point(300, 180), 12, true);
            txtStudent.Visible = false;
            this.Controls.Add(txtStudent);

            btnSave = funcHelper.CreateNormalButton("حفــظ", new Size(250, 38), new Point(350, 300), 13);
            closeButton = funcHelper.CreateNormalButton("إغــلاق", new Size(250, 38), new Point(350, 350), 13);

            btnSave.Click += SaveGrade;
            closeButton.Click += (s, e) => this.Close();

            Controls.AddRange(new Control[] {
                comboStudent, comboCourse, comboGrade, txtGrade, btnSave, closeButton,
                funcHelper.CreateLabel("بيـانات الدرجــة", new Point(400, 20), 17, Color.Black)
            });

            if (studentId == null && courseCode == null)
            {
                comboGrade.Items.AddRange(new[] {
                    "الصف الاول", "الصف الثاني", "الصف الثالث", "الصف الرابع", "الصف الخامس", "الصف السادس",
                    "الصف السابع", "الصف الثامن", "الصف التاسع", "الصف الاول الثانوي", "الصف الثاني ثانوي", "الصف الثالث ثانوي"
                });
            }

            if (studentId != null)
                comboStudent.SelectedValue = studentId;
            if (courseCode != null)
                comboCourse.SelectedValue = courseCode;

            comboGrade.SelectedIndexChanged += ComboGrade_SelectedIndexChanged;
        }

        private void ComboGrade_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboGrade.SelectedItem != null)
            {
                string selectedGrade = comboGrade.SelectedItem.ToString();

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // تحميل الطلاب
                    var dtStudents = new DataTable();
                    SqlDataAdapter studentAdapter = new SqlDataAdapter("SELECT الرقم_المدرسي, الاسم FROM Students WHERE الصف_الدراسي = @grade", conn);
                    studentAdapter.SelectCommand.Parameters.AddWithValue("@grade", selectedGrade);
                    studentAdapter.Fill(dtStudents);
                    comboStudent.DataSource = dtStudents;
                    comboStudent.DisplayMember = "الاسم";
                    comboStudent.ValueMember = "الرقم_المدرسي";

                    // تحميل المقررات
                    var dtCourses = new DataTable();
                    SqlDataAdapter courseAdapter = new SqlDataAdapter("SELECT كود_المقرر, اسم_المقرر FROM Courses WHERE الصف_الدراسي = @grade", conn);
                    courseAdapter.SelectCommand.Parameters.AddWithValue("@grade", selectedGrade);
                    courseAdapter.Fill(dtCourses);
                    comboCourse.DataSource = dtCourses;
                    comboCourse.DisplayMember = "اسم_المقرر";
                    comboCourse.ValueMember = "كود_المقرر";
                }
            }
        }

        private void LoadGradeData()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"SELECT g.الدرجة, c.اسم_المقرر, c.الصف_الدراسي, s.الاسم
                         FROM Grades g
                         JOIN Courses c ON g.كود_المقرر = c.كود_المقرر
                         JOIN Students s ON g.الرقم_المدرسي = s.الرقم_المدرسي
                         WHERE g.الرقم_المدرسي = @sid AND g.كود_المقرر = @cid";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@sid", studentId);
                cmd.Parameters.AddWithValue("@cid", courseCode);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtGrade.Text = reader["الدرجة"].ToString();
                    txtCourseName.Text = reader["اسم_المقرر"].ToString();
                    txtClassName.Text = reader["الصف_الدراسي"].ToString();

                    // تعيين اسم الطالب في txtStudent
                    string studentName = reader["الاسم"].ToString();
                    txtStudent.Text = studentName;

                    // إخفاء comboBox وإظهار TextBox في وضع التعديل
                    comboCourse.Visible = false;
                    comboGrade.Visible = false;
                    txtCourseName.Visible = true;
                    txtClassName.Visible = true;
                    txtCourseName.Enabled = false;
                    txtClassName.Enabled = false;
                    comboStudent.Visible = false;
                    txtStudent.Visible = true;
                    txtStudent.Enabled = false;
                }
                reader.Close();

                comboStudent.Enabled = false;
            }
        }

        private void SaveGrade(object sender, EventArgs e)
        {
            if (comboStudent.SelectedValue == null || (comboCourse.Visible && comboCourse.SelectedValue == null) || string.IsNullOrWhiteSpace(txtGrade.Text))
            {
                MessageBox.Show("يرجى تعبئة كل الحقول.");
                return;
            }

            decimal grade;
            if (!decimal.TryParse(txtGrade.Text, out grade))
            {
                MessageBox.Show("يرجى إدخال رقم صحيح للدرجة.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string updateQuery = @"IF EXISTS (SELECT 1 FROM Grades WHERE الرقم_المدرسي = @sid AND كود_المقرر = @cid)
                                       UPDATE Grades SET الدرجة = @grade
                                       WHERE الرقم_المدرسي = @sid AND كود_المقرر = @cid
                                       ELSE
                                       INSERT INTO Grades (الرقم_المدرسي, كود_المقرر, الدرجة)
                                       VALUES (@sid, @cid, @grade)";

                SqlCommand updateCmd = new SqlCommand(updateQuery, conn);
                updateCmd.Parameters.AddWithValue("@sid", comboStudent.SelectedValue);
                updateCmd.Parameters.AddWithValue("@cid", comboCourse.Visible ? comboCourse.SelectedValue : courseCode);
                updateCmd.Parameters.AddWithValue("@grade", grade);

                conn.Open();
                updateCmd.ExecuteNonQuery();
                MessageBox.Show("تم حفظ الدرجة بنجاح.");
                this.Close();
            }
        }
    }
}
