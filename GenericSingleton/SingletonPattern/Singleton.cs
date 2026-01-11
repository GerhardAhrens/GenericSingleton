//-----------------------------------------------------------------------
// <copyright file="Singleton.cs" company="Lifeprojects.de">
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
namespace GenericSingleton
{
    public abstract class Singleton<T> where T : class
    {
        private static Lazy<T> _instance;
        private static readonly object _lock = new();

        /// <summary>
        /// Initialisiert die Singleton-Instanz mithilfe der angegebenen Factory-Methode. Diese Methode muss aufgerufen werden, bevor auf die Singleton-Instanz zugegriffen werden kann.
        /// </summary>
        /// <remarks>
        /// Diese Methode ist threadsicher und sollte beim Start der Anwendung nur einmal aufgerufen werden.
        /// Nachfolgende Aufrufe führen zu einer Ausnahme.Der Factory-Delegate wird verzögert aufgerufen, 
        /// wenn zum ersten Mal auf die Singleton-Instanz zugegriffen wird
        /// </remarks>
        /// <param name="factory">Ein Delegat, der den Wert zum Initialisieren der Singleton-Instanz bereitstellt. Darf nicht null sein.</param>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="factory"/> is null.</exception>
        /// <exception cref="InvalidOperationException">Wird ausgelöst, wenn die Singleton-Instanz bereits initialisiert wurde.</exception>
        protected static void Initialize(Func<T> factory)
        {
            ArgumentNullException.ThrowIfNull(nameof(factory), "factory");

            lock (_lock)
            {
                if (_instance != null)
                {
                    throw new InvalidOperationException("Singleton already initialized.");
                }

                _instance = new Lazy<T>(factory, LazyThreadSafetyMode.ExecutionAndPublication);
            }
        }

        /// <summary>
        /// Gibt die Singleton-Instanz zurück.
        /// </summary>
        public static T Instance
        {
            get
            {
                if (_instance == null)
                {
                    throw new InvalidOperationException("Singleton not initialized.");
                }

                return _instance.Value;
            }
        }

#if DEBUG
        /// <summary>
        /// Nur für Tests!
        /// </summary>
        internal static void ResetForTests()
        {
            lock (_lock)
            {
                _instance = null;
            }
        }
#endif
    }
}
