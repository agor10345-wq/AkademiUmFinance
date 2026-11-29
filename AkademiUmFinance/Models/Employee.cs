using System;

namespace AkademiUmFinance.Models
{
    public class Employee
    {
        private Guid _id;
        private string _fullName = string.Empty;
        private string _position = string.Empty;
        private string _phone = string.Empty;
        private decimal _baseSalary;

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
                    throw new ArgumentException("ФИО сотрудника не может быть пустым.");
                _fullName = value.Trim();
            }
        }

        public string Position
        {
            get => _position;
            set => _position = string.IsNullOrWhiteSpace(value) ? "Педагог" : value.Trim();
        }

        public string Phone
        {
            get => _phone;
            set => _phone = value?.Trim() ?? string.Empty;
        }

        public decimal BaseSalary
        {
            get => _baseSalary;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Оклад не может быть отрицательным.");
                _baseSalary = value;
            }
        }

        public Employee()
        {
            _id = Guid.NewGuid();
        }

        public Employee(string fullName, string position, string phone, decimal baseSalary)
        {
            _id = Guid.NewGuid();
            FullName = fullName;
            Position = position;
            Phone = phone;
            BaseSalary = baseSalary;
        }

        public override string ToString() => $"{FullName} ({Position})";
    }
}
