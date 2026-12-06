using Microsoft.VisualBasic.Logging;

namespace Caja
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            log4net.Config.XmlConfigurator.Configure(new FileInfo("log4net.config.xml"));


            ApplicationConfiguration.Initialize();
            Application.Run(new frmLogIn());
        }
    }
}