namespace AkademiUmFinance.Models
{
    public class AppUser
    {
        private string _login = string.Empty;
        private string _passwordHash = string.Empty;
        private string _fullName = string.Empty;
        private UserRole _role;

        public string Login { get => _login; set => _login = value; }
        public string PasswordHash { get => _passwordHash; set => _passwordHash = value; }
        public string FullName { get => _fullName; set => _fullName = value; }
        public UserRole Role { get => _role; set => _role = value; }

        public bool CanEditFinance() => Role == UserRole.Director;

        public string RoleDisplayName => Role == UserRole.Director ? "Руководитель" : "Администратор";
    }
}
