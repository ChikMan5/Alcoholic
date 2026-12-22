using Ninject;
using Alcoholic.BLL;
using Alcoholic.Presenter;
using Alcoholic.Shared;

namespace Alcoholic.Bootstrapper
{
    /// <summary>
    /// Точка сборки (Composition Root).
    /// Создает IoC-контейнер Ninject, связывает Presenter, View и бизнес-логику.
    /// </summary>
    public static class AppBootstrapper
    {
        /// <summary>
        /// Запускает приложение: создает Presenter и подписывает его на View.
        /// </summary>
        /// <param name="view">Экземпляр представления (форма).</param>
        public static void Start(IView view)
        {
            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            ILogic logic = kernel.Get<ILogic>();

            
            var presenter = new MainPresenter(view, logic);
            _ = presenter; 
        }
    }
}