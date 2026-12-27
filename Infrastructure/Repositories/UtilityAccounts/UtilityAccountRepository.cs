using Domain.Entites;
using Infrastructure.Repositories.UtilityAccounts.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.UtilityAccounts
{
    /// <inheritdoc cref="IUtilityAccountRepository"/>
    class UtilityAccountRepository : IUtilityAccountRepository
    {
        /// <inheritdoc cref="DatabaseContext"/>
        private readonly DatabaseContext _context;

        public UtilityAccountRepository(DatabaseContext context)
        {
            _context = context;
        }

        /// <inheritdoc/>
        public async Task<UtilityAccount?> GetUtilityAccountHouseByIdAsync(
            int id, 
            CancellationToken clt = default)
        {
            return await _context.UtilityAccounts
                .Include(ua => ua.Tariff)
                .FirstOrDefaultAsync(ua => ua.HouseAccountId == null && ua.UtilityAccountTypeId == 0 && ua.Id == id, clt);
        }

        /// <inheritdoc/>
        public async Task<UtilityAccount?> GetUtilityAccountByIdAsync(
            Guid id,
            CancellationToken clt = default)
        {
            return await _context.UtilityAccounts
                .Include(ua => ua.Tariff)
                .FirstOrDefaultAsync(ua => ua.UniqueUtilityAccountNumber == id, clt);
        }

        /// <inheritdoc/>
        public async Task<List<int>> GetApartmentAccountIdsAsync(
            int houseId,
            int utilityAccountTypeId,
            CancellationToken clt = default)
        {
            return await _context.UtilityAccounts
                .Where(a => a.HouseAccountId == houseId
                         && a.UtilityAccountTypeId == utilityAccountTypeId)
                .Select(a => a.Id)
                .ToListAsync(clt);
        }
    }
}
