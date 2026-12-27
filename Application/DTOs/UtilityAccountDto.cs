using Application.DTOs.Abstractions;

namespace Application.DTOs
{
    /// <summary>
    /// Лицевой счет 
    /// </summary>
    public class UtilityAccountDto : PrimaryKeyBaseDto
    {
        /// <summary>
        /// Уникальный номер лицевого счета
        /// </summary>
        public Guid UniqueUtilityAccountNumber { get; set; }

        /// <summary>
        /// Адрес лицевого счета
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Тип лицевого счета 
        /// </summary>
        public int UtilityAccountTypeId { get; set; }
        public UtilityAccountTypeDto? UtilityAccountType { get; }

        /// <summary>
        /// Идентификатор лицевого дома 
        /// </summary>
        public int? HouseAccountId { get; set; }

        /// <summary>
        /// Тариф 
        /// </summary>
        public int TariffId { get; set; }
        public TariffDto? Tariff { get; set; }

        /// <summary>
        /// Список показаний потребления, относящихся к данному лицевому счету
        /// </summary>
        public List<UtilityReadingDto>? UtilityReadings { get; set; }

    }
}
