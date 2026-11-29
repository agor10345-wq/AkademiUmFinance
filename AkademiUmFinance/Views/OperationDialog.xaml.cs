using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using AkademiUmFinance.Models;

namespace AkademiUmFinance.Views
{
    public partial class OperationDialog : Window
    {
        private readonly bool _isIncome;
        private readonly FinancialOperation? _editingOp;
        private readonly List<Employee> _employees;
        private readonly List<FinancialOperation> _allOperations;
        private bool _isUpdatingText;

        private readonly List<string> _directions = new()
        {
            "Подготовка к школе",
            "Раннее развитие",
            "Логопед",
            "Английский для малышей",
            "Ментальная арифметика",
            "Творческая мастерская"
        };

        private readonly Dictionary<PaymentType, string> _paymentDescriptions = new()
        {
            { PaymentType.ERIP, "ERIP (Система «Расчёт» / ЕРИП)" },
            { PaymentType.Terminal, "Terminal (Банковский терминал)" },
            { PaymentType.Cash, "Cash (Наличный расчёт)" },
            { PaymentType.BankTransfer, "BankTransfer (Безналичный перевод)" }
        };

        private readonly Dictionary<ExpenseCategory, string> _categoryDescriptions = new()
        {
            { ExpenseCategory.Rent, "Rent (Аренда помещения)" },
            { ExpenseCategory.Salaries, "Salaries (ФОТ педагогов)" },
            { ExpenseCategory.Utilities, "Utilities (Коммунальные услуги и связь)" },
            { ExpenseCategory.Materials, "Materials (Пособия и расходные материалы)" },
            { ExpenseCategory.Taxes, "Taxes (Налоги и взносы в ФСЗН)" },
            { ExpenseCategory.Marketing, "Marketing (Реклама и продвижение)" }
        };

        public FinancialOperation? ResultOperation { get; private set; }

        public OperationDialog(bool isIncome, List<Child> children,
            List<Employee>? employees = null, List<FinancialOperation>? allOperations = null)
        {
            InitializeComponent();
            _isIncome = isIncome;
            _employees = employees ?? new List<Employee>();
            _allOperations = allOperations ?? new List<FinancialOperation>();

            InitControls(children);
            DateBox.SelectedDate = DateTime.Today;
            HeaderText.Text = _isIncome ? "Добавление доходной операции" : "Добавление расходной операции";

            if (!_isIncome)
            {
                DocNumberBox.Text = GenerateNextDocNumber();
                ApplyExpenseTemplate(ExpenseCategory.Rent);
            }

            Loaded += (s, e) =>
            {
                AmountBox.Focus();
                AmountBox.SelectAll();
            };
        }

        public OperationDialog(FinancialOperation existing, List<Child> children,
            List<Employee>? employees = null, List<FinancialOperation>? allOperations = null)
        {
            InitializeComponent();
            _editingOp = existing;
            _isIncome = existing is IncomeOperation;
            _employees = employees ?? new List<Employee>();
            _allOperations = allOperations ?? new List<FinancialOperation>();

            InitControls(children);

            HeaderText.Text = "Редактирование операции";
            DateBox.SelectedDate = existing.Date;
            AmountBox.Text = existing.Amount.ToString("0.00", CultureInfo.CurrentCulture);
            PaymentCombo.SelectedValue = existing.PaymentMethod;
            DescriptionBox.Text = existing.Description;

            if (existing is IncomeOperation inc)
            {
                ChildCombo.SelectedItem = children.FirstOrDefault(c => c.Id == inc.ChildId);
                _isUpdatingText = true;
                DirectionBox.Text = inc.Direction;
                _isUpdatingText = false;
                SubscriptionCheck.IsChecked = inc.IsSubscription;
            }
            else if (existing is ExpenseOperation exp)
            {
                CategoryCombo.SelectedValue = exp.Category;
                CounterpartyBox.Text = exp.Counterparty;
                DocNumberBox.Text = exp.DocumentNumber;
                EmployeeSelectPanel.Visibility = exp.Category == ExpenseCategory.Salaries
                    ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private void InitControls(List<Child> children)
        {
            PaymentCombo.ItemsSource = _paymentDescriptions;
            PaymentCombo.SelectedIndex = 0;

            if (_isIncome)
            {
                IncomePanel.Visibility = Visibility.Visible;
                ExpensePanel.Visibility = Visibility.Collapsed;
                QuickAmountPanel.Visibility = Visibility.Visible;

                DirectionBox.ItemsSource = _directions;
                _isUpdatingText = true;
                DirectionBox.Text = "Подготовка к школе";
                _isUpdatingText = false;

                ChildCombo.ItemsSource = children;
                ChildCombo.SelectionChanged += (s, e) =>
                {
                    if (ChildCombo.SelectedItem is Child selectedChild && !string.IsNullOrWhiteSpace(selectedChild.ActiveDirection))
                    {
                        _isUpdatingText = true;
                        DirectionBox.Text = selectedChild.ActiveDirection;
                        _isUpdatingText = false;
                    }
                };
                if (children.Count > 0) ChildCombo.SelectedIndex = 0;
            }
            else
            {
                PaymentCombo.SelectionChanged += (s, e) =>
                {
                    if (_editingOp == null && !_isIncome)
                        DocNumberBox.Text = GenerateNextDocNumber();
                };

                IncomePanel.Visibility = Visibility.Collapsed;
                ExpensePanel.Visibility = Visibility.Visible;
                QuickAmountPanel.Visibility = Visibility.Collapsed;

                // Заполняем историю уникальных контрагентов из журнала
                var knownCounterparties = _allOperations
                    .OfType<ExpenseOperation>()
                    .Select(o => o.Counterparty)
                    .Where(c => !string.IsNullOrWhiteSpace(c))
                    .Distinct()
                    .OrderBy(c => c)
                    .ToList();
                CounterpartyBox.ItemsSource = knownCounterparties;

                EmployeeCombo.ItemsSource = _employees;
                EmployeeCombo.SelectionChanged += (s, e) =>
                {
                    if (EmployeeCombo.SelectedItem is Employee emp)
                    {
                        CounterpartyBox.Text = emp.FullName;
                        AmountBox.Text = emp.BaseSalary.ToString("0.00", CultureInfo.CurrentCulture);
                        DescriptionBox.Text = $"Выплата заработной платы ({emp.Position})";
                    }
                };

                CategoryCombo.ItemsSource = _categoryDescriptions;
                CategoryCombo.SelectionChanged += CategoryCombo_SelectionChanged;
                CategoryCombo.SelectedIndex = 0;
            }
        }

        private string GenerateNextDocNumber()
        {
            int maxNum = 100;
            foreach (var op in _allOperations.OfType<ExpenseOperation>())
            {
                string digits = new string(op.DocumentNumber.Where(char.IsDigit).ToArray());
                if (int.TryParse(digits, out int num) && num > maxNum)
                    maxNum = num;
            }

            string prefix = PaymentCombo.SelectedValue is PaymentType pt &&
                            (pt == PaymentType.Cash || pt == PaymentType.Terminal)
                ? "ЧК"
                : "ПП";

            return $"{prefix}-{maxNum + 1}";
        }
        private void CategoryCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_editingOp != null || CategoryCombo.SelectedValue is not ExpenseCategory cat)
                return;

            ApplyExpenseTemplate(cat);
        }


        private void ApplyExpenseTemplate(ExpenseCategory cat)
        {
            bool isSalary = cat == ExpenseCategory.Salaries;
            EmployeeSelectPanel.Visibility = isSalary ? Visibility.Visible : Visibility.Collapsed;
            PaymentCombo.SelectedValue = PaymentType.BankTransfer;

            switch (cat)
            {
                case ExpenseCategory.Rent:
                    CounterpartyBox.Text = "ООО «ПинскИнвест»";
                    DescriptionBox.Text = "Аренда помещения (ул. Гоголя, 36)";
                    AmountBox.Text = "1440.00";
                    break;

                case ExpenseCategory.Utilities:
                    CounterpartyBox.Text = "КУПП «ЖКХ г. Пинска»";
                    DescriptionBox.Text = "Коммунальные услуги, электроэнергия и интернет";
                    AmountBox.Text = "140.00";
                    break;

                case ExpenseCategory.Taxes:
                    CounterpartyBox.Text = "ИМНС по г. Пинску / ФСЗН";
                    DescriptionBox.Text = "Уплата налога при УСН и взносов в ФСЗН";
                    AmountBox.Text = "320.00";
                    break;

                case ExpenseCategory.Salaries:
                    CounterpartyBox.Text = string.Empty;
                    AmountBox.Text = string.Empty;
                    DescriptionBox.Text = "Выплата заработной платы";
                    if (_employees.Count > 0 && EmployeeCombo.SelectedIndex < 0)
                        EmployeeCombo.SelectedIndex = 0;
                    break;

                case ExpenseCategory.Materials:
                    CounterpartyBox.Text = "ОДО «БелКнига»";
                    DescriptionBox.Text = "Закупка учебных пособий и расходных материалов";
                    AmountBox.Text = string.Empty;
                    break;

                case ExpenseCategory.Marketing:
                    CounterpartyBox.Text = "ИП Жук Д.С.";
                    DescriptionBox.Text = "Таргетированная реклама и продвижение в соцсетях";
                    AmountBox.Text = "90.00";
                    break;
            }
        }

        private void QuickAmount_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string amountStr)
            {
                AmountBox.Text = amountStr;
                SubscriptionCheck.IsChecked = amountStr != "25.00";
                if (string.IsNullOrWhiteSpace(DescriptionBox.Text))
                {
                    DescriptionBox.Text = amountStr == "25.00"
? "Оплата разового занятия"
: "Оплата месячного абонемента";
                }
            }
        }
        private void DirectionBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isUpdatingText) return;
            string query = DirectionBox.Text.Trim();
            var filtered = string.IsNullOrEmpty(query)
            ? _directions
            : _directions.Where(d => d.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
            DirectionBox.ItemsSource = filtered;
            if (DirectionBox.IsKeyboardFocusWithin && filtered.Count > 0)
            {
                DirectionBox.IsDropDownOpen = true;
            }
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!DateBox.SelectedDate.HasValue)
                    throw new ArgumentException("Укажите дату операции.");
                string rawAmount = AmountBox.Text.Replace(',', '.');
                if (!decimal.TryParse(rawAmount, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal amount))
                    throw new ArgumentException("Введите корректную числовую сумму.");
                var method = (PaymentType)PaymentCombo.SelectedValue;
                string desc = DescriptionBox.Text;
                if (_isIncome)
                {
                    if (ChildCombo.SelectedItem is not Child child)
                        throw new ArgumentException("Сначала добавьте воспитанника в справочник.");
                    if (_editingOp is IncomeOperation inc)
                    {
                        inc.Date = DateBox.SelectedDate.Value;
                        inc.Amount = amount;
                        inc.PaymentMethod = method;
                        inc.Description = desc;
                        inc.ChildId = child.Id;
                        inc.ChildFullName = child.FullName;
                        inc.Direction = DirectionBox.Text;
                        inc.IsSubscription = SubscriptionCheck.IsChecked == true;
                        ResultOperation = inc;
                    }
                    else
                    {
                        ResultOperation = new IncomeOperation(
                        DateBox.SelectedDate.Value, amount, desc, method,
                        child.Id, child.FullName, DirectionBox.Text, SubscriptionCheck.IsChecked == true);
                    }
                }
                else
                {
                    var category = (ExpenseCategory)CategoryCombo.SelectedValue;
                    if (_editingOp is ExpenseOperation exp)
                    {
                        exp.Date = DateBox.SelectedDate.Value;
                        exp.Amount = amount;
                        exp.PaymentMethod = method;
                        exp.Description = desc;
                        exp.Category = category;
                        exp.Counterparty = CounterpartyBox.Text;
                        exp.DocumentNumber = DocNumberBox.Text;
                        ResultOperation = exp;
                    }
                    else
                    {
                        ResultOperation = new ExpenseOperation(
                        DateBox.SelectedDate.Value, amount, desc, method,
                        category, CounterpartyBox.Text, DocNumberBox.Text);
                    }
                }
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}