using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Tools;

namespace Rasid
{
    public class LoginScreen : BaseForm
    {
        private string connectionString => funcHelper.GetConnectionString();
        private characterTextBox UserName;
        private CTextBox PassWord;
        private CButton loginButton, logoutButton;
        private CcheckBox isShow;

        public LoginScreen() { InitializeUI(); }

        private void InitializeUI()
        {
            try { this.Icon = new Icon("images/icon.ico"); } catch (Exception ex) { MessageBox.Show(ex.ToString()); }
            // إنشاء اللوحة الجانبية
            Panel leftPanel = funcHelper.CreatePanel(DockStyle.Left, new Size(Width / 2, 0), Color.FromArgb(6, 123, 164));
            leftPanel.Controls.Add(funcHelper.CreatePictureBox(new Size(150, 150), new Point(100, 80), "images/white-logo.png"));
            leftPanel.Controls.Add(funcHelper.CreateLabel("راصــــــد", new Point(105, 210), 20, Color.White));
            leftPanel.Controls.Add(funcHelper.CreatePanel(new Size(200, 5), new Point(65, 270), Color.White));
            Label descriptionLabel=funcHelper.CreateLabel("برنامج متكامل لمراقبة وتحليل\n الاداء الاكاديمي للطلاب بدقة وسهولة", new Point(45, 280), 10, Color.White, true);
            descriptionLabel.TextAlign = ContentAlignment.TopCenter;
            leftPanel.Controls.Add(descriptionLabel);
            Controls.Add(leftPanel);

            // إنشاء عناصر الإدخال
            UserName = funcHelper.CreatecharacterTextBox(new Size(240, 30), new Point(425, 180), 10, true);
            PassWord = funcHelper.CreateNormalTextBox(new Size(240, 30), new Point(425, 255), 10, true);
            PassWord.UseSystemPasswordChar = true; // تعيين الخاصية بعد الإنشاء
            isShow = funcHelper.CreateCcheckBox("عرض كلمة المرور", new Point(560, 287), 10);
            loginButton = funcHelper.CreateNormalButton("دخـــــول", new Size(240, 38), new Point(425, 315), 15);
            logoutButton = funcHelper.CreateNormalButton("خـــــروج", new Size(240, 38), new Point(425, 358), 15);

            // إضافة العناصر إلى النموذج
            Controls.AddRange(new Control[] {
                funcHelper.CreateLabel("تسجيـــل الدخـــول", new Point(435, 50), 20),
                funcHelper.CreateLabel("أسم المستخـــدم", new Point(550, 140), 12),
                funcHelper.CreateLabel("كلمة المرور", new Point(580, 220), 12),
                UserName, PassWord, isShow, loginButton, logoutButton
            });

            // الأحداث
            isShow.CheckedChanged += (s, e) => PassWord.UseSystemPasswordChar = !isShow.Checked;
            logoutButton.Click += (s, e) => { if (MessageBox.Show("هل أنت متأكد من الخروج؟", "تحذير", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes) Application.Exit(); };
            loginButton.Click += Login_Check;
        }
        private async void Login_Check(object sender, EventArgs e)
        {
            loginButton.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                bool isValid = await CheckUserCredentialsAsync(UserName.Text, PassWord.Text);
                if (isValid)
                {
                    new Dashboard(UserName.Text.Trim()).Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("خطأ في تسجيل الدخول، أعد المحاولة", "معلومات", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            finally
            {
                loginButton.Enabled = true;
                Cursor = Cursors.Default;
            }
        }
        private async Task<bool> CheckUserCredentialsAsync(string user, string password)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE اسم_المستخدم = @user AND كلمة_المرور = @password", cn))
                {
                    cmd.Parameters.AddWithValue("@user", user);
                    cmd.Parameters.AddWithValue("@password", password);
                    await cn.OpenAsync();
                    int count = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في الاتصال بقاعدة البيانات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
