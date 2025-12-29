using Library.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace Library
{
    public partial class MainWindow : Window
    {
        private readonly BookListEntities _context = new BookListEntities();

        public MainWindow()
        {
            InitializeComponent();
            LoadStatuses();
            LoadBooks();
        }

        private void LoadStatuses()
        {
            statusFilter.ItemsSource = Enum.GetValues(typeof(ReadingStatus));
        }

        public void LoadBooks()
        {
            booksGrid.ItemsSource = _context.Books
                .Include(b => b.Authors)
                .Include(b => b.Genres)
                .Include(b => b.Statuses)
                .ToList();
        }

        public void RefreshBookList()
        {
            LoadBooks();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new EditBook(null, this);
            window.ShowDialog();
        }

        private void booksGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (booksGrid.SelectedItem is Books selectedBook)
            {
                var window = new EditBook(selectedBook, this);
                window.ShowDialog();
            }
        }

        private void FilterButton_Click(object sender, RoutedEventArgs e)
        {
            var query = _context.Books
                .Include(b => b.Authors)
                .Include(b => b.Genres)
                .Include(b => b.Statuses)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(nameFilter.Text))
            {
                query = query.Where(b => b.Name.Contains(nameFilter.Text));
            }

            if (!string.IsNullOrWhiteSpace(authorFilter.Text))
            {
                query = query.Where(b => b.Authors.Name.Contains(authorFilter.Text));
            }

            if (!string.IsNullOrWhiteSpace(yearFilter.Text) &&
                int.TryParse(yearFilter.Text, out int year))
            {
                query = query.Where(b => b.Publicated == year);
            }

            if (statusFilter.SelectedItem is ReadingStatus status)
            {
                query = query.Where(b => b.ReadingStatus == status);
            }

            booksGrid.ItemsSource = query.ToList();
        }

        private bool _isDarkTheme = false;

        private void ThemeButton_Click(object sender, RoutedEventArgs e)
        {
            var dict = new ResourceDictionary();

            if (_isDarkTheme)
                dict.Source = new Uri("Themes/LightTheme.xaml", UriKind.Relative);
            else
                dict.Source = new Uri("Themes/DarkTheme.xaml", UriKind.Relative);

            Application.Current.Resources.MergedDictionaries.Clear();
            Application.Current.Resources.MergedDictionaries.Add(dict);

            _isDarkTheme = !_isDarkTheme;
        }

    }
}