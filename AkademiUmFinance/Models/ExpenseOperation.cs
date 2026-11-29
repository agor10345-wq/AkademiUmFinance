using System;
using System.Text.Json.Serialization;

namespace AkademiUmFinance.Models
{
    public class ExpenseOperation : FinancialOperation
    {
        private ExpenseCategory _category;
        private string _counterparty = string.Empty;
        private string _documentNumber = string.Empty;

        public ExpenseCategory Category
        {
            get => _category;
            set => _category = value;
        }

        public string Counterparty
        {
            get => _counterparty;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Необходимо указать получателя платежа.");
                _counterparty = value.Trim();
            }
        }

        public string DocumentNumber
        {
            get => _documentNumber;
            set => _documentNumber = value?.Trim() ?? string.Empty;
        }

        public ExpenseOperation() : base() { }

        public ExpenseOperation(DateTime date, decimal amount, string description, PaymentType method,
            ExpenseCategory category, string counterparty, string documentNumber)
            : base(date, amount, description, method)
        {
            Category = category;
            Counterparty = counterparty;
            DocumentNumber = documentNumber;
        }

        public override decimal GetSignedAmount() => -Amount;

        public override string GetReportLine()
        {
            return $"{Date:dd.MM.yyyy};Расход;{Counterparty} ({CategoryName});Док. №{DocumentNumber};{PaymentMethodName};{GetSignedAmount():0.00}";
        }

        [JsonIgnore]
        public string CategoryName => Category switch
        {
            ExpenseCategory.Rent => "Аренда",
            ExpenseCategory.Salaries => "ФОТ педагогов",
            ExpenseCategory.Utilities => "Коммунальные",
            ExpenseCategory.Materials => "Материалы",
            ExpenseCategory.Taxes => "Налоги/ФСЗН",
            ExpenseCategory.Marketing => "Реклама",
            _ => Category.ToString()
        };

        [JsonIgnore]
        public override string CounterpartyDisplay => $"{Counterparty} — {Description}";
    }
}
