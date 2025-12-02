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
    /// Логика взаимодействия для MovieWindow.xaml
    /// </summary>
    public partial class MovieWindow : Window
    {
        private readonly FakeDatabase _db;
        private readonly User _currentUser;
        private bool _sortDescending = true;
        public MovieWindow(FakeDatabase db, User currentUser)
        {
            InitializeComponent();
            _db = db;
            _currentUser = currentUser;

            UserLabel.Text = _currentUser.Username;
            MoviesGrid.ItemsSource = _db.Movies;
            var genres = _db.Genres.ToList();
            genres.Insert(0, new Genre { Id = 0, Name = "Все жанры" });
            GenreFilter.ItemsSource = genres;
            GenreFilter.DisplayMemberPath = "Name";
            GenreFilter.SelectedIndex = 0;
            RoleSwap(_currentUser);
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var login = new LoginWindow();
            login.Show();
            this.Close();
        }
        private void DataGridRow_RightClick(object sender, MouseButtonEventArgs e)
        {
            if (_currentUser.RoleId != 1)
            {
                e.Handled = true;
                MessageBox.Show("У вас нет полномочий!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }


            var crud = new CrudWindow(_db);
            crud.Show();
        }

        private void RoleSwap(User user)
        {
            if (user.RoleId == 0)
            {
                GenreFilter.Visibility = Visibility.Hidden;
                SortBtn.Visibility = Visibility.Hidden;
                SearchBox.Visibility = Visibility.Hidden;
               
            }
            else if (user.RoleId == 1)
            {
                GenreFilter.Visibility = Visibility.Visible;
                SortBtn.Visibility = Visibility.Visible;
                SearchBox.Visibility = Visibility.Visible;
            }
            else
            {
                GenreFilter.Visibility = Visibility.Visible;
                SortBtn.Visibility = Visibility.Visible;
                SearchBox.Visibility = Visibility.Visible;
            }
        }
        private void MoviesGrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            if (e.Row.Item is Movie movie)
            {
                if (movie.Rating > 8.9)
                {
                    e.Row.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2E8B57"));
                    e.Row.Foreground = Brushes.White;
                }
                else
                {
                    e.Row.Background = Brushes.White;
                    e.Row.Foreground = Brushes.Black;
                }
            }
        }

        private void SortBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_sortDescending)
            {
                MoviesGrid.ItemsSource = _db.Movies.OrderByDescending(m => m.Rating).ToList();
                (sender as Button).Content = "Сортировать по рейтингу ↑";
            }
            else
            {
                MoviesGrid.ItemsSource = _db.Movies.OrderBy(m => m.Rating).ToList();
                (sender as Button).Content = "Сортировать по рейтингу ↓";
            }
            _sortDescending = !_sortDescending;
        }

        private void SortRatingAsc()
        {

        }
        private void MoviesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e) { }
        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = SearchBox.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(searchText))
            {

                MoviesGrid.ItemsSource = _db.Movies;
            }
            else
            {
                MoviesGrid.ItemsSource = _db.Movies.Where(m => m.Title != null && m.Title.ToLower().Contains(searchText)).ToList();
            }

        }
        private void GenreFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (GenreFilter.SelectedItem is Genre SelectedGenre)
            {

                if (GenreFilter.SelectedIndex == 0)
                {
                    MoviesGrid.ItemsSource = _db.Movies;
                }
                else
                {
                    MoviesGrid.ItemsSource = _db.Movies.Where(m => m.Genre != null && m.Genre.Id == SelectedGenre.Id).ToList();
                }
            }
        }

        private void MoviesGrid_MouseRightButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {

        }
    }
}
