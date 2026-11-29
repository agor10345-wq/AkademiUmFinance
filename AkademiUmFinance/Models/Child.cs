using System;

namespace AkademiUmFinance.Models
{
    public class Child
    {
        private Guid _id;
        private string _fullName = string.Empty;
        private int _age;
        private string _parentPhone = string.Empty;
        private string _activeDirection = string.Empty;

        public Guid Id
        {
            get => _id;
            set => _id = value == Guid.Empty ? Guid.NewGuid() : value;
        }

        public string FullName
        {
            get => _fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("ФИО воспитанника не может быть пустым.");
                _fullName = value.Trim();
            }
        }

        public int Age
        {
            get => _age;
            set
            {
                if (value < 1 || value > 14)
                    throw new ArgumentException("Возраст воспитанника должен быть от 1 до 14 лет.");
                _age = value;
            }
        }

        public string ParentPhone
        {
            get => _parentPhone;
            set => _parentPhone = value?.Trim() ?? string.Empty;
        }

        public string ActiveDirection
        {
            get => _activeDirection;
            set => _activeDirection = value?.Trim() ?? "Раннее развитие";
        }

        public Child()
        {
            _id = Guid.NewGuid();
            _age = 5;
        }

        public Child(string fullName, int age, string parentPhone, string activeDirection)
        {
            _id = Guid.NewGuid();
            FullName = fullName;
            Age = age;
            ParentPhone = parentPhone;
            ActiveDirection = activeDirection;
        }

        public override string ToString() => $"{FullName} ({Age} лет)";
    }
}
