using FinanceTrackerV2._1.DataAccess;
using FinanceTrackerV2._1.DataTypes;
using System.Data.Common;
using FinanceTrackerV2._1.UserInterface;

namespace FinanceTrackerV2._1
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
            ApplicationConfiguration.Initialize();
            Application.Run(new HomePage());
        }
    }
}