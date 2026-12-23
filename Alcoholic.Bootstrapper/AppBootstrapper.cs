using Alcoholic.BLL;
using Alcoholic.Presenter;
using Alcoholic.Shared;
using Alcoholic.UI;
using Ninject;
using System;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Alcoholic.Bootstrapper
{
    /// <summary>
    /// Точка сборки (Composition Root).
    /// Создаёт IoC-контейнер Ninject, View, Presenter и бизнес-логику.
    /// </summary>
    public static class AppBootstrapper
    {
        /// <summary>
        /// Запускает приложение: создаёт View, Logic, Presenter и запускает WinForms.
        /// </summary>
        [STAThread]
        public static void Run()
        {
            System.Windows.Forms.Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            ILogic logic = kernel.Get<ILogic>();

            
            IView view = new Form1();
            var presenter = new MainPresenter(view, logic);

            
            System.Windows.Forms.Application.Run((Form)view);
        }
    }
}