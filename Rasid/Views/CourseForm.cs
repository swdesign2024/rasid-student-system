using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Tools;

namespace Rasid
{
    public class CourseForm : BaseForm
    {
        string connStr => funcHelper.GetConnectionString();

        TextBox txtCode, txtName, txtTeacher;
        NumericalTextBox txtHours;
        Button btnSave;
        private CcomoBox txtGrade;
        private CButton closeButton;
        string courseCodeToEdit = null;

        public CourseForm(string code = null)
        {
            courseCodeToEdit = code;

            InitializeUI();

            if (code != null)
                LoadCourseData(code);
        }

        private void InitializeUI()
        {
            try { this.Icon = new Icon("images/icon.ico"); } catch (Exception ex) { MessageBox.Show(ex.ToString()); }

            Panel leftPanel = funcHelper.CreatePanel(DockStyle.Left, new Size(Width / 3 + 30, 0), Color.FromArgb(6, 123, 164));
            leftPanel.Controls.AddRange(new Control[]
            {
                funcHelper.CreatePictureBox(new Size(150, 150), new Point(50, 80), "images/book.png"),
                funcHelper.CreateLabel("بيـانات المقرر", new Point(60,220), 18, Color.White),
                funcHelper.CreatePanel(new Size(150, 5), new Point(55,270), Color.White)
            });
            Controls.Add(leftPanel);
            Label lblCode = funcHelper.CreateLabel("كود المقرر:", new Point(600, 80), 12, Color.Black, true);
            Label lblName = funcHelper.CreateLabel("اسم المقرر:", new Point(600, 120), 12, Color.Black, true);
            Label lblGrade = funcHelper.CreateLabel("الصف الدراسي:", new Point(575, 160), 12, Color.Black, true);
            Label lblTeacher = funcHelper.CreateLabel("مدرس المقرر:", new Point(585, 200), 12, Color.Black, true);
            Label lblHours = funcHelper.CreateLabel("الساعات المعتمدة:", new Point(550, 240), 12, Color.Black, true);

            txtCode = funcHelper.CreateNormalTextBox(new Size(250, 24), new Point(280, 80), 10, true);
            txtName = funcHelper.CreateNormalTextBox(new Size(250, 24), new Point(280, 120), 10, true);
            txtGrade = funcHelper.CreateCcomoBox(new Size(250, 24), new Point(280, 160));
            txtTeacher = funcHelper.CreateNormalTextBox(new Size(250, 24), new Point(280, 200), 10, true);
            txtHours = funcHelper.CreateNumericalTextBox(new Size(250, 24), new Point(280, 240), 10, true);

            txtGrade.Items.AddRange(new[] { "الصف الاول", "الصف الثاني", "الصف الثالث", "الصف الرابع", "الصف الخامس", "الصف السادس" , "الصف السابع",
                "الصف الثامن", "الصف التاسع" , "الصف الاول الثانوي", "الصف الثاني ثانوي", "الصف الثالث ثانوي" });
            closeButton = funcHelper.CreateNormalButton("أغـــــلاق", new Size(250, 38), new Point(350, 348), 15);
            btnSave = funcHelper.CreateNormalButton("حفظ", new Size(250, 38), new Point(350, 300), 12);
            btnSave.Click += SaveCourse;

            this.Controls.AddRange(new Control[] {
                lblCode, txtCode,
                lblName, txtName,
                lblGrade, txtGrade,
                lblTeacher, txtTeacher,
                lblHours, txtHours,
                btnSave,closeButton,
                funcHelper.CreateLabel("بيـانات المقــرر", new Point(400,20),17, Color.Black)
            });
            closeButton.Click += (s, e) => this.Close();
            if (courseCodeToEdit != null)
                txtCode.Enabled = false;
        }

        private void LoadCourseData(string code)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM Courses WHERE كود_المقرر = @code";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@code", code);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtCode.Text = reader["كود_المقرر"].ToString();
                    txtName.Text = reader["اسم_المقرر"].ToString();
                    txtGrade.SelectedItem = reader["الصف_الدراسي"].ToString();
                    txtTeacher.Text = reader["مدرس_المقرر"].ToString();
                    txtHours.Text = reader["الساعات_المعتمدة"].ToString();
                }
                reader.Close();
            }
        }

        private void SaveCourse(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text) || string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("الرجاء تعبئة الحقول المطلوبة.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query;

                if (courseCodeToEdit == null)
                {
                    query = @"INSERT INTO Courses 
                              (كود_المقرر, اسم_المقرر, الصف_الدراسي, مدرس_المقرر, الساعات_المعتمدة) 
                              VALUES (@code, @name, @grade, @teacher, @hours)";
                }
                else
                {
                    query = @"UPDATE Courses SET 
                                اسم_المقرر = @name,
                                الصف_الدراسي = @grade,
                                مدرس_المقرر = @teacher,
                                الساعات_المعتمدة = @hours
                              WHERE كود_المقرر = @code";
                }

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@code", txtCode.Text);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@grade", txtGrade.Text);
                cmd.Parameters.AddWithValue("@teacher", txtTeacher.Text);

                int hours = 0;
                if (!int.TryParse(txtHours.Text, out hours))
                {
                    MessageBox.Show("الرجاء إدخال عدد صحيح للساعات المعتمدة.");
                    return;
                }

                cmd.Parameters.AddWithValue("@hours", hours);

                conn.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("تم حفظ المقرر بنجاح.");
                this.Close();
            }
        }
    }
}
