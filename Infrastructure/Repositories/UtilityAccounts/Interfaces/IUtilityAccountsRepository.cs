using Domain.Entites;

namespace Infrastructure.Repositories.UtilityAccounts.Interfaces
{
    /// <summary>
    /// Сервис работы с лицевыми счетами
    /// </summary>
    interface IUtilityAccountRepository
    {
        /// <summary>
        /// Получает лицевой счёт по его идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор лицевого счёта.</param>
        /// <param name="clt"><inheritdoc cref="CancellationToken" /></param>
        Task<UtilityAccount?> GetUtilityAccountByIdAsync(
            Guid id,
            CancellationToken clt = default);

        /// <summary>
        /// Получает лицевой счёт по идентификатору дома.
        /// </summary>
        /// <param name="id">Идентификатор дома.</param>
        /// <param name="clt"><inheritdoc cref="CancellationToken" /></param>
        Task<UtilityAccount?> GetUtilityAccountHouseByIdAsync(
            int id,
            CancellationToken clt = default);

        /// <summary>
        /// Получает идентификаторы лицевых счетов квартир дома указанного типа.
        /// </summary>
        /// <param name="houseId">Идентификатор дома.</param>
        /// <param name="utilityAccountTypeId">Идентификатор типа лицевого счёта (например, 1 — квартира).</param>
        /// <param name="clt"><inheritdoc cref="CancellationToken" path="/summary"/></param>
        Task<List<int>> GetApartmentAccountIdsAsync(
            int houseId,
            int utilityAccountTypeId,
            CancellationToken clt = default);
    }
}
