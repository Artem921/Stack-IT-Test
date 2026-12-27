namespace Domain.ValueObjects
{
    public readonly record struct Date
    {
        /// <summary>
        /// Год
        /// </summary>
        public int Year { get; }

        /// <summary>
        /// Месяц
        /// </summary>
        public int Month { get; }

        public Date(int year, int month)
        {
            if (year is < 2000 or > 2100)
            {
                throw new ArgumentOutOfRangeException("Значение года не соответствует диапазону 2000-2100");
            }
                
            if (month is < 2 or > 10)
            {
                throw new ArgumentOutOfRangeException("Значение не соответствует диапазону месяцев 2-10");
            }
            Year = year;
            Month = month;
        }

        public static Date FromDate(DateOnly date) => new(date.Year, date.Month);

        public override string ToString() => $"{Year:D4}-{Month:D2}";
    }
}
