namespace Stack_IT_Test.Models.Requests
{
    /// <summary>
    /// Параметры запроса расчёта начислений.
    /// </summary>
    /// <param name="UtilityAccountId">Идентификатор лицевого счёта (GUID).</param>
    /// <param name="StartDate">Дата начала периода расчёта.</param>
    /// <param name="EndDate">Дата окончания периода расчёта.</param>
    public sealed record AccrualRequest(
        string UtilityAccountId,
        MonthYear StartDate,
        MonthYear EndDate);

    /// <summary>
    /// Месяц и год
    /// </summary>
    public sealed record MonthYear
    {
        public int Month { get; init; }
        public int Year { get; init; }

        public MonthYear() { }                
        public MonthYear(int month, int year)  
        {
            Month = month;
            Year = year;
        }
    }
}
