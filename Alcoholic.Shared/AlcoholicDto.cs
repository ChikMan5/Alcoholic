namespace Alcoholic.Shared
{
    /// <summary>
    /// Объект передачи данных (DTO) для сущности «Алкаш».
    /// Используется для изоляции слоя представления (View) от доменной модели.
    /// </summary>
    public class AlcoholicDto
    {
        /// <summary>
        /// Уникальный идентификатор алкаша.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Имя алкаша.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Текущий уровень здоровья (от 0 до 100).
        /// </summary>
        public int Health { get; set; }

        /// <summary>
        /// Количество заработанных денег.
        /// </summary>
        public decimal Money { get; set; }

        /// <summary>
        /// Специальность (профессия) алкаша.
        /// </summary>
        public string Specialization { get; set; }

        /// <summary>
        /// Количество успешно выполненных работ.
        /// </summary>
        public int WorkCount { get; set; }
    }
}