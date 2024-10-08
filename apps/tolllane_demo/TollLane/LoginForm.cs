using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reactive.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using IV.TGMSDataContext;
using TollLane.TollLane.OnScreenKeyboards;

namespace TollLane.TollLane
    {
    public partial class LoginForm : Form {
        private string _username;

        //public string Username {
        //    get => _username;
        //    set => this.RaiseAndSetIfChanged(ref _username, value);
        //}

        //// This is your ViewModel property for Password
        //private string _password;
        //public string Password {
        //    get => _password;
        //    set => this.RaiseAndSetIfChanged(ref _password, value);
        //}
        internal Users LoginUser { get; private set; }

        public LoginForm() {
            InitializeComponent();

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;

            InitializeUsers();
            LoginUser = new Users();

            textBoxPassword.KeyDown += TextBoxPassword_KeyDown;
        }

        private void TextBoxPassword_KeyDown(object? sender, KeyEventArgs e) {
            if(e.KeyCode == Keys.Enter) {
                ProcessLogin();
            }
        }

        private async void InitializeUsers() {
            await using var context = TollLaneContext.Create(AppState.Instance.Settings.DBUrl, AppState.Instance.Settings.DBUserName, AppState.Instance.Settings.DBPwd);
            var users = context.Users.ToList();
            var user = users.FirstOrDefault(u => u.role == Role.CASHIER);
                if (user != null) {
                    labelUserName.Text = user.name;
                    labelUserName.Tag = user;  
                }
        }

        private void iconButtonLogin_Click(object sender, EventArgs e) {
            string dateString = "2024-12-16"; // Example date string
            DateTime expiredate = DateTime.Parse(dateString);
            var today = DateTime.Now;
            if (expiredate > today) {
                ProcessLogin();
            }
            else {
                LoginUser = null;              
                labelErrorMessage.Text = "Demo Expired.";
                labelErrorMessage.Visible = true;
            }
        }

        private void ProcessLogin() {
            if (ValidateUser()) {
                DialogResult = DialogResult.OK;
                this.Close();
            }
            else {
                labelErrorMessage.Text = "Invalid password.";
                labelErrorMessage.Visible = true;
            }
        }

        private bool ValidateUser() {
            if (labelUserName.Tag is Users user &&  user.password == textBoxPassword.Text) {
                LoginUser = user;
                return true;
            }
            else {
                LoginUser = null;
                return false;
            }

        }

        private void iconButtonExit_Click(object sender, EventArgs e) {
            this.Close();
        }

        private void LoginForm_Load(object sender, EventArgs e) {
            // iconButtonLogin.Enabled = false;
            labelErrorMessage.Visible = false;
            textBoxPassword.Text = string.Empty;
            //labelUserName.Text = string.Empty;
        }

        private void comboBoxUser_SelectedIndexChanged(object sender, EventArgs e) {
            //iconButtonLogin.Enabled = (texBoxUserName.Text > -1);
            labelErrorMessage.Visible = false;
        }

        private void iconPictureBoxKeyboard_Click(object sender, EventArgs e) {
            labelErrorMessage.Visible = false;
            var pwdKb = new PasswordKeyboard();
            if (pwdKb.ShowDialog() == DialogResult.OK) {
                textBoxPassword.Text = pwdKb.Password;
            }
        }
    }
}
