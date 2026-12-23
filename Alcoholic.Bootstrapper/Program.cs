using System;

namespace Alcoholic.Bootstrapper
{
    /// <summary>
    /// Точка входа в приложение.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Главный метод запуска приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            AppBootstrapper.Run();
        }
    }
}