using Domain.Entites.Abstractions;
using Domain.ValueObjects;

namespace Domain.Entites
{
    /// <summary>
    /// Показания потребления 
    /// </summary>
    class UtilityReading : PrimaryKeyBase  
    {
        /// <summary>
        /// Лицевой счет, к которому относятся показания потребления
        /// </summary>
        public int UtilityAccountId { get; private set; }
        public UtilityAccount? UtilityAccount { get; set; }

        /// <summary>
        /// Дата показаний
        /// </summary>
        public DateOnly Date { get; private set; }

        /// <summary>
        /// Показания счетчика (значение)
        /// </summary>
        public decimal ReadingValue { get; private set; }

        public UtilityReading(
            int utilityAccountId,
            DateOnly date,
            decimal readingValue)
        {
            UtilityAccountId = utilityAccountId;
            Date = date;
            ReadingValue = readingValue;
        }
    }
}
