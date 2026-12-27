using Application.Services.UtilityReadings.Interfaces;
using Infrastructure.Repositories.UtilityReadings.Interfaces;

namespace Application.Services.UtilityReadings
{
    /// <summary>
    /// Сервис работы с показаниями приборов учёта 
    /// </summary>
    class UtilityReadingService : IUtilityReadingService
    {
        /// <inheritdoc cref="IUtilityReadingRepository"/>
        private readonly IUtilityReadingRepository _utilityReadingRepository;

        public UtilityReadingService(IUtilityReadingRepository utilityReadingRepository)
        {
            _utilityReadingRepository = utilityReadingRepository;
        }

        /// <inheritdoc/>
        public async Task<Dictionary<int, decimal>> GetReadingsAsync(
            List<int> accountIds, 
            int month,
            int year,
            CancellationToken clt = default)
        {
            return await _utilityReadingRepository.GetReadingsAsync(accountIds, month, year, clt);
        }

        /// <inheritdoc/>
        public async Task<decimal> GetReadingValueForApartmentAsync(
            int utilityAccountId, 
            int month, 
            int year,
            CancellationToken clt = default)
        {
            return await _utilityReadingRepository.GetReadingValueForApartmentAsync(utilityAccountId, month, year, clt);
        }

        /// <inheritdoc/>
        public async Task<decimal> GetReadingValueForHouseAsync(
            int utilityAccountHouseId,
            int month,
            int year,
            CancellationToken clt = default)
        {
            return await _utilityReadingRepository.GetReadingValueForHouseAsync(utilityAccountHouseId, month, year, clt);
        }
    }
}
