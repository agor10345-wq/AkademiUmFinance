using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using AkademiUmFinance.Models;

namespace AkademiUmFinance.Views
{
    public partial class EmployeesWindow : Window
    {
        private readonly List<Employee> _employees;

        public EmployeesWindow(List<Employee> employees)
        {
            InitializeComponent();
            _employees = employees;
            EmployeesGrid.ItemsSource = _employees;
            PositionCombo.SelectedIndex = 0;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string rawSalary = SalaryBox.Text.Replace(',', '.');
                if (!decimal.TryParse(rawSalary, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal salary))
                    throw new ArgumentException("Введите корректную сумму оклада.");

                var emp = new Employee(NameBox.Text, PositionCombo.Text, PhoneBox.Text, salary);
                _employees.Add(emp);

                EmployeesGrid.ItemsSource = null;
                EmployeesGrid.ItemsSource = _employees;
                NameBox.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (EmployeesGrid.SelectedItem is Employee selected)
            {
                if (MessageBox.Show($"Удалить сотрудника «{selected.FullName}»?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    _employees.Remove(selected);
                    EmployeesGrid.ItemsSource = null;
                    EmployeesGrid.ItemsSource = _employees;
                }
            }
        }
    }
}
