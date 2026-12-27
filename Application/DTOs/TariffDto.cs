using Application.DTOs.Abstractions;

namespace Application.DTOs
{
    /// <summary>
    /// тариф
    /// </summary>
    public class TariffDto : PrimaryKeyBaseDto
    {
        /// <summary>
        /// Ставка тарифа за 1 кВт/ч, руб
        /// </summary>
        public decimal PriceKwh { get; set; }

        /// <summary>
        /// Тип тарификации
        /// </summary>
        public int TypeTariff { get; set; }

        /// <summary>
        /// Описание тарифа
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Список лицевых счетов, относящихся к данному тарифу
        /// </summary>
        public List<UtilityAccountDto>? UtilityAccounts { get; set; }

    }
}
