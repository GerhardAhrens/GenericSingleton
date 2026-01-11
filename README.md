# Generic Singelton

![NET](https://img.shields.io/badge/NET-10.0-green.svg)
![License](https://img.shields.io/badge/License-MIT-blue.svg)
![VS2022](https://img.shields.io/badge/Visual%20Studio-2026-white.svg)
![Version](https://img.shields.io/badge/Version-1.0.2026.1-yellow.svg)]

Erstellung und Verwendung eines generischen Singleton-Musters das Thread-sicher und Lazy initialisiert ist, in C# mit NET 10.
Sicher ist, Singleton-Varianten gibt es sehr viele mit unterschiedlichen Funktionalitäten.
Dieses Projekt stellt eine einfache und wiederverwendbare Implementierung eines generischen Singleton-Musters bereit, das in verschiedenen Anwendungen verwendet werden kann.

Diese Variante bietet folgende Möglichkeiten:
- Thread-Sicherheit: Die Implementierung stellt sicher, dass nur eine Instanz der Klasse in einem Multithreaded-Umfeld erstellt wird.
- Lazy-Initialisierung: Die Instanz wird erst bei der ersten Verwendung erstellt, was Ressourcen spart.
- Generic: Singleton-Klasse kann für jede Klasse verwendet werden, die eine Singleton-Instanz benötigt, ohne dass der Code für jede Klasse dupliziert werden muss.
- Parameter: Es können initiale Parameter an die Singleton-Instanz übergeben werden, die bei der ersten Erstellung verwendet werden.

Zusätzlich ist auch ein Testprojekt enthalten, das die Funktionalität des Singleton-Musters überprüft.
Für die Tests wird das `InternalsVisibleTo`-Attribut verwendet, um den Zugriff auf interne Mitglieder der Singleton-Klasse zu ermöglichen.
```xml
<ItemGroup>
    <AssemblyAttribute Include="System.Runtime.CompilerServices.InternalsVisibleToAttribute">
        <_Parameter1>$(AssemblyName)Test</_Parameter1>
    </AssemblyAttribute>
</ItemGroup>
```

Auf diesem Weg ist es Möglich, die Singleton-Instanz in den Tests zurückzusetzen, um verschiedene Szenarien zu testen.
```csharp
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
```

## Verwendung und Beispiel

- Klasse auf Basis der Singelton-Klasse
```csharp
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
```

 - Verwendung in einer Anwendung
```csharp
DatabaseConnection.Configure("Server=.;Database=ProdDb;Trusted_Connection=True;");

var db = DatabaseConnection.Instance;
Console.WriteLine(db.ConnectionString);
```
