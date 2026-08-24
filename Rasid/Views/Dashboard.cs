using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using Tools;

namespace Rasid
{
    public class Dashboard : Form
    {
        private Panel headerbar, MainContainer, navbar, mainScreen;
        private PictureBox BurgerIcon;
        private bool isBurgerClicked = false, isExitInitiated = false, isLoggingOut = false, isAdmin, isLogoutFromMenu = false;
        private CustomMenu menu;
        private string Current_User;
        private string Current_Privilege;
        private string connectionString => funcHelper.GetConnectionString();
        public Dashboard(string current_user)
        {
            Current_User = current_user;
            GetCurrentPrivilege();
            InitializeUI();
        }
        public Dashboard()
        {
            InitializeUI();
        }
        private void InitializeUI()
        {
            SetupForm();
            SetupHeader();
            SetupMenu();
            SetupHomePage();
        }
        private void SetupForm()
        {
            this.FormBorderStyle = FormBorderStyle.SizableToolWindow;
            Text = "لوحة التحكم";
            Size = MaximumSize = MinimumSize = new Size(1400, 700);
            StartPosition = FormStartPosition.CenterScreen;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            BackColor = Color.White;
            try { Icon = new Icon("images/icon.ico"); } catch { }
            FormClosing += ConfirmExit;
        }
        private void ConfirmExit(object sender, FormClosingEventArgs e)
        {
            if (e == null) return;

            if (isLogoutFromMenu) return;

            if (isLoggingOut)
            {
                new LoginScreen().Show();
                return;
            }
            if (!isExitInitiated)
            {
                DialogResult result = MessageBox.Show("هل أنت متأكد من الخروج نهائيًا من البرنامج؟", "تحذير",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                }
                else
                {
                    isExitInitiated = true;

                    MessageBox.Show("شكراً لك على استخدامك برنامجنا ✨، إلى اللقاء في وقت آخر", "ترحيب",
                        MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                    Application.Exit();
                }
            }
        }
        private void SetupHeader()
        {
            headerbar = funcHelper.CreatePanel(DockStyle.Top, new Size(0, Height / 10 - 15), Color.FromArgb(6, 123, 164));
            Controls.Add(headerbar);
            headerbar.Controls.Add(funcHelper.CreateLabel("راصــــــد", new Point((Width / 5) * 4, 0), 20, Color.White));

            BurgerIcon = funcHelper.CreatePictureBox(new Size(30, 30), new Point(20, 12), "images/burger.png");
            headerbar.Controls.Add(BurgerIcon);
            BurgerIcon.Click += ToggleMenu;
        }
        private void SetupHomePage()
        {
            MainContainer = funcHelper.CreatePanel(new Size(Width - 35, (Height / 5) * 4 + 20), new Point(10, Height / 10), SystemColors.Control);
            navbar = funcHelper.CreatePanel(new Size((Width / 5) * 4, Height / 6), new Point(Height / 3, 10), SystemColors.Control);
            mainScreen = funcHelper.CreatePanel(new Size((Width / 5) * 4, (Height / 2) + 80), new Point(Height / 3, Height / 5), Color.White);

            Controls.Add(MainContainer);
            MainContainer.Controls.AddRange(new Control[] { navbar, mainScreen });

            Setupnavbar();
        }
        private FlowLayoutPanel itemContainer;
        private void Setupnavbar()
        {
            itemContainer = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                WrapContents = false
            };

            itemContainer.Controls.Add(new IconPanel("المقررات", "images/books.png", IconClick));
            itemContainer.Controls.Add(new IconPanel("الدرجات", "images/marks.png", IconClick));
            itemContainer.Controls.Add(new IconPanel("التقارير", "images/reports.png", IconClick));
            itemContainer.Controls.Add(new IconPanel("الطلاب", "images/stduents.png", IconClick));

            navbar.Controls.Add(itemContainer);
            mainScreen.AutoScroll = true;
        }
        private void IconClick(object sender, EventArgs e)
        {
            IconPanel clickedIcon = sender as IconPanel;
            if (clickedIcon != null)
            {
                // تغيير اللون للخلفية عند النقر
                clickedIcon.BackColor = SystemColors.ControlLight;

                // إعادة اللون للأيقونات الأخرى
                foreach (Control control in itemContainer.Controls)
                {
                    if (control is IconPanel)
                    {
                        IconPanel iconPanel = control as IconPanel;

                        // مقارنة الأيقونة الحالية بالأيقونة التي تم النقر عليها
                        if (iconPanel != clickedIcon)
                        {
                            iconPanel.BackColor = Color.White;
                        }
                    }
                }

                // تغيير محتوى mainScreen بناءً على الأيقونة النقر عليها
                mainScreen.Controls.Clear(); // مسح المحتوى القديم

                // التحقق من النص الخاص بالأيقونة وتحديد الـ UserControl المناسب
                switch (clickedIcon.IconText)
                {
                    case "المقررات":
                        var ucCourses = new Courses(isAdmin); // UserControl يحتوي على جدول المقررات
                        ucCourses.Dock = DockStyle.Fill;
                        mainScreen.Controls.Add(ucCourses);
                        break;
                    case "الدرجات":
                        var ucGrades = new Grades(isAdmin); // UserControl يحتوي على جدول الدرجات
                        ucGrades.Dock = DockStyle.Fill;
                        mainScreen.Controls.Add(ucGrades);
                        break;
                    case "التقارير":
                        // عند إضافة UcReports إلى الشاشة الرئيسية
                        var ucReports = new UcReports(); // UserControl يحتوي على تقارير
                        ucReports.Dock = DockStyle.Fill;
                        ucReports.AutoScroll = true; // تمكين التمرير داخل الـ UserControl
                        mainScreen.Controls.Add(ucReports);
                        break;
                    case "الطلاب":
                        var ucStudents = new Students(isAdmin); // UserControl يحتوي على جدول الطلاب
                        ucStudents.Dock = DockStyle.Fill;
                        mainScreen.Controls.Add(ucStudents);
                        break;
                    default:
                        break;
                }
            }
        }
        private void GetCurrentPrivilege()
        {
            using (SqlConnection cn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT الصلاحية FROM Users WHERE اسم_المستخدم = @username", cn);
                cmd.Parameters.AddWithValue("@username", Current_User);
                cn.Open();
                object result = cmd.ExecuteScalar();
                Current_Privilege = result?.ToString() ?? "مستخدم";
                if (Current_Privilege == "مسوؤل")
                    isAdmin = true;
                else
                    isAdmin = false;
            }
        }
        private void SetupMenu()
        {
            menu = new CustomMenu(240, Height, Color.FromArgb(6, 123, 164)) { Visible = false, Top = 50 };
            Controls.Add(menu);

            menu.AddItem("الصفحة الرئيسية", "images/home.png", (s, e) =>
            {
                this.Controls.Clear();
                InitializeUI();
            });
            menu.AddItem("المستخدمين", "images/users.png", (s, e) => new usersList(Current_User).ShowDialog());
            menu.AddItem("أضافة مستخدم", "images/add.png", (s, e) =>
            {
                this.Opacity = 0.9;
                var userForm = new User(Current_User, true);
                userForm.ShowDialog();
                this.Opacity = 1.0;
            });
            menu.AddItem("حساب المستخدم", "images/account.png", (s, e) =>
            {
                this.Opacity = 0.95;
                new User(Current_User, Current_User).ShowDialog();
                this.Opacity = 1.0;
            });

            menu.AddItem("تسجيل الخروج", "images/logout.png", (s, e) =>
            {
                isLoggingOut = true;
                this.Close();
            });
            menu.AddItem("اغلاق البرنامج", "images/exit.png", (s, e) =>
            {
                DialogResult result = MessageBox.Show("هل أنت متأكد من الخروج نهائيًا من البرنامج؟", "تحذير",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    isLogoutFromMenu = true;
                    MessageBox.Show("شكراً لك على استخدامك برنامجنا ✨، إلى اللقاء في وقت آخر", "ترحيب",
                        MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    Application.Exit();
                }
            });
        }
        private void ToggleMenu(object sender, EventArgs e) => menu.Visible = (isBurgerClicked = !isBurgerClicked);
    }
}
