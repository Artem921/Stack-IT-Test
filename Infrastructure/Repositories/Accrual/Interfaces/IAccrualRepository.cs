namespace Infrastructure.Repositories.Accrual.Interfaces
{
    /// <summary>
    /// Репозиторий начислений.
    /// </summary>
    public interface IAccrualRepository
    {
        /// <summary>
        /// Получает стоимость начислений по лицевому счёту за указанный период.
        /// </summary>
        /// <param name="utilityAccountId">Идентификатор лицевого счёта.</param>
        /// <param name="start">Дата начала периода.</param>
        /// <param name="end">Дата окончания периода.</param>
        /// <param name="clt"><inheritdoc cref="CancellationToken" path="/summary"/></param>
        Task<decimal> GetApartmentCostAsync(
            int utilityAccountId,
            DateOnly start,
            DateOnly end,
            CancellationToken clt = default);

        /// <summary>
        /// Получает стоимость начислений по дому (Смкд) за указанный период.
        /// </summary>
        /// <param name="houseId">Идентификатор дома.</param>
        /// <param name="start">Дата начала периода.</param>
        /// <param name="end">Дата окончания периода.</param>
        /// <param name="clt"><inheritdoc cref="CancellationToken" path="/summary"/></param>
        Task<decimal> GetHouseCostAsync(
            int houseId,
            DateOnly start,
            DateOnly end,
            CancellationToken clt = default);
    }
}
