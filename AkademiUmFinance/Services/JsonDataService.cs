using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using AkademiUmFinance.Models;

namespace AkademiUmFinance.Services
{
    public class JsonDataService
    {
        private readonly string _defaultPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "finance_data.json");
        private readonly JsonSerializerOptions _options = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            Converters = { new JsonStringEnumConverter() }
        };

        public string DefaultPath => _defaultPath;
        public void EnsureDefaultUsers(CenterDatabase db)
        {
            if (db.Users == null || db.Users.Count == 0)
            {
                db.Users = new List<AppUser>
        {
            new AppUser { Login = "director", PasswordHash = "1234", FullName = "Гордей Я.С.", Role = UserRole.Director },
            new AppUser { Login = "admin", PasswordHash = "1234", FullName = "Бухта М.В.", Role = UserRole.Administrator }
        };
            }
        }

        public void SaveAll(string path, CenterDatabase data)
        {
            string targetPath = string.IsNullOrWhiteSpace(path) ? _defaultPath : path;
            string tempPath = targetPath + ".tmp";
            string json = JsonSerializer.Serialize(data, _options);
            File.WriteAllText(tempPath, json, Encoding.UTF8);
            File.Move(tempPath, targetPath, true);
        }

        public CenterDatabase LoadAll(string path)
        {
            string targetPath = string.IsNullOrWhiteSpace(path) ? _defaultPath : path;
            if (!File.Exists(targetPath))
                return CreateSeedDatabase();

            string json = File.ReadAllText(targetPath, Encoding.UTF8);
            var db = JsonSerializer.Deserialize<CenterDatabase>(json, _options);
            if (db == null)
                throw new InvalidDataException("Файл данных повреждён или имеет неверный формат JSON.");
            EnsureDefaultUsers(db);
            return db;
        }

        public void ExportReportCsv(string path, List<FinancialOperation> ops)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Дата;Тип;Контрагент / Воспитанник;Детали / Документ;Способ оплаты;Сумма (BYN)");
            foreach (var op in ops)
            {
                sb.AppendLine(op.GetReportLine());
            }
            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        }
        public void EnsureDefaultEmployees(CenterDatabase db)
        {
            if (db.Employees == null || db.Employees.Count == 0)
            {
                db.Employees = new List<Employee>
        {
            new Employee("Гордей Я.С.", "Руководитель центра", "+375 (29) 600-11-22", 1400m),
            new Employee("Савчук А.И.", "Администратор", "+375 (33) 510-22-33", 850m),
            new Employee("Мельник О.В.", "Педагог (подготовка к школе)", "+375 (29) 712-34-56", 950m),
            new Employee("Кравчук Т.Н.", "Учитель-логопед", "+375 (44) 823-45-67", 1050m),
            new Employee("Борисова И.А.", "Педагог раннего развития", "+375 (25) 934-56-78", 900m)
        };
            }
        }

        public CenterDatabase CreateSeedDatabase()
        {
            var c1 = new Child("Иванов Артём", 6, "+375 (29) 612-34-56", "Подготовка к школе");
            var c2 = new Child("Петрова Мария", 4, "+375 (33) 345-67-89", "Раннее развитие");
            var c3 = new Child("Сидоров Кирилл", 5, "+375 (44) 789-01-23", "Логопед");

            var db = new CenterDatabase
            {
                Children = new List<Child> { c1, c2, c3 },
                Operations = new List<FinancialOperation>
                {
                    new IncomeOperation(new DateTime(2026, 10, 3), 115m, "Оплата абонемента за октябрь", PaymentType.ERIP, c1.Id, c1.FullName, "Подготовка к школе", true),
                    new IncomeOperation(new DateTime(2026, 10, 5), 105m, "Оплата абонемента за октябрь", PaymentType.Terminal, c2.Id, c2.FullName, "Раннее развитие", true),
                    new ExpenseOperation(new DateTime(2026, 10, 10), 1440m, "Аренда помещения (ул. Гоголя, 36)", PaymentType.BankTransfer, ExpenseCategory.Rent, "ООО «ПинскИнвест»", "ПП-104"),
                    new IncomeOperation(new DateTime(2026, 10, 15), 25m, "Индивидуальное занятие", PaymentType.Cash, c3.Id, c3.FullName, "Логопед", false),
                    new ExpenseOperation(new DateTime(2026, 10, 25), 1580m, "ФОТ педагогов (аванс)", PaymentType.BankTransfer, ExpenseCategory.Salaries, "Ведомость №10", "В-10")
                }
            };
            EnsureDefaultUsers(db);
            return db;
        }
    }
}
