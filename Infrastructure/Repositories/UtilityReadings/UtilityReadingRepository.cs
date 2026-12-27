using Infrastructure.Repositories.UtilityReadings.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.UtilityReadings
{
    /// <inheritdoc cref="IUtilityReadingRepository"/>
    class UtilityReadingRepository : IUtilityReadingRepository
    {
        /// <inheritdoc cref="DatabaseContext"/>
        private readonly DatabaseContext _context;

        public UtilityReadingRepository(DatabaseContext context)
        {
            _context = context;
        }

        /// <inheritdoc/>
        public async Task<decimal> GetReadingValueForApartmentAsync(
            int utilityAccountId,
            int month,
            int year, 
            CancellationToken clt = default)
        {
            return await _context.UtilityReadings
            .Where(r => r.UtilityAccountId == utilityAccountId
                     && r.Date.Year == year
                     && r.Date.Month == month)
            .Select(r => r.ReadingValue)
            .FirstAsync();
        }

        /// <inheritdoc/>
        public async Task<Dictionary<int, decimal>> GetReadingsAsync(
            List<int> accountIds,
            int month,
            int year,
            CancellationToken clt = default)
        {
            return await _context.UtilityReadings
                .Where(r => accountIds.Contains(r.UtilityAccountId) && r.Date.Year == year && r.Date.Month == month)
                .ToDictionaryAsync(r => r.UtilityAccountId, r => r.ReadingValue, clt);
        }

        /// <inheritdoc/>
        public async Task<decimal> GetReadingValueForHouseAsync(
            int utilityAccountHouseId, 
            int month, 
            int year,
            CancellationToken clt = default)
        {
            return await _context.UtilityReadings
                .Include(r => r.UtilityAccount)
                .Where(r => r.UtilityAccountId== utilityAccountHouseId
                         && r.Date.Year == year
                         && r.Date.Month == month)
                .Select(r => r.ReadingValue)
                .SumAsync();
        }
    }
}
