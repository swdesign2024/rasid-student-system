using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using Tools;

namespace Rasid
{
    public class User : BaseForm
    {
        private string connectionString => funcHelper.GetConnectionString();
        private characterTextBox UserName;
        private CTextBox PassWord;
        private CButton editButton, closeButton, svaeButton;
        private CcheckBox isShow;
        private CcomoBox privilegesList;

        private bool isSave = true;
        private bool isAddMode;
        private string Current_User;
        private string Select_User;
        private string Current_Privilege;

        public bool IsSavedSuccessfully { get; private set; } = false;

        public User(string current_user = "Admin", bool addMode = false)
        {
            Current_User = current_user;
            GetCurrentPrivilege();
            isAddMode = addMode;
            InitializeUI();

            if (!isAddMode)
                SetData();
            else
                PrepareAddMode();
        }
        public User(string current_user,string selectUser, bool addMode = false)
        {
            Current_User = current_user;
            Select_User = selectUser;
            GetCurrentPrivilege();
            isAddMode = addMode;
            InitializeUI();

            if (!isAddMode)
                SetData();
            else
                PrepareAddMode();
        }
        private void InitializeUI()
        {
            try { this.Icon = new Icon("images/icon.ico"); } catch (Exception ex) { MessageBox.Show(ex.ToString()); }

            Panel leftPanel = funcHelper.CreatePanel(DockStyle.Left, new Size(Width / 2, 0), Color.FromArgb(6, 123, 164));
            leftPanel.Controls.Add(funcHelper.CreatePictureBox(new Size(200, 200), new Point(70, 80), "images/account.png"));
            leftPanel.Controls.Add(funcHelper.CreateLabel("بيـانات المستـــخدم", new Point(70, 285), 18, Color.White));
            leftPanel.Controls.Add(funcHelper.CreatePanel(new Size(200, 5), new Point(70, 340), Color.White));
            Controls.Add(leftPanel);

            UserName = funcHelper.CreatecharacterTextBox(new Size(240, 30), new Point(425, 120), 10, true);
            PassWord = funcHelper.CreateNormalTextBox(new Size(240, 30), new Point(425, 185), 10, true);
            UserName.ReadOnly = PassWord.ReadOnly = true;
            PassWord.UseSystemPasswordChar = true;
            isShow = funcHelper.CreateCcheckBox("عرض كلمة المرور", new Point(560, 215), 10);

            privilegesList = funcHelper.CreateCcomoBox(new Size(240, 30), new Point(425, 270));
            privilegesList.Items.AddRange(new string[] { "مسوؤل", "مستخدم" });
            privilegesList.Enabled = Current_Privilege == "مسوؤل";

            editButton = funcHelper.CreateNormalButton("تعـــديــل", new Size(240, 38), new Point(425, 305), 15);
            svaeButton = funcHelper.CreateNormalButton("حـفـــــظ", new Size(240, 38), new Point(425, 305), 15);
            closeButton = funcHelper.CreateNormalButton("أغـــــلاق", new Size(240, 38), new Point(425, 348), 15);

            svaeButton.Visible = false;

            Controls.AddRange(new Control[] {
                funcHelper.CreateLabel("بيـانات المستـــخدم", new Point(435,30), 20),
                funcHelper.CreateLabel("أسم المستخـــدم", new Point(550,90), 12),
                funcHelper.CreateLabel("كلمة المرور", new Point(580, 155), 12),
                funcHelper.CreateLabel("الصــلاحيــة", new Point(573,235), 13),
                UserName, PassWord, isShow, editButton, closeButton,svaeButton,privilegesList
            });

            isShow.CheckedChanged += (s, e) => PassWord.UseSystemPasswordChar = !isShow.Checked;
            closeButton.Click += (s, e) => { if (isSave) this.Close(); else MessageBox.Show("يجب حفظ التعديلات", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error); };
            editButton.Click += editFunction;
            svaeButton.Click += saveFunction;
        }

        private void PrepareAddMode()
        {
            UserName.ReadOnly = PassWord.ReadOnly = false;
            editButton.Visible = false;
            svaeButton.Visible = true;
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
            }
        }
        private void SetData()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand("SELECT اسم_المستخدم, كلمة_المرور, الصلاحية FROM Users WHERE اسم_المستخدم = @currentUser", cn);
                    cmd.Parameters.AddWithValue("@currentUser", Select_User);

                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            UserName.Text = dr["اسم_المستخدم"].ToString();
                            PassWord.Text = dr["كلمة_المرور"].ToString();
                            privilegesList.Text = dr["الصلاحية"].ToString();
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void editFunction(object sender, EventArgs e)
        {
            UserName.ReadOnly = PassWord.ReadOnly = editButton.Visible = false;
            svaeButton.Visible = true;
            isSave = false;
        }

        private void saveFunction(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(connectionString))
                {
                    cn.Open();
                    SqlCommand cmd;

                    if (isAddMode)
                    {
                        cmd = new SqlCommand("INSERT INTO Users (اسم_المستخدم, كلمة_المرور, الصلاحية) VALUES (@username, @password, @privilege)", cn);
                    }
                    else
                    {
                        cmd = new SqlCommand("UPDATE Users SET اسم_المستخدم = @username, كلمة_المرور = @password, الصلاحية = @privilege WHERE اسم_المستخدم = @currentUser", cn);
                        cmd.Parameters.AddWithValue("@currentUser", Select_User);
                    }

                    cmd.Parameters.AddWithValue("@username", UserName.Text);
                    cmd.Parameters.AddWithValue("@password", PassWord.Text);
                    cmd.Parameters.AddWithValue("@privilege", privilegesList.Text);
                    cmd.ExecuteNonQuery();
                }

                IsSavedSuccessfully = true;
                this.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }
    }
}