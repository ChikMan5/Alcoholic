using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alcoholic.Model
{
    /// <summary>
    /// Базовый интерфейс для всех доменных сущностей.
    /// Гарантирует наличие уникального идентификатора.
    /// </summary>
    public interface IDomainObject
    {
        /// <summary>
        /// Уникальный идентификатор сущности в базе данных.
        /// </summary>
        int Id { get; set; }
    }
}