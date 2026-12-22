using System;
using System.Collections.Generic;
using System.Linq;
using Alcoholic.BLL;
using Alcoholic.Shared;
using AlcoholicModel = Alcoholic.Model.Alcoholic;

namespace Alcoholic.Presenter
{
    /// <summary>
    /// Презентер (Presenter) для главной формы в архитектуре MVP.
    /// Связывает представление (IView) и бизнес-логику (ILogic), обрабатывая события обеих сторон.
    /// </summary>
    public class MainPresenter
    {
        /// <summary>
        /// Ссылка на представление.
        /// </summary>
        private readonly IView _view;

        /// <summary>
        /// Ссылка на бизнес-логику.
        /// </summary>
        private readonly ILogic _logic;

        /// <summary>
        /// Инициализирует презентер и подписывается на события View и Logic.
        /// </summary>
        /// <param name="view">Представление.</param>
        /// <param name="logic">Бизнес-логика.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если view или logic равны null.</exception>
        public MainPresenter(IView view, ILogic logic)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _logic = logic ?? throw new ArgumentNullException(nameof(logic));

            SubscribeToView();
            SubscribeToLogic();
        }

        /// <summary>
        /// Подписывает презентер на события представления.
        /// </summary>
        private void SubscribeToView()
        {
            _view.LoadRequested += OnLoadRequested;
            _view.AddRequested += OnAddRequested;
            _view.DeleteRequested += OnDeleteRequested;
            _view.WorkRequested += OnWorkRequested;
            _view.DrinkRequested += OnDrinkRequested;
            _view.StatsRequested += OnStatsRequested;
        }

        /// <summary>
        /// Подписывает презентер на события бизнес-логики.
        /// </summary>
        private void SubscribeToLogic()
        {
            _logic.DataChanged += OnLogicDataChanged;
            _logic.ErrorOccurred += OnLogicError;
        }

        /// <summary>
        /// Обработчик запроса загрузки данных.
        /// </summary>
        private void OnLoadRequested(object sender, EventArgs e) => RefreshData();

        /// <summary>
        /// Обработчик запроса добавления нового алкаша.
        /// </summary>
        private void OnAddRequested(object sender, AlcoholicDto dto)
        {
            try
            {
                var domain = MapToDomain(dto);
                _logic.Create(domain);
                _view.ClearInputs();
            }
            catch (Exception ex)
            {
                _view.ShowMessage(ex.Message, "Ошибка");
            }
        }

        /// <summary>
        /// Обработчик запроса удаления выбранных алкашей.
        /// </summary>
        private void OnDeleteRequested(object sender, List<int> ids)
        {
            foreach (var id in ids)
                _logic.Delete(id);
        }

        /// <summary>
        /// Обработчик запроса отправки выбранных алкашей на подработку.
        /// </summary>
        private void OnWorkRequested(object sender, List<int> ids)
        {
            var all = _logic.ReadAll();
            var selected = all.Where(a => ids.Contains(a.Id)).ToList();
            if (selected.Count == 0) return;

            int worked = _logic.WorkForAll(selected);
            string names = string.Join(", ", selected.Select(a => a.Name));
            _view.ShowMessage($"Отправлены: {names}\nОтработали: {worked} из {selected.Count}", "Результат");
        }

        /// <summary>
        /// Обработчик запроса отправки выбранных алкашей пить водку.
        /// </summary>
        private void OnDrinkRequested(object sender, List<int> ids)
        {
            var all = _logic.ReadAll();
            var selected = all.Where(a => ids.Contains(a.Id)).ToList();

            int drank = 0, noMoney = 0, died = 0;
            foreach (var alc in selected)
            {
                bool result = _logic.DrinkVodka(alc);
                if (!result) noMoney++;
                else
                {
                    drank++;
                    if (alc.Health <= 0) died++;
                }
            }

            _view.ShowMessage(
                $"Пропили: {drank} алкаш(ей).\n" +
                $"Не хватило денег: {noMoney}\n" +
                $"Умерли от интоксикации: {died}",
                "Результат пьянки");
        }

        /// <summary>
        /// Обработчик запроса отображения статистики и отчёта.
        /// </summary>
        private void OnStatsRequested(object sender, EventArgs e)
        {
            var list = _logic.ReadAll();
            string stats = _logic.GetStatistic(list);
            string report = _logic.GetWorkReport();
            _view.ShowMessage(stats + "\n\n" + report, "Статистика и отчёт");
        }

        /// <summary>
        /// Обработчик события изменения данных в бизнес-логике.
        /// </summary>
        private void OnLogicDataChanged(object sender, EventArgs e) => RefreshData();

        /// <summary>
        /// Обработчик события ошибки в бизнес-логике.
        /// </summary>
        private void OnLogicError(object sender, string message) => _view.ShowMessage(message, "Ошибка");

        /// <summary>
        /// Обновляет данные в представлении, запрашивая их из бизнес-логики.
        /// </summary>
        private void RefreshData()
        {
            var domains = _logic.ReadAll();
            var dtos = domains.Select(MapToDto).ToList();
            _view.SetData(dtos);
        }

        /// <summary>
        /// Преобразует доменную модель в DTO.
        /// </summary>
        /// <param name="model">Доменная модель.</param>
        /// <returns>DTO объект.</returns>
        private static AlcoholicDto MapToDto(AlcoholicModel model) => new AlcoholicDto
        {
            Id = model.Id,
            Name = model.Name,
            Health = model.Health,
            Money = model.Money,
            Specialization = model.Specialization,
            WorkCount = model.WorkCount
        };

        /// <summary>
        /// Преобразует DTO в доменную модель.
        /// </summary>
        /// <param name="dto">DTO объект.</param>
        /// <returns>Доменная модель.</returns>
        private static AlcoholicModel MapToDomain(AlcoholicDto dto) => new AlcoholicModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Health = dto.Health,
            Money = dto.Money,
            Specialization = dto.Specialization,
            WorkCount = dto.WorkCount
        };
    }
}