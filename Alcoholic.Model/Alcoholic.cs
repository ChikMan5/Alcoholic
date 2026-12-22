using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alcoholic.Model
{
    /// <summary>
    /// Доменная сущность "Алкаш".
    /// Содержит основные свойства, описывающие персонажа.
    /// </summary>
    public class Alcoholic : IDomainObject
    {
        /// <summary>
        /// Уникальный идентификатор.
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
