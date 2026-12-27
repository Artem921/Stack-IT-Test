namespace Infrastructure.Repositories.UtilityReadings.Interfaces
{
    /// <summary>
    /// Репозиторй работы с показаниями приборов учёта 
    /// </summary>
    interface IUtilityReadingRepository
    {
        /// <summary>
        /// Получает показания прибора учёта квартиры за указанный месяц и год
        /// </summary>
        /// <param name="utilityAccountId">Идентификатор лицевого счёта</param>
        /// <param name="month">Месяц, за который запрашиваются показания</param>
        /// <param name="year">Год, за который запрашиваются показания.</param>
        /// <param name="clt"><inheritdoc cref="CancellationToken" /></param>
        Task<decimal> GetReadingValueForApartmentAsync(
            int utilityAccountId,
            int month,
            int year,
            CancellationToken clt = default);

        /// <summary>
        /// Получает показания прибора учёта дома за указанный месяц и год
        /// </summary>
        /// <param name="utilityAccountHouseId">Идентификатор лицевого счёта дома.</param>
        /// <param name="month">Месяц, за который запрашиваются показания.</param>
        /// <param name="year">Год, за который запрашиваются показания.</param>
        /// <param name="clt"><inheritdoc cref="CancellationToken" /></param>
        Task<decimal> GetReadingValueForHouseAsync(
            int utilityAccountHouseId,
            int month,
            int year,
            CancellationToken clt = default);

        /// <summary>
        /// Получает показания приборов учёта по указанным лицевым счетам за период.
        /// </summary>
        /// <param name="accountIds">Идентификаторы лицевых счетов.</param>
        /// <param name="period">Расчётный период (год и месяц).</param>
        /// <param name="clt"><inheritdoc cref="CancellationToken" path="/summary"/></param>
        Task<Dictionary<int, decimal>> GetReadingsAsync(
            List<int> accountIds,
            int month,
            int year,
            CancellationToken clt = default);
    }
}
