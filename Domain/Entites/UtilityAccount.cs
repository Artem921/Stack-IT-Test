using Domain.Entites.Abstractions;

namespace Domain.Entites
{
    /// <summary>
    /// Лицевой счет 
    /// </summary>
    class UtilityAccount : PrimaryKeyBase
    {
        /// <summary>
        /// Уникальный номер лицевого счета
        /// </summary>
        public Guid UniqueUtilityAccountNumber { get; private set; }

        /// <summary>
        /// Адрес лицевого счета
        /// </summary>
        public string? Address { get; private set; }

        /// <summary>
        /// Тип лицевого счета 
        /// </summary>
        public int UtilityAccountTypeId { get; private set; }
        public UtilityAccountType? UtilityAccountType { get; set; }

        /// <summary>
        /// Идентификатор лицевого дома 
        /// </summary>
        public int? HouseAccountId { get; private set; }

        /// <summary>
        /// Тариф 
        /// </summary>
        public int TariffId { get; private set; }
        public Tariff? Tariff { get; set; }

        /// <summary>
        /// Список показаний потребления, относящихся к данному лицевому счету
        /// </summary>
        public List<UtilityReading> UtilityReadings { get; set; } = new List<UtilityReading>();

        public UtilityAccount(
            Guid uniqueUtilityAccountNumber,
            string? address, 
            int utilityAccountTypeId, 
            int? houseAccountId, 
            int tariffId)
        {
            UniqueUtilityAccountNumber = uniqueUtilityAccountNumber;
            Address = address;
            UtilityAccountTypeId = utilityAccountTypeId;
            HouseAccountId = houseAccountId;
            TariffId = tariffId;
        }
    }
}
