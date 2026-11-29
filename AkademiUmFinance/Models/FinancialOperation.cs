using System;
using System.Text.Json.Serialization;

namespace AkademiUmFinance.Models
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(IncomeOperation), "income")]
    [JsonDerivedType(typeof(ExpenseOperation), "expense")]
    public abstract class FinancialOperation
    {
        private Guid _id;
        private DateTime _date;
        private decimal _amount;
        private string _description = string.Empty;
        private PaymentType _paymentMethod;

        public Guid Id
        {
            get => _id;
            set => _id = value == Guid.Empty ? Guid.NewGuid() : value;
        }

        public DateTime Date
        {
            get => _date;
            set
            {
                if (value == default)
                    throw new ArgumentException("Дата операции не может быть пустой.");
                _date = value;
            }
        }

        public decimal Amount
        {
            get => _amount;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Сумма операции должна быть строго больше нуля.");
                _amount = value;
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Назначение платежа не может быть пустым.");
                _description = value.Trim();
            }
        }

        public PaymentType PaymentMethod
        {
            get => _paymentMethod;
            set => _paymentMethod = value;
        }

        protected FinancialOperation()
        {
            _id = Guid.NewGuid();
            _date = DateTime.Today;
        }

        protected FinancialOperation(DateTime date, decimal amount, string description, PaymentType method)
        {
            _id = Guid.NewGuid();
            Date = date;
            Amount = amount;
            Description = description;
            PaymentMethod = method;
        }

        public abstract decimal GetSignedAmount();
        public abstract string GetReportLine();

        // Вспомогательные свойства для привязки в DataGrid
        [JsonIgnore]
        public string OperationTypeName => this is IncomeOperation ? "Доход" : "Расход";

        [JsonIgnore]
        public string SignedAmountFormatted => $"{GetSignedAmount():+0.00;-0.00;0.00}";

        [JsonIgnore]
        public string PaymentMethodName => PaymentMethod switch
        {
            PaymentType.ERIP => "ЕРИП",
            PaymentType.Terminal => "Терминал",
            PaymentType.Cash => "Наличные",
            PaymentType.BankTransfer => "Безнал",
            _ => PaymentMethod.ToString()
        };

        [JsonIgnore]
        public abstract string CounterpartyDisplay { get; }
    }
}
