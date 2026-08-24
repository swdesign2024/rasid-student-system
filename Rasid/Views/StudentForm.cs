using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Tools;
using System.Drawing;

namespace Rasid
{
    public partial class StudentForm : BaseForm
    {
        private string connStr => funcHelper.GetConnectionString();
        private int studentId = -1;
        private CButton closeButton, buttonSave;
        private CTextBox textName;
        private CcomoBox comboStatus, comboGrade;

        public StudentForm(int? id = null)
        {
            InitializeUI();
            if (id.HasValue)
            {
                studentId = id.Value;
                LoadStudentData();
            }
        }

        private void InitializeUI()
        {
            try { this.Icon = new Icon("images/icon.ico"); } catch (Exception ex) { MessageBox.Show(ex.ToString()); }

            Panel leftPanel = funcHelper.CreatePanel(DockStyle.Left, new Size(Width / 2, 0), Color.FromArgb(6, 123, 164));
            leftPanel.Controls.AddRange(new Control[]
            {
                funcHelper.CreatePictureBox(new Size(200, 200), new Point(65, 80), "images/stduent.png"),
                funcHelper.CreateLabel("بيـانات الطالب", new Point(90, 285), 18, Color.White),
                funcHelper.CreatePanel(new Size(200, 5), new Point(70, 340), Color.White)
            });
            Controls.Add(leftPanel);

            closeButton = funcHelper.CreateNormalButton("أغـــــلاق", new Size(240, 38), new Point(425, 348), 15);
            buttonSave = funcHelper.CreateNormalButton("حـفـــــظ", new Size(240, 38), new Point(425, 305), 15);
            textName = funcHelper.CreatecharacterTextBox(new Size(240, 30), new Point(425, 120), 10, true);
            comboStatus = funcHelper.CreateCcomoBox(new Size(240, 30), new Point(425, 185));
            comboGrade = funcHelper.CreateCcomoBox(new Size(240, 30), new Point(425, 250));

            comboStatus.Items.AddRange(new string[] { "ابتدائي", "أساسي", "عدادي", "ثانوي" });
            comboStatus.SelectedIndexChanged += SetcomboGradeState;

            Controls.AddRange(new Control[]
            {
                funcHelper.CreateLabel("بيـانات الطالب", new Point(450, 30), 20),
                funcHelper.CreateLabel("أسم الطالب", new Point(580, 90), 12),
                funcHelper.CreateLabel("الحالة الدراسية", new Point(570, 155), 12),
                funcHelper.CreateLabel("الصف الدراسي", new Point(555, 215), 13),
                closeButton, buttonSave, textName, comboStatus, comboGrade
            });

            closeButton.Click += (s, e) => this.Close();
            buttonSave.Click += SaveButton_Click;
        }

        private void SetcomboGradeState(object sender, EventArgs e)
        {
            comboGrade.Items.Clear();
            switch (comboStatus.SelectedIndex)
            {
                case 0:
                    comboGrade.Items.AddRange(new[] { "الصف الاول", "الصف الثاني", "الصف الثالث" });
                    break;
                case 1:
                    comboGrade.Items.AddRange(new[] { "الصف الرابع", "الصف الخامس", "الصف السادس" });
                    break;
                case 2:
                    comboGrade.Items.AddRange(new[] { "الصف السابع", "الصف الثامن", "الصف التاسع" });
                    break;
                case 3:
                    comboGrade.Items.AddRange(new[] { "الصف الاول الثانوي", "الصف الثاني ثانوي", "الصف الثالث ثانوي" });
                    break;
            }
        }

        private void LoadStudentData()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM Students WHERE  الرقم_المدرسي = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", studentId);

                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    textName.Text = row["الاسم"].ToString();
                    comboGrade.Text = row["الصف_الدراسي"].ToString();
                    comboStatus.Text = row["الحالة_الدراسية"].ToString();
                }
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            string name = textName.Text.Trim();
            string grade = comboGrade.Text.Trim();
            string status = comboStatus.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(grade) || string.IsNullOrEmpty(status))
            {
                MessageBox.Show("يرجى ملء جميع الحقول.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd;
                if (studentId == -1)
                {
                    cmd = new SqlCommand("INSERT INTO Students (الاسم, الصف_الدراسي, الحالة_الدراسية) VALUES (@name, @grade, @status)", conn);
                }
                else
                {
                    cmd = new SqlCommand("UPDATE Students SET الاسم = @name, الصف_الدراسي = @grade, الحالة_الدراسية = @status WHERE  الرقم_المدرسي = @id", conn);
                    cmd.Parameters.AddWithValue("@id", studentId);
                }

                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@grade", grade);
                cmd.Parameters.AddWithValue("@status", status);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("تم حفظ البيانات بنجاح.");
                this.Close();
            }
        }
    }
}