using Application.DTOs;
using Application.Services.UtilityAccounts.Interfaces;
using AutoMapper;
using Infrastructure.Repositories.UtilityAccounts.Interfaces;

namespace Application.Services.UtilityAccounts
{
    /// <inheritdoc cref="IUtilityAccountService"/>
    class UtilityAccountService : IUtilityAccountService
    {
        /// <inheritdoc cref="IUtilityAccountRepository"/>
        private readonly IUtilityAccountRepository _utilityAccountRepository;

        /// <summary>
        /// Маппер в виде <see cref="IMapper"/>
        /// </summary>
        private readonly IMapper _mapper;

        public UtilityAccountService(IUtilityAccountRepository utilityAccountRepository, IMapper mapper)
        {
            _utilityAccountRepository = utilityAccountRepository;
            _mapper = mapper;
        }

        /// <inheritdoc/>
        public async Task<List<int>> GetApartmentAccountIdsAsync(
            int houseId,
            int utilityAccountTypeId,
            CancellationToken clt = default)
        {
            return await _utilityAccountRepository.GetApartmentAccountIdsAsync(houseId, utilityAccountTypeId, clt);
        }

        /// <inheritdoc/>
        public async Task<UtilityAccountDto?> GetUtilityAccountHouseByIdAsync(
            int id, 
            CancellationToken clt = default)
        {
            var utilityAccount = await _utilityAccountRepository.GetUtilityAccountHouseByIdAsync(id, clt);
            return _mapper.Map<UtilityAccountDto>(utilityAccount);
        }

        /// <inheritdoc/>
        public async Task<UtilityAccountDto?> GetUtilityAccountByIdAsync(
            Guid id,
            CancellationToken clt = default)
        {
            var utilityAccount = await _utilityAccountRepository.GetUtilityAccountByIdAsync(id, clt);
            return _mapper.Map<UtilityAccountDto>(utilityAccount);
        }
    }
}
