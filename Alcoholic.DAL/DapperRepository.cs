using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using Alcoholic.Model;
using Dapper;
using AlcoholicModel = Alcoholic.Model.Alcoholic;

namespace Alcoholic.DAL
{
    /// <summary>
    /// Реализация репозитория с использованием Micro-ORM Dapper.
    /// Обеспечивает высокую производительность при работе с базой данных SQL Server.
    /// </summary>
    public class DapperRepository : IRepository<AlcoholicModel>
    {
        private readonly string _connectionString;

        /// <summary>
        /// Инициализирует репозиторий строкой подключения к БД.
        /// </summary>
        /// <param name="connectionString">Строка подключения к SQL Server.</param>
        public DapperRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Добавляет нового алкаша в базу данных с предварительной валидацией бизнес-правил.
        /// </summary>
        /// <param name="alc">Объект алкаша.</param>
        public void Add(AlcoholicModel alc)
        {
            if (string.IsNullOrWhiteSpace(alc.Name) || string.IsNullOrWhiteSpace(alc.Specialization))
                throw new ArgumentException("У алкаша должно быть имя и специальность!");
            if (alc.Health == 100 && alc.WorkCount == 0)
                throw new InvalidOperationException("Этот человек слишком трезв!");

            using (var db = new SqlConnection(_connectionString))
            {
                string sql = @"INSERT INTO Alcoholics (Name, Health, Money, Specialization, WorkCount) 
                               VALUES (@Name, @Health, @Money, @Specialization, @WorkCount)";
                db.Execute(sql, alc);
            }
        }

        /// <summary>
        /// Удаляет алкаша из базы данных.
        /// </summary>
        /// <param name="alc">Объект алкаша для удаления.</param>
        public void Delete(AlcoholicModel alc)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                db.Execute("DELETE FROM Alcoholics WHERE Id = @Id", new { Id = alc.Id });
            }
        }

        /// <summary>
        /// Получает всех алкашей из базы данных.
        /// </summary>
        /// <returns>Список всех алкашей.</returns>
        public List<AlcoholicModel> ReadAll()
        {
            using (var db = new SqlConnection(_connectionString))
            {
                return db.Query<AlcoholicModel>("SELECT * FROM Alcoholics").ToList();
            }
        }

        /// <summary>
        /// Находит алкаша по его ID.
        /// </summary>
        /// <param name="id">Идентификатор алкаша.</param>
        /// <returns>Объект алкаша или null.</returns>
        public AlcoholicModel ReadById(int id)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                return db.QueryFirstOrDefault<AlcoholicModel>("SELECT * FROM Alcoholics WHERE Id = @Id", new { Id = id });
            }
        }

        /// <summary>
        /// Обновляет данные существующего алкаша в базе данных.
        /// </summary>
        /// <param name="alc">Объект алкаша с новыми данными.</param>
        public void Update(AlcoholicModel alc)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                string sql = @"UPDATE Alcoholics SET Name = @Name, Health = @Health, Money = @Money, 
                               Specialization = @Specialization, WorkCount = @WorkCount WHERE Id = @Id";
                db.Execute(sql, alc);
            }
        }
    }
}