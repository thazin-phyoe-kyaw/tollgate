using ReactiveUI;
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
using TGMS.TollCollector.DataContext;
using TGMS.TollCollector.GraphQL;
using TGMS.TollCollector.OnScreenKeyboards;

namespace TGMS.TollCollector {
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
        internal User LoginUser { get; private set; }

        public LoginForm() {
            InitializeComponent();
            InitializeUsers();
            LoginUser = new User();
        }

        private async void InitializeUsers() {
            await using var context = new TGMSContext();
            var users = context.Users.ToList();
            users.ForEach(u => {
                if (u.role == Role.CASHIER) {
                    comboBoxUser.Items.Add(u);
                }
            });
        }

        private void iconButtonLogin_Click(object sender, EventArgs e) {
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
            if (comboBoxUser.SelectedItem is User user && user.password == textBoxPassword.Text) {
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
            comboBoxUser.SelectedItem = null;
        }

        private void comboBoxUser_SelectedIndexChanged(object sender, EventArgs e) {
            iconButtonLogin.Enabled = (comboBoxUser.SelectedIndex > -1);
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
