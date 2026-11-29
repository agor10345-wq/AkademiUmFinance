using System;
using System.Collections.Generic;
using System.Windows;
using AkademiUmFinance.Models;

namespace AkademiUmFinance.Views
{
    public partial class ChildrenWindow : Window
    {
        private readonly List<Child> _children;



        private void Add_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(AgeBox.Text, out int age))
                    throw new ArgumentException("Возраст должен быть целым числом.");

                var child = new Child(NameBox.Text, age, PhoneBox.Text, DirBox.Text);
                _children.Add(child);

                ChildrenGrid.ItemsSource = null;
                ChildrenGrid.ItemsSource = _children;
                NameBox.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private readonly List<string> _directions = new()
{
    "Раннее развитие",
    "Подготовка к школе",
    "Логопед",
    "Английский для малышей",
    "Ментальная арифметика",
    "Творческая мастерская"
};

        public ChildrenWindow(List<Child> children)
        {
            InitializeComponent();
            _children = children;
            ChildrenGrid.ItemsSource = _children;

            DirBox.ItemsSource = _directions;
            DirBox.Text = "Раннее развитие";
        }

        private void DirBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            string query = DirBox.Text.Trim();
            var filtered = string.IsNullOrEmpty(query)
                ? _directions
                : _directions.Where(d => d.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

            DirBox.ItemsSource = filtered;
            if (DirBox.IsKeyboardFocusWithin && filtered.Count > 0)
            {
                DirBox.IsDropDownOpen = true;
            }
        }


        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (ChildrenGrid.SelectedItem is Child selected)
            {
                if (MessageBox.Show($"Удалить карточку «{selected.FullName}»?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    _children.Remove(selected);
                    ChildrenGrid.ItemsSource = null;
                    ChildrenGrid.ItemsSource = _children;
                }
            }
        }
    }
}
