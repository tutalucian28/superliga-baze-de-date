using Npgsql;

namespace SuperligaApp;

/// <summary>
/// Clasa care se ocupa de conexiunea la baza de date PostgreSQL.
/// Citeste datele de conectare din fisierul db.config (aflat langa .exe).
/// </summary>
public static class Db
{
    private static string connectionString;

    // Returneaza sirul de conectare, citit o singura data din db.config
    private static string ConnectionString
    {
        get
        {
            if (connectionString == null)
            {
                string cale = Path.Combine(AppContext.BaseDirectory, "db.config");
                connectionString = File.ReadAllLines(cale)
                                       .First(linie => !linie.TrimStart().StartsWith("#")
                                                       && linie.Trim().Length > 0)
                                       .Trim();
            }
            return connectionString;
        }
    }

    // Deschide si returneaza o conexiune noua la baza de date
    public static NpgsqlConnection Conectare()
    {
        var conexiune = new NpgsqlConnection(ConnectionString);
        conexiune.Open();
        return conexiune;
    }
}
