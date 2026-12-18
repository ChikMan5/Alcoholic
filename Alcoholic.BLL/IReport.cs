namespace Alcoholic.BLL
{
    /// <summary>
    /// Интерфейс для генерации отчетов (паттерн Adapter).
    /// Позволяет создавать различные форматы отчетов, не меняя бизнес-логику.
    /// </summary>
    public interface IReport
    {
        /// <summary>Генерирует текстовый отчет о работе.</summary>
        string GetWorkReport();
    }
}