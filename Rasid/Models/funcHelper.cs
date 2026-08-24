using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;

namespace Tools
{
    public static class funcHelper
    {
        private static string cachedConnectionString = null;

        public static string GetConnectionString()
        {
            if (!string.IsNullOrEmpty(cachedConnectionString))
                return cachedConnectionString;

            // Search for RasidDB.mdf in base directory or project folder
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RasidDB.mdf");
            if (!File.Exists(dbPath))
            {
                string projectPath = @"D:\مشاريعي\Rasid\Rasid\RasidDB.mdf";
                if (File.Exists(projectPath))
                {
                    dbPath = projectPath;
                }
            }

            // Candidates to try connecting dynamically
            string[] servers = new string[]
            {
                @".\SQLEXPRESS",
                @"(LocalDB)\MSSQLLocalDB",
                @"(local)",
                @"localhost"
            };

            foreach (string server in servers)
            {
                string connStr = $"Data Source={server};AttachDbFilename={dbPath};Integrated Security=True;Connect Timeout=3";
                try
                {
                    using (SqlConnection cn = new SqlConnection(connStr))
                    {
                        cn.Open();
                        cachedConnectionString = connStr;
                        return connStr;
                    }
                }
                catch
                {
                    // Try next candidate
                }
            }

            cachedConnectionString = $"Data Source=.\\SQLEXPRESS;AttachDbFilename={dbPath};Integrated Security=True;Connect Timeout=5";
            return cachedConnectionString;
        }
        public static Image LoadImage(string path)
        {
            try { return Image.FromFile(path); }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل صورة الشعار: " + ex.Message);
                return null;
            }
        }

        public static Panel CreatePanel(DockStyle dock, Size size, Color backColor)
        {
            return new Panel { Dock = dock, Size = size, BackColor = backColor };
        }

        public static Panel CreatePanel(Size size, Point location, Color backColor)
        {
            return new Panel { Size = size, Location = location, BackColor = backColor, BorderStyle = BorderStyle.FixedSingle };
        }

        public static PictureBox CreatePictureBox(Size size, Point location, string path)
        {
            return new PictureBox { Size = size, SizeMode = PictureBoxSizeMode.Zoom, Image = LoadImage(path), Location = location };
        }

        public static Label CreateLabel(string text, Point location, int fontSize, Color? color = null, bool rtl = false)
        {
            var label = new Clabel { Text = text, Location = location };
            label.SetFont(fontSize);
            if (color.HasValue) label.ForeColor = color.Value;
            if (rtl) label.RightToLeft = RightToLeft.Yes;
            return label;
        }
        public static characterTextBox CreatecharacterTextBox(Size size, Point location, int fontSize, bool isArabic = false)
        {
            var textBox = new characterTextBox { Size = size, Location = location };
            textBox.SetFont(fontSize);
            if (isArabic) textBox.RightToLeft = RightToLeft.Yes;
            return textBox;
        }
        public static NumericalTextBox CreateNumericalTextBox(Size size, Point location, int fontSize, bool isArabic = false)
        {
            var textBox = new NumericalTextBox { Size = size, Location = location };
            textBox.SetFont(fontSize);
            if (isArabic) textBox.RightToLeft = RightToLeft.Yes;
            return textBox;
        }
        public static CTextBox CreateNormalTextBox(Size size, Point location, int fontSize, bool isArabic = false)
        {
            var textBox = new CTextBox { Size = size, Location = location };
            textBox.SetFont(fontSize);
            if (isArabic) textBox.RightToLeft = RightToLeft.Yes;
            return textBox;
        }
        public static CcomoBox CreateCcomoBox(Size size, Point location)
        {
            return new CcomoBox { Size = size, Location = location ,DropDownStyle= ComboBoxStyle.DropDownList};
        }
        public static CButton CreateNormalButton(string text, Size size, Point location, int fontSize)
        {
            return new CButton { Text = text, Size = size, Location = location };
        }
        public static Button CreateButton(string text, Size size, Point location, int fontSize, Color? color = null)
        {
            Button b = new Button { Text = text, Size = size, Location = location };
            b.FlatStyle = FlatStyle.Flat;
            if (color.HasValue) b.BackColor = color.Value;
            return b;
        }
        public static CDataGridView CreateDataGridView(Point location, Size size,Color? color1=null, Color? color2 = null)
        {
            CDataGridView tb = new CDataGridView();
            tb.Location = location;
            tb.Size = size;
            if (color1.HasValue) tb.AlternatingRowsDefaultCellStyle.BackColor = color1.Value;
            if (color2.HasValue) tb.DefaultCellStyle.BackColor = color2.Value;
            return tb;
        }
        public static CcheckBox CreateCcheckBox(string text, Point location, int fontSizet)
        {
            return new CcheckBox { Text = text, Location = location, RightToLeft = RightToLeft.Yes };
        }
        public static ProgressBar CreateProgressBar()
        {
            return new ProgressBar
            {
                Dock = DockStyle.Bottom,
                Height = 10,
                ForeColor = Color.Blue,
                Style = ProgressBarStyle.Continuous,
                Maximum = 100
            };
        }
    }
}
