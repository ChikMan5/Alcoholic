using System.Collections.Generic;
using Alcoholic.Model;

namespace Alcoholic.DAL
{
    /// <summary>
    /// Универсальный интерфейс репозитория для работы с сущностями (паттерн Repository).
    /// Абстрагирует бизнес-логику от конкретного способа хранения данных (SQL, NoSQL и т.д.).
    /// </summary>
    /// <typeparam name="T">Тип сущности, реализующий IDomainObject.</typeparam>
    public interface IRepository<T> where T : IDomainObject
    {
        /// <summary>
        /// Добавляет новый объект в хранилище.
        /// </summary>
        /// <param name="obj">Объект для добавления.</param>
        void Add(T obj);

        /// <summary>
        /// Удаляет указанный объект из хранилища.
        /// </summary>
        /// <param name="obj">Объект для удаления.</param>
        void Delete(T obj);

        /// <summary>
        /// Получает список всех объектов из хранилища.
        /// </summary>
        /// <returns>Список объектов типа T.</returns>
        List<T> ReadAll();

        /// <summary>
        /// Находит объект по его уникальному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор объекта.</param>
        /// <returns>Найденный объект или null, если ничего не найдено.</returns>
        T ReadById(int id);

        /// <summary>
        /// Обновляет данные существующего объекта в хранилище.
        /// </summary>
        /// <param name="obj">Объект с обновленными данными.</param>
        void Update(T obj);
    }
}