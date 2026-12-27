using Domain.Entites.Abstractions;

namespace Domain.Entites
{
    /// <summary>
    /// тариф
    /// </summary>
    class Tariff : PrimaryKeyBase
    {
        /// <summary>
        /// Ставка тарифа за 1 кВт/ч, руб
        /// </summary>
        public decimal PriceKwh { get; private set; }

        /// <summary>
        /// Тип тарификации
        /// </summary>
        public int TypeTariff { get; private set; }

        /// <summary>
        /// Описание тарифа
        /// </summary>
        public string? Description { get; private set; }

        /// <summary>
        /// Список лицевых счетов, относящихся к данному тарифу
        /// </summary>
        public List<UtilityAccount> UtilityAccounts { get; set; } = new List<UtilityAccount>();

        public Tariff(
            decimal priceKwh,
            int typeTariff,
            string? description)
        {
            PriceKwh = priceKwh;
            TypeTariff = typeTariff;
            Description = description;
        }
    }
}
