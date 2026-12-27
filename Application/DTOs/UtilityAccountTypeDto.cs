using Application.DTOs.Abstractions;

namespace Application.DTOs
{
    /// <summary>
    /// Тип лицевого счета
    /// </summary>
    public class UtilityAccountTypeDto : PrimaryKeyBaseDto
    {
        /// <summary>
        /// Описание типа лицевого счета
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Тип сооружения, к которому относится лицевой счет 
        /// </summary>
        public string MateringLevel { get; set; }

        /// <summary>
        /// Список лицевых счетов, относящихся к данному типу лицевого счета
        /// </summary>
        public List<UtilityAccountDto>? UtilityAccounts { get; set; }
    }
}
