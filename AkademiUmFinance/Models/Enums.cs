namespace AkademiUmFinance.Models
{
    public enum PaymentType
    {
        ERIP,         // Система «Расчёт» (ЕРИП)
        Terminal,     // Банковский терминал
        Cash,         // Наличный расчёт
        BankTransfer  // Безналичный перевод
    }

    public enum ExpenseCategory
    {
        Rent,       // Аренда помещения (ул. Гоголя, 36)
        Salaries,   // ФОТ педагогов
        Utilities,  // Коммунальные услуги и связь
        Materials,  // Пособия и расходные материалы
        Taxes,      // Налоги и взносы в ФСЗН
        Marketing   // Реклама и продвижение
    }

    public enum UserRole
    {
        Director,      // Руководитель (полный доступ)
        Administrator  // Администратор (ограниченный доступ)
    }
}