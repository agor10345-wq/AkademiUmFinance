using System;
using System.Collections.Generic;
using System.Linq;
using AkademiUmFinance.Models;

namespace AkademiUmFinance.Services
{
    public class FinancialSummary
    {
        public decimal TotalIncome { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal NetProfit { get; set; }
        public decimal ReturnOnSales { get; set; }
        public int ActiveChildrenCount { get; set; }
        public int BreakEvenChildrenCount { get; set; }
    }

    public class FinanceAnalyzer
    {
        public int BreakEvenChildrenCount { get; private set; }

        public FinancialSummary CalculateMetrics(List<FinancialOperation> ops, List<Child> children)
        {
            decimal totalIncome = 0m;
            decimal totalExpense = 0m;
            decimal subscriptionIncomeSum = 0m;
            int activeSubs = 0;

            for (int i = 0; i < ops.Count; i++)
            {
                decimal signed = ops[i].GetSignedAmount();
                if (ops[i] is IncomeOperation inc)
                {
                    totalIncome += signed;
                    if (inc.IsSubscription)
                    {
                        activeSubs++;
                        subscriptionIncomeSum += signed;
                    }
                }
                else
                {
                    totalExpense += Math.Abs(signed);
                }
            }

            decimal netProfit = totalIncome - totalExpense;
            decimal ros = totalIncome > 0 ? Math.Round((netProfit / totalIncome) * 100m, 2) : 0m;

            // Средняя цена абонемента (по умолчанию 110 BYN, если абонементов в выборке нет)
            decimal avgSubPrice = activeSubs > 0 ? (subscriptionIncomeSum / activeSubs) : 110m;
            BreakEvenChildrenCount = (totalExpense > 0 && avgSubPrice > 0)
                ? (int)Math.Ceiling(totalExpense / avgSubPrice)
                : 0;

            return new FinancialSummary
            {
                TotalIncome = totalIncome,
                TotalExpense = totalExpense,
                NetProfit = netProfit,
                ReturnOnSales = ros,
                ActiveChildrenCount = children.Count,
                BreakEvenChildrenCount = BreakEvenChildrenCount
            };
        }

        public List<FinancialOperation> SearchOperations(
      List<FinancialOperation> ops, string query, DateTime? fromDate, DateTime? toDate)
        {
            var result = new List<FinancialOperation>();
            string q = (query ?? string.Empty).Trim().ToLowerInvariant();

            for (int i = 0; i < ops.Count; i++)
            {
                var op = ops[i];
                if (fromDate.HasValue && op.Date.Date < fromDate.Value.Date)
                    continue;
                if (toDate.HasValue && op.Date.Date > toDate.Value.Date)
                    continue;

                if (string.IsNullOrEmpty(q))
                {
                    result.Add(op);
                    continue;
                }

                string searchableText = $"{op.Description} {op.CounterpartyDisplay} {op.OperationTypeName} {op.PaymentMethodName} {op.GetReportLine()}".ToLowerInvariant();

                // Поддержка словоформ и синонимов для зарплаты
                bool salaryMatch = (q.Contains("заработ") || q.Contains("зарплат")) &&
                                   (searchableText.Contains("зарплат") || searchableText.Contains("фот"));

                if (searchableText.Contains(q) || salaryMatch)
                {
                    result.Add(op);
                }
            }
            return result;
        }


        public List<FinancialOperation> SortOperations(List<FinancialOperation> ops, bool byAmount, bool descending)
        {
            IEnumerable<FinancialOperation> sorted = byAmount
                ? (descending ? ops.OrderByDescending(o => o.Amount) : ops.OrderBy(o => o.Amount))
                : (descending ? ops.OrderByDescending(o => o.Date) : ops.OrderBy(o => o.Date));

            return sorted.ToList();
        }
    }
}
