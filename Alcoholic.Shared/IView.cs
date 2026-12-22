using System;
using System.Collections.Generic;

namespace Alcoholic.Shared
{
    /// <summary>
    /// Интерфейс представления (View) в архитектуре MVP.
    /// Содержит события, генерируемые представлением, и методы для его обновления презентером.
    /// </summary>
    public interface IView
    {
        /// <summary>
        /// Событие запроса загрузки данных.
        /// </summary>
        event EventHandler LoadRequested;

        /// <summary>
        /// Событие запроса добавления нового алкаша.
        /// </summary>
        event EventHandler<AlcoholicDto> AddRequested;

        /// <summary>
        /// Событие запроса удаления выбранных алкашей.
        /// </summary>
        event EventHandler<List<int>> DeleteRequested;

        /// <summary>
        /// Событие запроса отправки выбранных алкашей на подработку.
        /// </summary>
        event EventHandler<List<int>> WorkRequested;

        /// <summary>
        /// Событие запроса отправки выбранных алкашей пить водку.
        /// </summary>
        event EventHandler<List<int>> DrinkRequested;

        /// <summary>
        /// Событие запроса отображения статистики и отчёта.
        /// </summary>
        event EventHandler StatsRequested;

        /// <summary>
        /// Обновляет данные в таблице представления.
        /// </summary>
        /// <param name="data">Список DTO для отображения.</param>
        void SetData(List<AlcoholicDto> data);

        /// <summary>
        /// Отображает всплывающее сообщение пользователю.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        /// <param name="title">Заголовок окна сообщения.</param>
        void ShowMessage(string message, string title = "Сообщение");

        /// <summary>
        /// Очищает поля ввода на форме.
        /// </summary>
        void ClearInputs();
    }
}