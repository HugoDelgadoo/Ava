using AvaloniaExam.Controllers;
using AvaloniaExam.Data;
using Microsoft.Data.Sqlite;

namespace AvaloniaExam.Views;

internal static class DesignTimeControllerFactory
{
    public static CatalogoController Create()
    {
        var conn = new SqliteConnection("Data Source=:memory:");
        conn.Open();
        DbInitializer.InicializarBd(conn);
        return new CatalogoController(conn);
    }
}
