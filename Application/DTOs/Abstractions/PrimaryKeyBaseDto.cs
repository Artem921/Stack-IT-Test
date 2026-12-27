namespace Application.DTOs.Abstractions
{
    /// <summary>
    /// Базовый класс сущностей
    /// </summary>
    public abstract class PrimaryKeyBaseDto
    {
        /// <summary>
        /// Идентификатор (первичный ключ)
        /// </summary>
        public int Id { get; set; }
    }
}
