using AvaloniaExam.Models;
using Microsoft.Data.Sqlite;

namespace AvaloniaExam.Data;

public sealed class CatalogoRepository
{
    private readonly SqliteConnection _conn;

    public CatalogoRepository(SqliteConnection conn) => _conn = conn;

    public int InsertarArticulo(Articulo articulo)
    {
        using var cmd = _conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO Articulos (Tipo, Titulo, Anio, FechaAdquisicion, Isbn10, Prestado, FechaInicioDisponibilidad, FechaFinDisponibilidad)
VALUES ($tipo, $titulo, $anio, $fechaAdq, $isbn, $prestado, $inicio, $fin);
SELECT last_insert_rowid();";

        cmd.Parameters.AddWithValue("$tipo", articulo.Tipo.ToString().ToLowerInvariant());
        cmd.Parameters.AddWithValue("$titulo", articulo.Titulo);
        cmd.Parameters.AddWithValue("$anio", articulo.Anio);
        cmd.Parameters.AddWithValue("$fechaAdq", articulo.FechaAdquisicion.ToString("yyyy-MM-dd"));

        if (articulo is Libro libro)
        {
            cmd.Parameters.AddWithValue("$isbn", libro.Isbn10);
            cmd.Parameters.AddWithValue("$prestado", libro.Prestado ? 1 : 0);
            cmd.Parameters.AddWithValue("$inicio", DBNull.Value);
            cmd.Parameters.AddWithValue("$fin", DBNull.Value);
        }
        else if (articulo is Audiolibro audio)
        {
            cmd.Parameters.AddWithValue("$isbn", DBNull.Value);
            cmd.Parameters.AddWithValue("$prestado", DBNull.Value);
            cmd.Parameters.AddWithValue("$inicio", audio.FechaInicioDisponibilidad.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("$fin", audio.FechaFinDisponibilidad.ToString("yyyy-MM-dd"));
        }

        return Convert.ToInt32((long)cmd.ExecuteScalar()!);
    }

    public void ActualizarArticulo(Articulo articulo)
    {
        using var cmd = _conn.CreateCommand();
        cmd.CommandText = @"UPDATE Articulos SET
Tipo = $tipo,
Titulo = $titulo,
Anio = $anio,
FechaAdquisicion = $fechaAdq,
Isbn10 = $isbn,
Prestado = $prestado,
FechaInicioDisponibilidad = $inicio,
FechaFinDisponibilidad = $fin
WHERE Id = $id";

        cmd.Parameters.AddWithValue("$id", articulo.Id);
        cmd.Parameters.AddWithValue("$tipo", articulo.Tipo.ToString().ToLowerInvariant());
        cmd.Parameters.AddWithValue("$titulo", articulo.Titulo);
        cmd.Parameters.AddWithValue("$anio", articulo.Anio);
        cmd.Parameters.AddWithValue("$fechaAdq", articulo.FechaAdquisicion.ToString("yyyy-MM-dd"));

        if (articulo is Libro libro)
        {
            cmd.Parameters.AddWithValue("$isbn", libro.Isbn10);
            cmd.Parameters.AddWithValue("$prestado", libro.Prestado ? 1 : 0);
            cmd.Parameters.AddWithValue("$inicio", DBNull.Value);
            cmd.Parameters.AddWithValue("$fin", DBNull.Value);
        }
        else
        {
            var audio = (Audiolibro)articulo;
            cmd.Parameters.AddWithValue("$isbn", DBNull.Value);
            cmd.Parameters.AddWithValue("$prestado", DBNull.Value);
            cmd.Parameters.AddWithValue("$inicio", audio.FechaInicioDisponibilidad.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("$fin", audio.FechaFinDisponibilidad.ToString("yyyy-MM-dd"));
        }

        cmd.ExecuteNonQuery();
    }

    public void EliminarArticulo(int id)
    {
        using var cmdVal = _conn.CreateCommand();
        cmdVal.CommandText = "DELETE FROM Valoraciones WHERE ArticuloId = $id";
        cmdVal.Parameters.AddWithValue("$id", id);
        cmdVal.ExecuteNonQuery();

        using var cmd = _conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Articulos WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    public List<Articulo> ObtenerArticulos()
    {
        var items = new List<Articulo>();

        using var cmd = _conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Articulos ORDER BY Titulo";
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            var tipo = rd.GetString(rd.GetOrdinal("Tipo"));
            Articulo art;
            if (tipo == "libro")
            {
                art = new Libro(
                    rd.GetString(rd.GetOrdinal("Titulo")),
                    rd.GetInt32(rd.GetOrdinal("Anio")),
                    DateTime.Parse(rd.GetString(rd.GetOrdinal("FechaAdquisicion"))),
                    rd.GetString(rd.GetOrdinal("Isbn10")),
                    rd.GetInt32(rd.GetOrdinal("Prestado")) == 1);
            }
            else
            {
                art = new Audiolibro(
                    rd.GetString(rd.GetOrdinal("Titulo")),
                    rd.GetInt32(rd.GetOrdinal("Anio")),
                    DateTime.Parse(rd.GetString(rd.GetOrdinal("FechaAdquisicion"))),
                    DateTime.Parse(rd.GetString(rd.GetOrdinal("FechaInicioDisponibilidad"))),
                    DateTime.Parse(rd.GetString(rd.GetOrdinal("FechaFinDisponibilidad"))));
            }

            art.Id = rd.GetInt32(rd.GetOrdinal("Id"));
            items.Add(art);
        }

        CargarValoraciones(items);
        return items;
    }

    public void InsertarValoracion(int articuloId, Valoracion valoracion)
    {
        using var cmd = _conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO Valoraciones (ArticuloId, Puntuacion, Comentario, PalabrasClave, IdentificadorUsuario)
VALUES ($articuloId, $puntuacion, $comentario, $palabrasClave, $usuario)";
        cmd.Parameters.AddWithValue("$articuloId", articuloId);
        cmd.Parameters.AddWithValue("$puntuacion", valoracion.Puntuacion);
        cmd.Parameters.AddWithValue("$comentario", (object?)valoracion.Comentario ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$palabrasClave", (object?)valoracion.PalabrasClave ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$usuario", valoracion.IdentificadorUsuario);
        cmd.ExecuteNonQuery();
    }

    public List<Valoracion> ObtenerValoraciones(int articuloId)
    {
        var list = new List<Valoracion>();
        using var cmd = _conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Valoraciones WHERE ArticuloId = $id ORDER BY Id DESC";
        cmd.Parameters.AddWithValue("$id", articuloId);
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            list.Add(new Valoracion
            {
                Id = rd.GetInt32(rd.GetOrdinal("Id")),
                ArticuloId = articuloId,
                Puntuacion = rd.GetInt32(rd.GetOrdinal("Puntuacion")),
                Comentario = rd.IsDBNull(rd.GetOrdinal("Comentario")) ? null : rd.GetString(rd.GetOrdinal("Comentario")),
                PalabrasClave = rd.IsDBNull(rd.GetOrdinal("PalabrasClave")) ? null : rd.GetString(rd.GetOrdinal("PalabrasClave")),
                IdentificadorUsuario = rd.GetString(rd.GetOrdinal("IdentificadorUsuario"))
            });
        }
        return list;
    }

    private void CargarValoraciones(List<Articulo> articulos)
    {
        foreach (var art in articulos.OfType<Valorable>())
        {
            var valoraciones = ObtenerValoraciones(art.Id);
            art.Valoraciones.Clear();
            art.Valoraciones.AddRange(valoraciones);
        }
    }
}
