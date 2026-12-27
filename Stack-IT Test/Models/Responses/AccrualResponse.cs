namespace Stack_IT_Test.Models.Responses
{
    /// <summary>
    /// Результат расчёта начислений по лицевому счёту.
    /// </summary>
    /// <param name="UtilityAccountId">Идентификатор лицевого счёта (GUID).</param>
    /// <param name="Address">Адрес объекта (может отсутствовать).</param>
    /// <param name="Amount">Сумма начислений.</param>
    public sealed record AccrualResponse(
        string UtilityAccountId,
        string? Address,
        decimal Amount);
}
