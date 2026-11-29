using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using AkademiUmFinance.Models;
using AkademiUmFinance.Services;

namespace AkademiUmFinance.Views
{
    public partial class LoginWindow : Window
    {
        private readonly List<AppUser> _users;

        public AppUser? AuthenticatedUser { get; private set; }

        public LoginWindow()
        {
            InitializeComponent();
            var dataService = new JsonDataService();
            var db = dataService.LoadAll(dataService.DefaultPath);
            _users = db.Users;
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string pass = PasswordBox.Password;

            var user = _users.FirstOrDefault(u =>
                u.Login.Equals(login, StringComparison.OrdinalIgnoreCase) &&
                u.PasswordHash == pass);

            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль.", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            AuthenticatedUser = user;
            DialogResult = true;
        }
    }
}
