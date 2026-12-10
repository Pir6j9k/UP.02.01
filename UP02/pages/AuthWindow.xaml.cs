using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace UP02.pages
{
    /// <summary>
    /// Interaction logic for AuthWindow.xaml
    /// </summary>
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
            this.Close();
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
                if (string.IsNullOrEmpty(LoginTbx.Text) || string.IsNullOrEmpty(PassPB.Password))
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
                MessageBox.Show($"Добро пожаловать, {user.FIO}");
                OpenMainWindow();
            }
            catch { }

        }

    }
}
