using System.Collections.Generic;
using System.Linq;
using AlcoholicModel = Alcoholic.Model.Alcoholic;

namespace Alcoholic.BLL
{
    /// <summary>
    /// Адаптер для формирования текстового отчета.
    /// Преобразует список алкашей в удобочитаемую таблицу.
    /// </summary>
    public class ReportAdapter : IReport
    {
        /// <summary>
        /// Список данных для формирования отчета.
        /// </summary>
        private readonly List<AlcoholicModel> _data;

        /// <summary>
        /// Инициализирует адаптер списком данных.
        /// </summary>
        /// <param name="data">Список алкашей.</param>
        public ReportAdapter(List<AlcoholicModel> data) => _data = data;

        /// <inheritdoc />
        public string GetWorkReport()
        {
            if (_data.Count == 0) return "Нет данных для отчёта";
            var sorted = _data.OrderByDescending(a => a.WorkCount).ToList();
            string report = "========= ОТЧЁТ =========\n";
            report += $"{"Имя",-15} {"Работ",-8} {"Заработал",-10}\n";
            foreach (var a in sorted) report += $"{a.Name,-15} {a.WorkCount,-8} {a.Money,-10}\n";
            return report;
        }
    }
}