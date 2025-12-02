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
    /// Логика взаимодействия для CrudWindow.xaml
    /// </summary>
    public partial class CrudWindow : Window
    {
        private readonly FakeDatabase _db;
        public CrudWindow(FakeDatabase db)
        {
            InitializeComponent();
            _db = db;
            var genres = _db.Genres.ToList();
            GenreFilter.ItemsSource = genres;
            GenreFilter.DisplayMemberPath = "Name";
            GenreFilter.SelectedIndex = 0;
            var movie = _db.Movies.ToList();
            MovieList.ItemsSource = movie;
            MovieList.DisplayMemberPath = "Title";
            MovieList.SelectedIndex = 0;
        }
        private void CreateMovie_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(Moviename.Text) &&
                !string.IsNullOrWhiteSpace(MovieYear.Text) &&
                !string.IsNullOrWhiteSpace(MovieRating.Text) &&
                GenreFilter.SelectedItem != null)
            {
                if (!int.TryParse(MovieYear.Text, out int year))
                {
                    MessageBox.Show("Год должен быть числом!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!double.TryParse(MovieRating.Text, out double rating))
                {
                    MessageBox.Show("Рейтинг должен быть числом!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var movie = new Movie
                {
                    Title = Moviename.Text,
                    Year = year,
                    Rating = rating,
                    GenreId = (GenreFilter.SelectedItem as Genre).Id
                };

                _db.Movies.Add(movie);
                _db.SaveChanges();

                MessageBox.Show("Фильм добавлен!");
            }
            else
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

        }

        private void DeleteMovie_Click(object sender, RoutedEventArgs e)
        {
            if (MovieList.SelectedItem != null)
            {
                var selectedMovie = MovieList.SelectedItem as Movie;

                _db.Movies.Remove(selectedMovie);
                _db.SaveChanges();

                MessageBox.Show("Фильм удалён!");
            }
            else
            {
                MessageBox.Show("Выберите фильм для удаления!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
