using Application.Services.Calculations.Interfaces;
using Application.Services.UtilityAccounts.Interfaces;
using Application.Services.UtilityReadings.Interfaces;
using Domain.ValueObjects;
using Infrastructure.Repositories.Accrual.Interfaces;

namespace Application.Services.Calculations
{
    /// <inheritdoc cref="ICalculationAccruedService"/>
    public class CalculationAccruedService : ICalculationAccruedService
    {
        /// <inheritdoc cref="IUtilityAccountService"/>
        private readonly IUtilityAccountService _utilityAccountService;

        /// <inheritdoc cref="IUtilityReadingService"/>
        private readonly IUtilityReadingService _utilityReadingService;

        /// <inheritdoc cref="IAccrualRepository"/>
        private readonly IAccrualRepository _accrualRepository;

        public CalculationAccruedService(IUtilityAccountService utilityAccountService, IUtilityReadingService utilityReadingService, IAccrualRepository accrualRepository)
        {
            _utilityAccountService = utilityAccountService;
            _utilityReadingService = utilityReadingService;
            _accrualRepository = accrualRepository;
        }

        /// <inheritdoc/>
        public async Task<(string UtilityAcountId, string? Address, decimal Amount)> CalculateAccruedAsync(
            Guid id, 
            Date startMonthYear,
            Date endMonthYear, 
            CancellationToken clt)
        {
            var utilityAccountApartment = await _utilityAccountService.GetUtilityAccountByIdAsync(id, clt);

            var startDate = new DateOnly(startMonthYear.Year, startMonthYear.Month, 10);
            var endDate = new DateOnly(endMonthYear.Year, endMonthYear.Month, 10);
            if (utilityAccountApartment == null)
            {
                return (string.Empty, null, 0);
            }

            var houseId = utilityAccountApartment.HouseAccountId!.Value;
            // 1. Слиц и Смкд — из БД через функции
            var costApartment = await GetAccrualsCostApartmentAsync(utilityAccountApartment.Id, startDate, endDate, clt);

            var costHouse = await GetAccrualsCostHouseAsync(houseId, startDate, endDate, clt);
            if (costApartment is null || costHouse is null)
            {
                return (string.Empty, null, 0);
            }

            // 2Побщ и Собщ 
            var utilityAccountHouse = await _utilityAccountService.GetUtilityAccountHouseByIdAsync(houseId, clt);
            if (utilityAccountHouse == null)
            {
                return (string.Empty, null, 0);
            }

            var houseStart = await _utilityReadingService.GetReadingValueForHouseAsync(utilityAccountHouse!.Id, startDate.Month, startDate.Year, clt);
            var houseEnd = await _utilityReadingService.GetReadingValueForHouseAsync(utilityAccountHouse.Id, endDate.Month, endDate.Year, clt);

            var consumptionHouse = houseEnd - houseStart;
            var costHouseCommon = consumptionHouse * utilityAccountHouse.Tariff!.PriceKwh;

            // 3. РСобщ и РСкв
            var diff = costHouseCommon - costHouse;

            var startRead = await _utilityReadingService.GetReadingValueForApartmentAsync(utilityAccountApartment.Id, startDate.Month, startDate.Year, clt);
            var endRead = await _utilityReadingService.GetReadingValueForApartmentAsync(utilityAccountApartment.Id, endDate.Month, endDate.Year, clt);

            var consumptionApartment = endRead - startRead;

            var apartmentIds = await _utilityAccountService.GetApartmentAccountIdsAsync(houseId, utilityAccountApartment.UtilityAccountTypeId, clt);

            var startReadings = await _utilityReadingService.GetReadingsAsync(apartmentIds, startDate.Month, startDate.Year, clt);
            var endReadings = await _utilityReadingService.GetReadingsAsync(apartmentIds, endDate.Month, endDate.Year, clt);

            var allApartmentsConsumption = startReadings
                .Sum(kv => endReadings[kv.Key] - kv.Value);

            if (allApartmentsConsumption <= 0)
            {
                return (string.Empty, null, 0);
            }

            var shareCost = diff * consumptionApartment / allApartmentsConsumption;
           

            var total = costApartment + shareCost;
            if (total is null)
            {
                return (string.Empty, null, 0);
            }
            return (utilityAccountApartment.UniqueUtilityAccountNumber.ToString(), utilityAccountApartment.Address, total ?? 0);
        }

        /// <summary>
        /// Получает стоимость начислений по лицевому счёту за указанный период.
        /// </summary>
        /// <param name="utilityAccountNumber">Номер лицевого счёта.</param>
        /// <param name="start">Дата начала периода.</param>
        /// <param name="end">Дата окончания периода.</param>
        /// <param name="clt"><inheritdoc cref="CancellationToken" path="/summary"/></param>
        private async Task<decimal?> GetAccrualsCostApartmentAsync(
            int utilityAccountId,
            DateOnly start,
            DateOnly end,
            CancellationToken clt)
        {
            return await _accrualRepository.GetApartmentCostAsync(utilityAccountId, start, end, clt);
        }

        /// <summary>
        /// Получает стоимость начислений по дому (МКД) за указанный период.
        /// </summary>
        /// <param name="houseId">Идентификатор дома.</param>
        /// <param name="start">Дата начала периода.</param>
        /// <param name="end">Дата окончания периода.</param>
        /// <param name="clt"><inheritdoc cref="CancellationToken" path="/summary"/></param>
        private async Task<decimal?> GetAccrualsCostHouseAsync(
            int houseId,
            DateOnly start,
            DateOnly end,
            CancellationToken clt)
        {
            return await _accrualRepository.GetHouseCostAsync(houseId, start, end, clt);
        }
    }
}
