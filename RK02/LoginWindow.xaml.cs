using MovieCatalogApp.Data;
using RK02.Models;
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
using System.Windows.Shapes;

namespace RK02
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private readonly FakeDatabase _db;
        public LoginWindow()
        {
            InitializeComponent();
            _db = FakeDatabase.GetContext();
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            var username = TbBox.Text.Trim();
            var password = PwBox.Password;

            var user = _db.Users.FirstOrDefault(x => x.Username == username && x.Password == password);
            if (user == null)
            {
                InfoText.Text = "Неправильный Логин или пароль!";
                return;
            }

            var movieWindow = new MovieWindow(_db, user);
            movieWindow.Show();
            this.Close();
        }

        private void GuestBtn_Click(object sender, RoutedEventArgs e)
        {
            var guest = new User { Id = 0, Username = "Гость", Password = "", RoleId = 0, Role = null };
            var movieWindow = new MovieWindow(_db, guest);
            movieWindow.Show();
            this.Close();
        }

        private void TextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e) { }
    }
}
