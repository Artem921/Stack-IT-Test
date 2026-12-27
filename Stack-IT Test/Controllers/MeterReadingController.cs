using Application.Services.Calculations.Interfaces;
using Domain.ValueObjects;
using Microsoft.AspNetCore.Mvc;
using Stack_IT_Test.Models.Requests;
using Stack_IT_Test.Models.Responses;
namespace Stack_IT_Test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    class MeterReadingController : ControllerBase
    {
        /// <inheritdoc cref="ICalculationAccruedService"/>
        private readonly ICalculationAccruedService _calculationAccruedService;

        public MeterReadingController(ICalculationAccruedService calculationAccruedService)
        {
            _calculationAccruedService = calculationAccruedService;
        }

        /// <summary>
        /// Выполняет расчёт начислений по лицевому счёту за указанный период.
        /// </summary>
        /// <param name="request">Параметры запроса расчёта.</param>
        /// <param name="cancellationToken"><inheritdoc cref="CancellationToken" path="/summary"/></param>
        [Route("GetCalculateAccrued")]
        [HttpGet]
        public async Task<IActionResult> GetCalculateAccruedAsync([FromQuery] AccrualRequest request, CancellationToken cancellationToken = default)
        {
            if (String.IsNullOrEmpty(request.UtilityAccountId))
            {
                return BadRequest("Идентификатор лицевого счёта не может быть пустым");
            }

            if (request.StartDate.Month < 2)
            {
                return BadRequest("Месяц начала периода должен быть не меньше 2");
            }

            if (request.EndDate.Month > 10)
            {
                return BadRequest("Месяц окончания периода должен быть не больше 10");
            }


            if (!Guid.TryParse(request.UtilityAccountId, out Guid id))
            {
                return BadRequest("Идентификатор лицевого счёта не является действительным GUID");
            }

            var startDate = new Date(request.StartDate.Year, request.StartDate.Month);
            var endDate = new Date(request.EndDate.Year, request.EndDate.Month);
            var result = await _calculationAccruedService.CalculateAccruedAsync(id, startDate, endDate, cancellationToken);
            return Ok(new AccrualResponse(result.UtilityAcountId, result.Address, result.Amount));
        }
    }
}
