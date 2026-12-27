using Infrastructure.Repositories.Accrual.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Accrual
{
    /// <inheritdoc cref="IAccrualRepository"/>
    class AccrualRepository : IAccrualRepository
    {
        /// <inheritdoc cref="DatabaseContext"/>
        private readonly DatabaseContext _context;

        public AccrualRepository(DatabaseContext context)
        {
            _context = context;
        }

        /// <inheritdoc/>
        public async Task<decimal> GetApartmentCostAsync(
            int accountId, 
            DateOnly start, 
            DateOnly end,
            CancellationToken clt = default)
        {
            return await _context.Database
                .SqlQuery<decimal>($@"
            SELECT testrsch.get_utility_cost_for_apartment(
                {accountId},
                {start}::date,
                {end}::date
            ) AS ""Value""")
                .SingleAsync(clt);
        }

        /// <inheritdoc/>
        public async Task<decimal> GetHouseCostAsync(
            int houseId, 
            DateOnly start,
            DateOnly end, 
            CancellationToken clt = default)
        {
            return await _context.Database
                .SqlQuery<decimal>($@"
            SELECT testrsch.get_account_cost_for_house(
                {houseId},
                {start}::date,
                {end}::date
            ) AS ""Value""")
                .SingleAsync(clt);
        }
    }
}
