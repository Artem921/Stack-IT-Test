using System.ComponentModel.DataAnnotations;

namespace Domain.Entites.Abstractions
{
    /// <summary>
    /// Базовый класс сущностей
    /// </summary>
    abstract class PrimaryKeyBase
    {
        /// <summary>
        /// Идентификатор (первичный ключ)
        /// </summary>
        [Key]
        public int Id { get; protected set; }
    }
}
