using System;
using System.Text.Json.Serialization;

namespace AkademiUmFinance.Models
{
    public class IncomeOperation : FinancialOperation
    {
        private Guid _childId;
        private string _childFullName = string.Empty;
        private string _direction = string.Empty;
        private bool _isSubscription;

        public Guid ChildId
        {
            get => _childId;
            set => _childId = value;
        }

        public string ChildFullName
        {
            get => _childFullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Необходимо указать ФИО воспитанника.");
                _childFullName = value.Trim();
            }
        }

        public string Direction
        {
            get => _direction;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Необходимо указать направление обучения.");
                _direction = value.Trim();
            }
        }

        public bool IsSubscription
        {
            get => _isSubscription;
            set => _isSubscription = value;
        }

        public IncomeOperation() : base() { }

        public IncomeOperation(DateTime date, decimal amount, string description, PaymentType method,
            Guid childId, string childFullName, string direction, bool isSubscription)
            : base(date, amount, description, method)
        {
            ChildId = childId;
            ChildFullName = childFullName;
            Direction = direction;
            IsSubscription = isSubscription;
        }

        public override decimal GetSignedAmount() => Amount;

        public override string GetReportLine()
        {
            string kind = IsSubscription ? "Абонемент" : "Разовое";
            return $"{Date:dd.MM.yyyy};Доход;{ChildFullName} ({Direction});{kind};{PaymentMethodName};{GetSignedAmount():0.00}";
        }

        [JsonIgnore]
        public override string CounterpartyDisplay => $"{ChildFullName} ({Direction})";
    }
}
