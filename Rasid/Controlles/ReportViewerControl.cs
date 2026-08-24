using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tools;

namespace Rasid
{
    public partial class UcReports : UserControl
    {
        private CcomoBox cmbFasl;
        private CcomoBox cmbQism;
        private CcomoBox cmbMoqarrar;
        private Chart chartPie;
        private Chart chartBar;
        private Chart chartLine;
        private CRichTextBox reportBox;

        private string connectionString => funcHelper.GetConnectionString();

        public UcReports()
        {
            InitializeUI();
            LoadFilters();
            this.Resize += UcReports_Resize; // إضافة حدث Resize لتعديل الحجم
        }

        private void InitializeUI()
        {
            // إعداد الـ UserControl ليتمكن من التمرير داخل المحتوى
            this.Dock = DockStyle.Fill;
            this.AutoScroll = true;

            // إعداد ComboBox
            cmbFasl = funcHelper.CreateCcomoBox(new Size(150, 30), new Point(490, 25));
            cmbQism = funcHelper.CreateCcomoBox(new Size(150, 30), new Point(660, 25));
            cmbMoqarrar = funcHelper.CreateCcomoBox(new Size(150, 30), new Point(320, 25));

            cmbFasl.SelectedIndexChanged += FilterChanged;
            cmbQism.SelectedIndexChanged += FilterChanged;
            cmbMoqarrar.SelectedIndexChanged += FilterChanged;

            // إنشاء الرسوم البيانية
            chartPie = CreateChart(new Point(20, 60), new Size(320, 150));  // تعديل الحجم ليتناسب مع الحجم المخصص
            chartBar = CreateChart(new Point(20, 220), new Size(320, 150));  // تعديل الحجم ليتناسب مع الحجم المخصص
            chartLine = CreateChart(new Point(20, 380), new Size(320, 150));  // تعديل الحجم ليتناسب مع الحجم المخصص

            // إضافة العناصر إلى الـ UserControl
            this.Controls.AddRange(new Control[] { cmbFasl, cmbQism, cmbMoqarrar, chartPie, chartBar, chartLine });
            this.Controls.AddRange(new Control[] {
                funcHelper.CreateLabel("الحالة الدراسية", new Point(690, 1), 10, Color.Black, true),
                funcHelper.CreateLabel("الصف الدراسي", new Point(520, 1), 10, Color.Black, true),
                funcHelper.CreateLabel("أسم المقرر", new Point(350, 1), 10, Color.Black, true)
            });

            // إضافة Label بعنوان التقرير
            Label reportTitle = funcHelper.CreateLabel("تقرير نصــي بدرجات الطلاب", new Point(450, 400), 14, Color.Black, true);
            this.Controls.Add(reportTitle);

            // إعداد RichTextBox لعرض التقرير النصي
            reportBox = new CRichTextBox
            {
                Location = new Point(20, 440), // تعديل مكان التقرير
                Size = new Size(100, 500),  // تحديد الحجم المناسب
                ReadOnly = true,
                ScrollBars = RichTextBoxScrollBars.Vertical, // تمكين التمرير العمودي
                BackColor = Color.FromArgb(230, 245, 245)
            };
            reportBox.SetFont(11);
            this.Controls.Add(reportBox);

            // إضافة زر حفظ التقرير
            Button btnSaveReport = funcHelper.CreateNormalButton("حفظ التقرير", new Size(250, 35), new Point(20, 950), 12);
            btnSaveReport.Click += BtnSaveReport_Click;
            this.Controls.Add(btnSaveReport);
            Button btnEditReport = funcHelper.CreateNormalButton("تعديل التقرير", new Size(250, 35), new Point(830, 950), 12);
            btnEditReport.Click += (s, e) => { reportBox.ReadOnly = false; };
            this.Controls.Add(btnEditReport);
            Panel seprator = funcHelper.CreatePanel(new Size(800, 30), new Point(20, 990), Color.White);
            seprator.BorderStyle = BorderStyle.None;
            this.Controls.Add(seprator);
        }

        private Chart CreateChart(Point location, Size size)
        {
            var chart = new Chart { Location = location, Size = size, BackColor = Color.White };
            chart.ChartAreas.Add(new ChartArea());
            chart.Legends.Add(new Legend { Docking = Docking.Top });
            return chart;
        }

        private void LoadFilters()
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();

                var cmdFasl = new SqlCommand("SELECT DISTINCT الصف_الدراسي FROM Students", conn);
                using (var faslReader = cmdFasl.ExecuteReader())
                {
                    while (faslReader.Read())
                        cmbFasl.Items.Add(faslReader[0].ToString());
                }

                var cmdQism = new SqlCommand("SELECT DISTINCT الحالة_الدراسية FROM Students", conn);
                using (var qismReader = cmdQism.ExecuteReader())
                {
                    while (qismReader.Read())
                        cmbQism.Items.Add(qismReader[0].ToString());
                }

                var cmdMoqarrar = new SqlCommand("SELECT DISTINCT اسم_المقرر FROM Courses", conn);
                using (var moqarrarReader = cmdMoqarrar.ExecuteReader())
                {
                    while (moqarrarReader.Read())
                        cmbMoqarrar.Items.Add(moqarrarReader[0].ToString());
                }
            }
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            if (cmbFasl.SelectedItem == null || cmbQism.SelectedItem == null || cmbMoqarrar.SelectedItem == null)
                return;

            string fasl = cmbFasl.SelectedItem.ToString();
            string qism = cmbQism.SelectedItem.ToString();
            string moqarrar = cmbMoqarrar.SelectedItem.ToString();

            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT S.الاسم AS اسم_الطالب, G.الدرجة
                    FROM Grades G
                    JOIN Students S ON G.الرقم_المدرسي = S.الرقم_المدرسي
                    JOIN Courses C ON G.كود_المقرر = C.كود_المقرر
                    WHERE S.الصف_الدراسي = @Fasl AND S.الحالة_الدراسية = @Qism AND C.اسم_المقرر = @Moqarrar";

                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Fasl", fasl);
                cmd.Parameters.AddWithValue("@Qism", qism);
                cmd.Parameters.AddWithValue("@Moqarrar", moqarrar);

                var adapter = new SqlDataAdapter(cmd);
                var table = new DataTable();
                adapter.Fill(table);

                DrawCharts(table);
                GenerateReportText(table); // إضافة التقرير النصي
            }
        }

        private void DrawCharts(DataTable table)
        {
            chartPie.Series.Clear();
            chartBar.Series.Clear();
            chartLine.Series.Clear();

            int passed = table.AsEnumerable().Count(r => Convert.ToDecimal(r["الدرجة"]) >= 50);
            int failed = table.Rows.Count - passed;

            // رسم الدائرة
            var pieSeries = new Series { ChartType = SeriesChartType.Pie, Name = "نتائج" };
            pieSeries.Points.AddXY("ناجح", passed);
            pieSeries.Points.AddXY("راسب", failed);
            pieSeries.BorderColor = Color.Black;
            chartPie.Series.Add(pieSeries);

            // إضافة تسميات النسب
            foreach (var point in pieSeries.Points)
            {
                point.Label = $"{point.AxisLabel}: {point.YValues[0]} ({(point.YValues[0] / table.Rows.Count * 100):F1}%)"; // إضافة النسبة المئوية
                point.Font = new Font("Arial", 10, FontStyle.Bold);
                point.Color = point.AxisLabel == "ناجح" ? Color.LawnGreen : Color.Red; // تلوين النقاط
            }

            // رسم الأعمدة
            var barSeries = new Series { ChartType = SeriesChartType.Column, Name = "درجات الطلاب" };
            foreach (DataRow row in table.Rows)
                barSeries.Points.AddXY("", Convert.ToDecimal(row["الدرجة"])); // عدم كتابة الأسماء
            chartBar.Series.Add(barSeries);

            // رسم الخطوط
            var lineSeries = new Series { ChartType = SeriesChartType.Line, Name = "تطور الدرجات" };
            foreach (DataRow row in table.Rows)
                lineSeries.Points.AddXY("", Convert.ToDecimal(row["الدرجة"])); // عدم كتابة الأسماء
            chartLine.Series.Add(lineSeries);
        }

        private void GenerateReportText(DataTable table)
        {
            if (table.Rows.Count == 0)
            {
                reportBox.Text = "لا توجد بيانات لعرض التقرير.";
                return;
            }

            var grades = table.AsEnumerable()
                .Select(r => new { Name = r["اسم_الطالب"].ToString(), Grade = Convert.ToDecimal(r["الدرجة"]) })
                .OrderByDescending(g => g.Grade)
                .ToList();

            var top = grades.First();
            var bottom = grades.Last();

            int total = grades.Count;
            int passed = grades.Count(g => g.Grade >= 50);
            int failed = total - passed;
            int excellent = grades.Count(g => g.Grade >= 90);
            int veryGood = grades.Count(g => g.Grade >= 80 && g.Grade < 90);
            int good = grades.Count(g => g.Grade >= 70 && g.Grade < 80);
            int fair = grades.Count(g => g.Grade >= 60 && g.Grade < 70);
            int weak = grades.Count(g => g.Grade < 60);
            decimal successRate = total > 0 ? (passed * 100m / total) : 0;

            string report = "";
            report += $"تقرير درجات الطلاب للمقرر: {cmbMoqarrar.SelectedItem}\n";
            report += $"الفصل: {cmbFasl.SelectedItem} | الحالة الدراسية: {cmbQism.SelectedItem}\n";
            report += "-------------------------------------------\n";
            report += $"أعلى درجة: {top.Grade} - {top.Name}\n";
            report += $"أقل درجة: {bottom.Grade} - {bottom.Name}\n\n";
            report += $"عدد الطلاب: {total}\n";
            report += $"عدد الناجحين: {passed}\n";
            report += $"عدد الراسبين: {failed}\n";
            report += $"النسبة المئوية للنجاح: {successRate:F2}%\n\n";
            report += "التوزيع حسب التقديرات:\n";
            report += $"- ممتاز (90+): {excellent}\n";
            report += $"- جيد جداً (80-89): {veryGood}\n";
            report += $"- جيد (70-79): {good}\n";
            report += $"- مقبول (60-69): {fair}\n";
            report += $"- ضعيف (اقل من 60): {weak}";

            reportBox.Text = report;
        }

        private void UcReports_Resize(object sender, EventArgs e)
        {
            // تحديث حجم الرسوم البيانية حسب حجم النافذة
            int chartWidth = (this.Width / 3) - 30;
            chartPie.Size = new Size(chartWidth, 300);
            chartBar.Size = new Size(chartWidth, 300);
            chartLine.Size = new Size(chartWidth, 300);

            // تحديث مواقع الرسوم البيانية
            chartPie.Location = new Point(20, 60);
            chartBar.Location = new Point(20 + chartWidth + 10, 60);
            chartLine.Location = new Point(20 + 2 * (chartWidth + 10), 60);
            // تحديث حجم التقرير النصي ليكون مناسبًا مع الـ panel
            reportBox.Width = this.ClientSize.Width - 40; // تعديل عرض الـ RichTextBox ليكون مناسبًا
        }

        private void BtnSaveReport_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(reportBox.Text))
            {
                MessageBox.Show("لا يوجد تقرير لحفظه.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string moqarrar = cmbMoqarrar.SelectedItem?.ToString() ?? "غير_معروف";
            string fasl = cmbFasl.SelectedItem?.ToString() ?? "غير_معروف";
            string fileName = $"تقرير درجات - {moqarrar} - {fasl} - {Guid.NewGuid().ToString().Substring(0, 6)}.txt";

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.FileName = fileName;
                sfd.Filter = "Text Files (*.txt)|*.txt";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    System.IO.File.WriteAllText(sfd.FileName, reportBox.Text);
                    MessageBox.Show($"تم حفظ التقرير في: {sfd.FileName}", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                reportBox.ReadOnly = true;
            }
        }
    }
}
