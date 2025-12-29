using Library.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Windows;

namespace Library
{
    public partial class EditBook : Window
    {

        private BookListEntities _context = new BookListEntities();
        private Books _book;
        private readonly MainWindow _mainWindow;

        public EditBook(Books book, MainWindow owner = null)
        {
            InitializeComponent();
            _mainWindow = owner;
            statusCombo.ItemsSource = Enum.GetValues(typeof(ReadingStatus));

            if (book == null)
            {
                _book = new Books();
                DeleteButton.Visibility = Visibility.Collapsed;
                Title = "Добавление книги";
            }
            else
            {
                _book = _context.Books
                    .Include(b => b.Authors)
                    .Include(b => b.Genres)
                    .Include(b => b.Statuses)
                    .FirstOrDefault(b => b.Id == book.Id);

                nameTxt.Text = _book.Name;
                authorTxt.Text = _book.Authors?.Name;
                yearTxt.Text = _book.Publicated.ToString();
                genreTxt.Text = _book.Genres?.Name;
                statusCombo.SelectedItem = _book.ReadingStatus;

            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(nameTxt.Text) || string.IsNullOrEmpty(authorTxt.Text) ||
                string.IsNullOrEmpty(yearTxt.Text) || string.IsNullOrEmpty(genreTxt.Text) ||
                statusCombo.SelectedItem == null)
            {
                MessageBox.Show("Все поля обязательны для заполнения.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(yearTxt.Text, out int year))
            {
                MessageBox.Show("Год издания должен быть числом.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string authorName = authorTxt.Text.Trim();
            var author = _context.Authors.FirstOrDefault(a => a.Name == authorName);
            if (author == null)
            {
                author = new Authors { Name = authorName };
                _context.Authors.Add(author);
                _context.SaveChanges();
            }

            string genreName = genreTxt.Text.Trim();
            var genre = _context.Genres.FirstOrDefault(g => g.Name == genreName);
            if (genre == null)
            {
                genre = new Genres { Name = genreName };
                _context.Genres.Add(genre);
                _context.SaveChanges();
            }

            var status = statusCombo.ItemsSource = Enum.GetValues(typeof(ReadingStatus));


            _book.Name = nameTxt.Text.Trim();
            _book.AuthorId = author.Id;
            _book.GenreId = genre.Id;
            _book.ReadingStatus = (ReadingStatus)statusCombo.SelectedItem;
            _book.Publicated = year;

            if (_book.Id == 0)
            {
                _context.Books.Add(_book);
            }
            else
            {
                _context.Books.AddOrUpdate(_book);
            }

            _context.SaveChanges();
            DialogResult = true;
            _mainWindow?.RefreshBookList();
            Close();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите удалить эту книгу?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _context.Books.Remove(_book);
                _context.SaveChanges();
                DialogResult = true;
                _mainWindow?.RefreshBookList();
                Close();
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}