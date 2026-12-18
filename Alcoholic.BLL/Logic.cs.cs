using System;
using System.Collections.Generic;
using System.Linq;
using Alcoholic.DAL;
using AlcoholicModel = Alcoholic.Model.Alcoholic;

namespace Alcoholic.BLL
{
    /// <summary>
    /// Реализация бизнес-логики приложения.
    /// Зависит от абстракции IRepository, что позволяет легко менять источник данных.
    /// </summary>
    public class Logic : ILogic
    {
        /// <summary>
        /// Репозиторий для доступа к данным.
        /// </summary>
        private readonly IRepository<AlcoholicModel> _repository;

        /// <inheritdoc />
        public event EventHandler DataChanged;

        /// <inheritdoc />
        public event EventHandler<string> ErrorOccurred;

        /// <summary>
        /// Инициализирует класс логики с внедренной зависимостью репозитория.
        /// </summary>
        /// <param name="repository">Репозиторий для работы с данными.</param>
        public Logic(IRepository<AlcoholicModel> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Вызывает событие изменения данных.
        /// </summary>
        protected virtual void OnDataChanged() => DataChanged?.Invoke(this, EventArgs.Empty);

        /// <summary>
        /// Вызывает событие ошибки.
        /// </summary>
        /// <param name="message">Текст ошибки.</param>
        protected virtual void OnError(string message) => ErrorOccurred?.Invoke(this, message);

        /// <inheritdoc />
        public void Create(AlcoholicModel alc)
        {
            try
            {
                _repository.Add(alc);
                OnDataChanged();
            }
            catch (Exception ex)
            {
                OnError(ex.Message);
                throw;
            }
        }

        /// <inheritdoc />
        public List<AlcoholicModel> ReadAll() => _repository.ReadAll();

        /// <inheritdoc />
        public AlcoholicModel ReadById(int id) => _repository.ReadById(id);

        /// <inheritdoc />
        public void Update(AlcoholicModel alc)
        {
            _repository.Update(alc);
            OnDataChanged();
        }

        /// <inheritdoc />
        public void Delete(int id)
        {
            var alc = _repository.ReadById(id);
            if (alc != null)
            {
                _repository.Delete(alc);
                OnDataChanged();
            }
        }

        /// <inheritdoc />
        public void TryToFindJob(AlcoholicModel alc)
        {
            if (alc.Health > 50)
            {
                alc.Money += 100;
                alc.Health -= 10;
                alc.WorkCount++;
            }
            else
            {
                alc.Health -= 5;
            }

            if (alc.Health <= 0)
                _repository.Delete(alc);
            else
                _repository.Update(alc);

            OnDataChanged();
        }

        /// <inheritdoc />
        public int WorkForAll(List<AlcoholicModel> group)
        {
            int successCount = 0;

            foreach (var alc in group)
            {
                if (alc.Health > 50)
                {
                    alc.Money += 100;
                    alc.Health -= 10;
                    alc.WorkCount++;
                    successCount++;
                }
                else
                {
                    alc.Health -= 5;
                }

                if (alc.Health <= 0)
                    _repository.Delete(alc);
                else
                    _repository.Update(alc);
            }

            OnDataChanged();
            return successCount;
        }

        /// <inheritdoc />
        public bool DrinkVodka(AlcoholicModel alc)
        {
            if (alc.Money < 50)
                return false;

            alc.Money -= 50;
            alc.Health -= 10;

            if (alc.Health <= 0)
                _repository.Delete(alc);
            else
                _repository.Update(alc);

            OnDataChanged();
            return true;
        }

        /// <inheritdoc />
        public void CheckAndKillDead(List<AlcoholicModel> group)
        {
            foreach (var alc in group)
            {
                if (alc.Health <= 0)
                    _repository.Delete(alc);
            }
            OnDataChanged();
        }

        /// <inheritdoc />
        public string GetStatistic(List<AlcoholicModel> list)
        {
            if (list.Count == 0) return "Алкашей нет для статистики";
            var avgHealth = list.Average(a => a.Health);
            return $"Среднее здоровье всех алкашей: {avgHealth:F2}";
        }

        /// <inheritdoc />
        public string GetWorkReport()
        {
            var list = _repository.ReadAll();
            IReport report = new ReportAdapter(list);
            return report.GetWorkReport();
        }
    }
}