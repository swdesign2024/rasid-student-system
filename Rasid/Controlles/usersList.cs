using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Tools;

namespace Rasid
{
    class usersList : Form
    {
        private characterTextBox searchName;
        private TableLayoutPanel usersContainer;
        private List<UserData> allUsers = new List<UserData>();
        private List<Panel> userPanels = new List<Panel>();
        private Button addUserButton;

        private string connectionString => funcHelper.GetConnectionString();

        private string Current_User;
        private string Current_Privilege;

        public usersList(string current_user = "Admin")
        {
            Current_User = current_user;
            GetCurrentPrivilege();
            InitializeUI();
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

        private void InitializeUI()
        {
            SetupForm();
            SetupHeader();
            SetupUserPanel();
            SetupAddUserButton();
        }

        private void SetupForm()
        {
            FormBorderStyle = FormBorderStyle.SizableToolWindow;
            Text = "Users List";
            Size = MaximumSize = MinimumSize = new Size(950, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            try { Icon = new Icon("images/icon.ico"); } catch { }
        }

        private void SetupHeader()
        {
            Controls.Add(funcHelper.CreateLabel("Users", new Point(30, 30), 20, Color.Black));

            searchName = funcHelper.CreatecharacterTextBox(new Size(240, 30), new Point(40, 80), 10, false);
            searchName.Text = "Search Here";
            searchName.BorderStyle = BorderStyle.FixedSingle;
            searchName.TextChanged += SearchName_TextChanged;
            Controls.Add(searchName);

            Panel borderIcon = funcHelper.CreatePanel(new Size(30, 30), new Point(282, 81), SystemColors.Control);
            borderIcon.Controls.Add(funcHelper.CreatePictureBox(new Size(20, 20), new Point(2, 3), "images/search.png"));
            Controls.Add(borderIcon);
        }

        private void SetupUserPanel()
        {
            usersContainer = new TableLayoutPanel();
            usersContainer.Size = new Size(850, 400);
            usersContainer.Location = new Point(40, 120);
            usersContainer.BackColor = Color.White;
            usersContainer.AutoScroll = true;

            usersContainer.ColumnCount = 3;
            usersContainer.RowCount = (int)Math.Ceiling((double)allUsers.Count / 3);

            for (int i = 0; i < 3; i++)
            {
                usersContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            }

            LoadUsersFromDatabase();
            DisplayUsers(allUsers);

            Controls.Add(usersContainer);
        }
        private void SetupAddUserButton()
        {
            addUserButton = funcHelper.CreateNormalButton("إضافة مستخدم", new Size(250, 30), new Point(640, 80), 12);
            addUserButton.Visible = Current_Privilege == "مسوؤل";
            addUserButton.Click += (s, e) =>
            {
                this.Opacity = 0.9;
                var userForm = new User(Current_User, true);
                userForm.FormClosed += (sender, args) => { ReloadUsers(); this.Opacity = 1.0; };
                userForm.ShowDialog();
            };
            Controls.Add(addUserButton);
        }
        private void ReloadUsers()
        {
            LoadUsersFromDatabase();
            DisplayUsers(allUsers);
        }
        private void LoadUsersFromDatabase()
        {
            allUsers.Clear();

            using (SqlConnection cn = new SqlConnection(connectionString))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Users", cn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    allUsers.Add(new UserData
                    {
                        ID = reader["المعرف"].ToString(),
                        Name = reader["اسم_المستخدم"].ToString(),
                        Password = reader["كلمة_المرور"].ToString(),
                        Role = reader["الصلاحية"].ToString()
                    });
                }

                reader.Close();
            }
        }
        private void DisplayUsers(List<UserData> users)
        {
            usersContainer.Controls.Clear();
            userPanels.Clear();

            foreach (var user in users)
            {
                var userCard = CreateUserCard(user);

                usersContainer.Controls.Add(userCard);
                userPanels.Add(userCard);
            }
        }

        private Panel CreateUserCard(UserData user)
        {
            var card = funcHelper.CreatePanel(new Size(250, 140), Point.Empty, Color.White);
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Padding = new Padding(5);

            var pictureBox = funcHelper.CreatePictureBox(new Size(70, 70), new Point(10, 15), "images/accountProfile.png");
            card.Controls.Add(pictureBox);

            var nameLabel = funcHelper.CreateLabel(user.Name, new Point(80, 10), 12, Color.Black);
            card.Controls.Add(nameLabel);

            var roleLabel = funcHelper.CreateLabel(user.Role ?? "No Role", new Point(80, 40), 10, Color.Gray);
            card.Controls.Add(roleLabel);

            string maskedPassword = new string('●', user.Password.Length);
            var passwordLabel = funcHelper.CreateLabel(maskedPassword, new Point(80, 70), 10, Color.DarkGray);
            card.Controls.Add(passwordLabel);

            Button viewButton = funcHelper.CreateButton("عرض", new Size(80, 25), new Point(10, 100), 12, Color.LightGreen);
            viewButton.Visible = Current_Privilege == "مسوؤل";
            viewButton.Click += (sender, e) =>
            {
                this.Opacity = 0.9;
                var userForm = new User(Current_User, user.Name);
                userForm.FormClosed += (s, args) => { ReloadUsers(); this.Opacity = 1.0; };
                userForm.ShowDialog();
            };
            card.Controls.Add(viewButton);

            Button deleteButton = funcHelper.CreateButton("حذف", new Size(80, 25), new Point(160, 100), 12, Color.IndianRed);
            deleteButton.Visible = Current_Privilege == "مسوؤل";
            deleteButton.Click += (sender, e) => DeleteUser(user.ID, card);
            card.Controls.Add(deleteButton);

            return card;
        }

        private void DeleteUser(string userId, Panel userCard)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to delete this user?", "Delete User", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                DeleteUserFromDatabase(userId);
                usersContainer.Controls.Remove(userCard);
                userPanels.Remove(userCard);
            }
        }

        private void DeleteUserFromDatabase(string userId)
        {
            using (SqlConnection cn = new SqlConnection(connectionString))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Users WHERE المعرف = @userId", cn);
                cmd.Parameters.AddWithValue("@userId", userId);
                cmd.ExecuteNonQuery();
            }
        }

        private void SearchName_TextChanged(object sender, EventArgs e)
        {
            string query = searchName.Text.Trim().ToLower();

            for (int i = 0; i < allUsers.Count; i++)
            {
                bool isMatch = allUsers[i].Name.ToLower().Contains(query) && !string.IsNullOrEmpty(query);

                userPanels[i].BackColor = isMatch ? Color.Wheat : Color.White;

                userPanels[i].Visible = isMatch || string.IsNullOrEmpty(query);
            }
        }
    }
    public class UserData
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }
        public string Password { get; set; }
    }
}
