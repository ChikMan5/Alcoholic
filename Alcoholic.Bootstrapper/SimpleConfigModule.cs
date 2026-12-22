using Ninject.Modules;
using System.Configuration;
using Alcoholic.DAL;
using Alcoholic.BLL;
using Alcoholic.Model;
using AlcoholicModel = Alcoholic.Model.Alcoholic;

namespace Alcoholic.Bootstrapper
{
    /// <summary>
    /// Модуль конфигурации для IoC-контейнера Ninject.
    /// Реализует принцип инверсии зависимостей (DIP), связывая интерфейсы с их реализациями.
    /// </summary>
    public class SimpleConfigModule : NinjectModule
    {
        /// <summary>
        /// Загружает правила связывания (Bindings) в контейнер.
        /// </summary>
        public override void Load()
        {
            string connStr = ConfigurationManager.ConnectionStrings["AlcoholicDbConnection"].ConnectionString;

            // Связываем репозиторий с Singleton-жизненным циклом
            Bind<IRepository<AlcoholicModel>>()
                .To<DapperRepository>()
                .InSingletonScope()
                .WithConstructorArgument("connectionString", connStr);

            // Связываем бизнес-логику
            Bind<ILogic>()
                .To<Logic>()
                .InSingletonScope();
        }
    }
}