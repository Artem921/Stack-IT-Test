using Domain.Entites.Abstractions;

namespace Domain.Entites
{
    /// <summary>
    /// Тип лицевого счета
    /// </summary>
    class UtilityAccountType : PrimaryKeyBase
    {
        /// <summary>
        /// Описание типа лицевого счета
        /// </summary>
        public string? Description { get; private set; }

        /// <summary>
        /// Тип сооружения, к которому относится лицевой счет 
        /// </summary>
        public string MateringLevel { get; private set; }

        /// <summary>
        /// Список лицевых счетов, относящихся к данному типу лицевого счета
        /// </summary>
        public List<UtilityAccount> UtilityAccounts { get; set; } = new List<UtilityAccount>();

        public UtilityAccountType(
            string? description,
            string materingLevel)
        {
            Description = description;
            MateringLevel = materingLevel;
        }
    }
}
