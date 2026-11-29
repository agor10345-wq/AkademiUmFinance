using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using AkademiUmFinance.Models;

namespace AkademiUmFinance.Views
{
    public partial class UsersWindow : Window
    {
        private readonly List<AppUser> _users;

        public UsersWindow(List<AppUser> users)
        {
            InitializeComponent();
            _users = users;
            UsersGrid.ItemsSource = _users;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            string fullName = FullNameBox.Text.Trim();
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Заполните ФИО, логин и пароль администратора.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_users.Any(u => u.Login.Equals(login, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Пользователь с таким логином уже существует.", "Дубликат логина", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _users.Add(new AppUser
            {
                FullName = fullName,
                Login = login,
                PasswordHash = password,
                Role = UserRole.Administrator
            });

            UsersGrid.ItemsSource = null;
            UsersGrid.ItemsSource = _users;

            FullNameBox.Clear();
            LoginBox.Clear();
            PasswordBox.Clear();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (UsersGrid.SelectedItem is not AppUser selected)
                return;

            if (selected.Role == UserRole.Director)
            {
                MessageBox.Show("Нельзя удалить учётную запись руководителя.", "Ограничение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить администратора «{selected.FullName}» ({selected.Login})?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _users.Remove(selected);
                UsersGrid.ItemsSource = null;
                UsersGrid.ItemsSource = _users;
            }
        }
    }
}
