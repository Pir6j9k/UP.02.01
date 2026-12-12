using System;
using System.Linq;
using System.Windows;

namespace UP02.pages
{
    public partial class AuthWindow : Window
    {
        public AuthWindow()
        {
            InitializeComponent();
        }

        private void OpenMainWindow()
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }

        private void GuestBtn_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            OpenMainWindow();
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(LoginTbx.Text) || string.IsNullOrWhiteSpace(PassPB.Password))
                {
                    MessageBox.Show("Введите логин и/или пароль!");
                    return;
                }

                User user = Core.DB.Users.FirstOrDefault(u => u.Login == LoginTbx.Text && u.Password == PassPB.Password);

                if (user == null)
                {
                    MessageBox.Show("Пользователь не найден!");
                    return;
                }

                Core.CurrentUser = user;

                MessageBox.Show($"Добро пожаловать, {user.FullName}");

                OpenMainWindow();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка авторизации: " + ex.Message);
            }
        }
    }
}