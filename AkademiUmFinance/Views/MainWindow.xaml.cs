using AkademiUmFinance.Models;
using AkademiUmFinance.Services;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace AkademiUmFinance.Views
{
    public partial class MainWindow : Window
    {
        private readonly AppUser _currentUser;
        private readonly JsonDataService _dataService = new();
        private readonly FinanceAnalyzer _analyzer = new();
        private CenterDatabase _database = new();
        private List<FinancialOperation> _displayedOperations = new();
        private string _currentFilePath;

        public MainWindow(AppUser user)
        {
            InitializeComponent();
            _currentUser = user;
            _currentFilePath = _dataService.DefaultPath;

            ApplyRolePermissions();
            LoadDatabase(_currentFilePath);
        }

        private void ApplyRolePermissions()
        {
            UserMenuLabel.Header = $"Пользователь: {_currentUser.RoleDisplayName} ({_currentUser.FullName})";
            if (!_currentUser.CanEditFinance())
            {
                AddExpenseBtn.IsEnabled = false;
                DeleteBtn.IsEnabled = false;
                AddExpenseBtn.ToolTip = "Доступно только руководителю";
                DeleteBtn.ToolTip = "Доступно только руководителю";
            }
            if (!_currentUser.CanEditFinance())
            {
                AddExpenseBtn.IsEnabled = false;
                DeleteBtn.IsEnabled = false;
                UsersMenuItem.Visibility = Visibility.Collapsed;
                AddExpenseBtn.ToolTip = "Доступно только руководителю";
                DeleteBtn.ToolTip = "Доступно только руководителю";
            }
        }

        private void LoadDatabase(string path)
        {
            try
            {
                bool existed = File.Exists(path);
                _database = _dataService.LoadAll(path);
                _currentFilePath = path;
                if (!existed)
                    _dataService.SaveAll(_currentFilePath, _database);

                RefreshView();
                StatusText.Text = $"Статус: База данных загружена ({Path.GetFileName(_currentFilePath)}) | Записей в журнале: {_database.Operations.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки файла: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshView()
        {
            var filtered = _analyzer.SearchOperations(
                _database.Operations,
                SearchBox.Text,
                FromDatePicker.SelectedDate,
                ToDatePicker.SelectedDate);

            int sortIdx = SortCombo.SelectedIndex;
            _displayedOperations = sortIdx switch
            {
                1 => _analyzer.SortOperations(filtered, byAmount: false, descending: false),
                2 => _analyzer.SortOperations(filtered, byAmount: true, descending: true),
                3 => _analyzer.SortOperations(filtered, byAmount: true, descending: false),
                _ => _analyzer.SortOperations(filtered, byAmount: false, descending: true)
            };

            OperationsGrid.ItemsSource = null;
            OperationsGrid.ItemsSource = _displayedOperations;

            var metrics = _analyzer.CalculateMetrics(_displayedOperations, _database.Children);
            IncomeMetricText.Text = $"{metrics.TotalIncome:N2} BYN";
            ExpenseMetricText.Text = $"{metrics.TotalExpense:N2} BYN";
            ProfitMetricText.Text = $"{metrics.NetProfit:N2} BYN";
            RosMetricText.Text = $"{metrics.ReturnOnSales:N2} %";
            ChildrenMetricText.Text = $"{metrics.ActiveChildrenCount} чел.";
            BreakEvenMetricText.Text = $"{metrics.BreakEvenChildrenCount} детей";
        }

        private void SaveCurrent()
        {
            _dataService.SaveAll(_currentFilePath, _database);
            StatusText.Text = $"Статус: Изменения сохранены ({Path.GetFileName(_currentFilePath)}) | Записей в журнале: {_database.Operations.Count}";
        }

        private void ApplyFilter_Click(object sender, RoutedEventArgs e) => RefreshView();

        private void ResetFilter_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = string.Empty;
            FromDatePicker.SelectedDate = null;
            ToDatePicker.SelectedDate = null;
            SortCombo.SelectedIndex = 0;
            RefreshView();
        }

        private void AddIncome_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OperationDialog(isIncome: true, _database.Children, _database.Employees, _database.Operations);
            if (dlg.ShowDialog() == true && dlg.ResultOperation != null)
            {
                _database.Operations.Add(dlg.ResultOperation);
                SaveCurrent();
                RefreshView();
            }
        }

        private void AddExpense_Click(object sender, RoutedEventArgs e)
        {
            if (!_currentUser.CanEditFinance()) return;
            var dlg = new OperationDialog(isIncome: false, _database.Children, _database.Employees, _database.Operations);

            if (dlg.ShowDialog() == true && dlg.ResultOperation != null)
            {
                _database.Operations.Add(dlg.ResultOperation);
                SaveCurrent();
                RefreshView();
            }
        }

        private void EditOperation_Click(object sender, RoutedEventArgs e)
        {
            if (OperationsGrid.SelectedItem is not FinancialOperation selected)
            {
                MessageBox.Show("Выберите операцию в таблице для редактирования.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (selected is ExpenseOperation && !_currentUser.CanEditFinance())
            {
                MessageBox.Show("Редактирование расходных операций доступно только руководителю.", "Доступ ограничен", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dlg = new OperationDialog(selected, _database.Children, _database.Employees, _database.Operations);
            if (dlg.ShowDialog() == true)
            {
                SaveCurrent();
                RefreshView();
            }
        }

        private void DeleteOperation_Click(object sender, RoutedEventArgs e)
        {
            if (!_currentUser.CanEditFinance()) return;
            if (OperationsGrid.SelectedItem is not FinancialOperation selected)
            {
                MessageBox.Show("Выберите запись для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var confirm = MessageBox.Show("Вы действительно хотите удалить выбранную операцию?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm == MessageBoxResult.Yes)
            {
                _database.Operations.Remove(selected);
                SaveCurrent();
                RefreshView();
            }
        }

        private void Children_Click(object sender, RoutedEventArgs e)
        {
            var win = new ChildrenWindow(_database.Children);
            win.ShowDialog();
            SaveCurrent();
            RefreshView();
        }

        private void NewDb_Click(object sender, RoutedEventArgs e)
        {
            var confirm = MessageBox.Show("Создать новую пустую базу данных?", "Новая база", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm == MessageBoxResult.Yes)
            {
                _database = new CenterDatabase();
                SaveCurrent();
                RefreshView();
            }
        }

        private void OpenJson_Click(object sender, RoutedEventArgs e)
        {
            var ofd = new OpenFileDialog { Filter = "JSON файлы (*.json)|*.json" };
            if (ofd.ShowDialog() == true)
                LoadDatabase(ofd.FileName);
        }

        private void SaveJson_Click(object sender, RoutedEventArgs e) => SaveCurrent();

        private void SaveAsJson_Click(object sender, RoutedEventArgs e)
        {
            var sfd = new SaveFileDialog { Filter = "JSON файлы (*.json)|*.json", FileName = "finance_data.json" };
            if (sfd.ShowDialog() == true)
            {
                _currentFilePath = sfd.FileName;
                SaveCurrent();
            }
        }

        private void ExportCsv_Click(object sender, RoutedEventArgs e)
        {
            var sfd = new SaveFileDialog { Filter = "CSV файлы (*.csv)|*.csv", FileName = $"report_{DateTime.Today:yyyyMMdd}.csv" };
            if (sfd.ShowDialog() == true)
            {
                _dataService.ExportReportCsv(sfd.FileName, _displayedOperations);
                MessageBox.Show("Отчёт успешно экспортирован в CSV.", "Экспорт завершён", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        private void Users_Click(object sender, RoutedEventArgs e)
        {
            if (!_currentUser.CanEditFinance()) return;
            var win = new UsersWindow(_database.Users);
            win.ShowDialog();
            SaveCurrent();
        }
        private void Employees_Click(object sender, RoutedEventArgs e)
        {
            var win = new EmployeesWindow(_database.Employees);
            win.ShowDialog();
            SaveCurrent();
        }
        private void Exit_Click(object sender, RoutedEventArgs e) => Close();
    }
}
