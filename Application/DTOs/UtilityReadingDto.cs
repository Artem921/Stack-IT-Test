using Application.DTOs.Abstractions;

namespace Application.DTOs
{
    /// <summary>
    /// Показания потребления 
    /// </summary>
    public class UtilityReadingDto : PrimaryKeyBaseDto
    {
        /// <summary>
        /// Лицевой счет, к которому относятся показания потребления
        /// </summary>
        public int UtilityAccountId { get; set; }
        public UtilityAccountDto? UtilityAccount { get; set; }

        /// <summary>
        /// Дата показаний
        /// </summary>
        public DateOnly Date { get; set; }

        /// <summary>
        /// Показания счетчика (значение)
        /// </summary>
        public decimal ReadingValue { get; set; }
    }
}
