using System;
using System.Collections.Generic;
using AlcoholicModel = Alcoholic.Model.Alcoholic;

namespace Alcoholic.BLL
{
    /// <summary>
    /// Интерфейс бизнес-логики приложения.
    /// Определяет контракт для всех операций, доступных слою представления (UI).
    /// </summary>
    public interface ILogic
    {
        event EventHandler DataChanged;
        event EventHandler<string> ErrorOccurred;

        /// <summary>Создает нового алкаша.</summary>
        void Create(AlcoholicModel alc);

        /// <summary>Возвращает список всех алкашей.</summary>
        List<AlcoholicModel> ReadAll();

        /// <summary>Находит алкаша по ID.</summary>
        AlcoholicModel ReadById(int id);

        /// <summary>Обновляет данные алкаша.</summary>
        void Update(AlcoholicModel alc);

        /// <summary>Удаляет алкаша по ID.</summary>
        void Delete(int id);

        /// <summary>Отправляет одного алкаша на работу.</summary>
        void TryToFindJob(AlcoholicModel alc);

        /// <summary>Отправляет группу алкашей на работу.</summary>
        int WorkForAll(List<AlcoholicModel> group);

        /// <summary>Алкаш пьет водку.</summary>
        bool DrinkVodka(AlcoholicModel alc);

        /// <summary>Удаляет мертвых алкашей из списка.</summary>
        void CheckAndKillDead(List<AlcoholicModel> group);

        /// <summary>Получает статистику по здоровью группы.</summary>
        string GetStatistic(List<AlcoholicModel> list);

        /// <summary>Формирует общий отчет о работе.</summary>
        string GetWorkReport();
    }
}