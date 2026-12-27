using Domain.ValueObjects;

namespace Application.Services.Calculations.Interfaces
{
    /// <summary>
    /// Сервис расчёта начислений.
    /// </summary>
    public interface ICalculationAccruedService
    {
        /// <summary>
        /// Выполняет расчёт начислений за указанный период.
        /// </summary>
        /// <param name="id">Идентификатор объекта расчёта.</param>
        /// <param name="startMonthYear">Дата начала периода расчёта.</param>
        /// <param name="endMonthYear">Дата окончания периода расчёта.</param>
        /// <param name="clt"><inheritdoc cref="CancellationToken" path="/summary"/></param>
        Task<(string UtilityAcountId, string? Address, decimal Amount)> CalculateAccruedAsync(
            Guid id,
            Date startMonthYear,
            Date endMonthYear,
            CancellationToken clt);
    }
}
