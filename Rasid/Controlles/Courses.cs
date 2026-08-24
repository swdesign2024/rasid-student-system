using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Tools;

namespace Rasid
{
    public partial class Courses : UserControl
    {
        string connStr => funcHelper.GetConnectionString();

        private CDataGridView dataGridCourses;
        private ComboBox comboGrade;
        private ComboBox comboTeacher;
        private TextBox inputSearch;
        private bool isAdmin_User;
        public Courses(bool isAdmin)
        {
            isAdmin_User = isAdmin;
            InitializeUI();
            RefreshAllUI();
        }

        private void InitializeUI()
        {
            var title = funcHelper.CreateLabel("قائمـــة المقررات", new Point(500, 6), 13, SystemColors.ControlDark, true);
            inputSearch = funcHelper.CreateNormalTextBox(new Size(600, 24), new Point(350, 48), 10, true);
            inputSearch.TextChanged += (s, e) => LoadCourses(comboGrade.Text, comboTeacher.Text, inputSearch.Text);

            var labelName = funcHelper.CreateLabel("اسم المقرر:", new Point(950, 45), 14, SystemColors.ControlDark, true);
            var table = funcHelper.CreateDataGridView(new Point(-1, 85), new Size(1120, 300), Color.LightGreen, Color.White);
            dataGridCourses = table;

            var addButton = funcHelper.CreateNormalButton("إضافة مقرر", new Size(260, 35), new Point(10, 390), 12);
            var modifyButton = funcHelper.CreateNormalButton("تعديل المقرر", new Size(260, 35), new Point(550, 390), 12);
            var deleteButton = funcHelper.CreateNormalButton("حذف المقرر", new Size(260, 35), new Point(820, 390), 12);
            addButton.Visible = modifyButton.Visible = deleteButton.Visible = isAdmin_User;

            comboGrade = funcHelper.CreateCcomoBox(new Size(120, 24), new Point(140, 48));
            comboGrade.Items.Add("الكل");
            comboGrade.SelectedIndexChanged += (s, e) => LoadCourses(comboGrade.Text, comboTeacher.Text, inputSearch.Text);

            comboTeacher = funcHelper.CreateCcomoBox(new Size(120, 24), new Point(10, 48));
            comboTeacher.Items.Add("الكل");
            comboTeacher.SelectedIndexChanged += (s, e) => LoadCourses(comboGrade.Text, comboTeacher.Text, inputSearch.Text);

            deleteButton.Click += DeleteCourse_button_Click;
            var printButton = funcHelper.CreateNormalButton("طباعة كشف دراسي", new Size(260, 35), new Point(280, 390), 12);
            printButton.Visible = isAdmin_User;
            Controls.AddRange(new Control[]
            {
                title, inputSearch, labelName, table, addButton, modifyButton, deleteButton,printButton,
                comboGrade, comboTeacher,
                funcHelper.CreateLabel("الصف الدراسي:", new Point(150, 20), 10, SystemColors.ControlDark, true),
                funcHelper.CreateLabel("مدرس المقرر:", new Point(25, 20), 10, SystemColors.ControlDark, true),
                funcHelper.CreateLabel("فرز حسب:", new Point(270, 48), 10, SystemColors.ControlDark, true),
            });

            addButton.Click += (s, e) =>
            {
                CourseForm form = new CourseForm();
                form.ShowDialog();
                RefreshAllUI();
            };

            modifyButton.Click += (s, e) =>
            {
                if (dataGridCourses.SelectedRows.Count > 0)
                {
                    string code = dataGridCourses.SelectedRows[0].Cells["كود_المقرر"].Value.ToString();
                    CourseForm form = new CourseForm(code);
                    form.ShowDialog();
                    RefreshAllUI();
                }
                else MessageBox.Show("يرجى تحديد مقرر أولاً لتعديله.");
            };
        }

        private void LoadCourses(string الصف = "الكل", string المدرس = "الكل", string الاسم = "")
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT * FROM Courses WHERE 1=1";

                if (الصف != "الكل") query += " AND الصف_الدراسي = @Grade";
                if (المدرس != "الكل") query += " AND مدرس_المقرر = @Teacher";
                if (!string.IsNullOrWhiteSpace(الاسم)) query += " AND اسم_المقرر LIKE @Name";

                SqlCommand cmd = new SqlCommand(query, conn);
                if (الصف != "الكل") cmd.Parameters.AddWithValue("@Grade", الصف);
                if (المدرس != "الكل") cmd.Parameters.AddWithValue("@Teacher", المدرس);
                if (!string.IsNullOrWhiteSpace(الاسم)) cmd.Parameters.AddWithValue("@Name", "%" + الاسم + "%");

                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                dataGridCourses.DataSource = dt;
            }
        }

        private void LoadOptions()
        {
            comboGrade.Items.Clear(); comboGrade.Items.Add("الكل");
            comboTeacher.Items.Clear(); comboTeacher.Items.Add("الكل");

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // الصفوف
                var cmdGrade = new SqlCommand("SELECT DISTINCT الصف_الدراسي FROM Courses", conn);
                SqlDataReader r1 = cmdGrade.ExecuteReader();
                while (r1.Read()) comboGrade.Items.Add(r1.GetString(0));
                r1.Close();

                // المدرسين
                var cmdTeacher = new SqlCommand("SELECT DISTINCT مدرس_المقرر FROM Courses", conn);
                SqlDataReader r2 = cmdTeacher.ExecuteReader();
                while (r2.Read()) comboTeacher.Items.Add(r2.GetString(0));
                r2.Close();
            }

            comboGrade.SelectedIndex = 0;
            comboTeacher.SelectedIndex = 0;
        }

        private void RefreshAllUI()
        {
            inputSearch.Text = "";
            LoadOptions();
            LoadCourses();
        }

        private void DeleteCourse_button_Click(object sender, EventArgs e)
        {
            if (dataGridCourses.SelectedRows.Count > 0)
            {
                string code = dataGridCourses.SelectedRows[0].Cells["كود_المقرر"].Value.ToString();
                if (MessageBox.Show("هل أنت متأكد من حذف هذا المقرر؟", "تأكيد الحذف", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        SqlCommand cmd = new SqlCommand("DELETE FROM Courses WHERE كود_المقرر = @code", conn);
                        cmd.Parameters.AddWithValue("@code", code);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("تم حذف المقرر بنجاح.");
                        RefreshAllUI();
                    }
                }
            }
            else MessageBox.Show("يرجى تحديد مقرر أولاً.");
        }
    }
}
