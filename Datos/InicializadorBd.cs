using Microsoft.Data.Sqlite;

namespace AvaloniaExam.Data;

public static class DbInitializer
{
    public static SqliteConnection CrearConexionBd(string rutaBd)
    {
        var conn = new SqliteConnection($"Data Source={rutaBd}");
        conn.Open();
        return conn;
    }

    public static void InicializarBd(SqliteConnection conn)
    {
        var sql = @"
CREATE TABLE IF NOT EXISTS Articulos (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Tipo TEXT NOT NULL,
    Titulo TEXT NOT NULL,
    Anio INTEGER NOT NULL,
    FechaAdquisicion TEXT NOT NULL,
    Isbn10 TEXT NULL,
    Prestado INTEGER NULL,
    FechaInicioDisponibilidad TEXT NULL,
    FechaFinDisponibilidad TEXT NULL
);
CREATE TABLE IF NOT EXISTS Valoraciones (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    ArticuloId INTEGER NOT NULL,
    Puntuacion INTEGER NOT NULL,
    Comentario TEXT NULL,
    PalabrasClave TEXT NULL,
    IdentificadorUsuario TEXT NOT NULL,
    FOREIGN KEY (ArticuloId) REFERENCES Articulos(Id) ON DELETE CASCADE
);";

        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.ExecuteNonQuery();
    }
}
