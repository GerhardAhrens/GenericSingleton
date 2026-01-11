//-----------------------------------------------------------------------
// <copyright file="Program.cs" company="Lifeprojects.de">
//     Class: Program
//     Copyright © Lifeprojects.de 2025
// </copyright>
// <Template>
// 	Version 2.0.2025.0, 28.4.2025
// </Template>
//
// <author>Gerhard Ahrens - Lifeprojects.de</author>
// <email>developer@lifeprojects.de</email>
// <date>04.05.2025 19:34:00</date>
//
// <summary>
// Konsolen Applikation mit Menü
// </summary>
//-----------------------------------------------------------------------

/* Imports from NET Framework */
using System;
using System.Runtime.CompilerServices;

namespace GenericSingleton
{
    public class Program
    {
        private static void Main(string[] args)
        {
            ConsoleMenu.Add("1", "Generic Sigelton Demo", () => MenuPoint1());
            ConsoleMenu.Add("X", "Beenden", () => ApplicationExit());

            do
            {
                _ = ConsoleMenu.SelectKey(2, 2);
            }
            while (true);
        }

        private static void ApplicationExit()
        {
            Environment.Exit(0);
        }

        private static void MenuPoint1()
        {
            Console.Clear();

            DatabaseConnection.Configure("Server=.;Database=ProdDb;Trusted_Connection=True;");

            var db = DatabaseConnection.Instance;
            Console.WriteLine(db.ConnectionString);

            ConsoleMenu.Wait();
        }
    }

    public class DatabaseConnection : Singleton<DatabaseConnection>
    {
        private DatabaseConnection(string connectionString)
        {
            this.ConnectionString = connectionString;
        }

        public string ConnectionString { get; }

        public static void Configure(string connectionString)
        {
            Initialize(() => new DatabaseConnection(connectionString));
        }
    }
}
