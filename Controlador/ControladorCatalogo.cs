using AvaloniaExam.Data;
using AvaloniaExam.Models;
using AvaloniaExam.Utils;
using Microsoft.Data.Sqlite;

namespace AvaloniaExam.Controllers;

public sealed class CatalogoController
{
    private readonly CatalogoRepository _repo;

    public CatalogoController(SqliteConnection conn) => _repo = new CatalogoRepository(conn);

    public List<Articulo> ObtenerTodos() => _repo.ObtenerArticulos();

    public List<Articulo> BuscarItems(IEnumerable<string>? titulos = null, string? tipo = null, int? anio = null, bool? disponible = null)
    {
        var items = _repo.ObtenerArticulos().AsEnumerable();

        if (titulos is not null && titulos.Any())
        {
            var t = titulos.Select(x => x.Trim()).Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
            if (t.Count > 0)
                items = items.Where(i => t.Any(q => i.Titulo.Contains(q, StringComparison.OrdinalIgnoreCase)));
        }

        if (!string.IsNullOrWhiteSpace(tipo))
            items = items.Where(i => i.Tipo.ToString().Equals(tipo, StringComparison.OrdinalIgnoreCase));

        if (anio.HasValue)
            items = items.Where(i => i.Anio == anio.Value);

        if (disponible.HasValue)
        {
            items = items.Where(i => i switch
            {
                Libro l => disponible.Value ? !l.Prestado : l.Prestado,
                Audiolibro a => disponible.Value ? a.DisponibleHoy : !a.DisponibleHoy,
                _ => true
            });
        }

        return items.ToList();
    }

    public int CrearArticulo(Articulo articulo) => _repo.InsertarArticulo(articulo);

    public void EditarArticulo(Articulo articulo) => _repo.ActualizarArticulo(articulo);

    public void EliminarArticulo(int id) => _repo.EliminarArticulo(id);

    public void AnadirValoracion(int articuloId, int puntuacion, string? comentario, string? palabrasClave, string identificadorUsuario)
    {
        Validaciones.ValidarPuntuacion(puntuacion);
        var val = new Valoracion
        {
            ArticuloId = articuloId,
            Puntuacion = puntuacion,
            Comentario = comentario,
            PalabrasClave = palabrasClave,
            IdentificadorUsuario = identificadorUsuario
        };
        _repo.InsertarValoracion(articuloId, val);
    }

    public List<Valoracion> VerValoraciones(int articuloId) => _repo.ObtenerValoraciones(articuloId);

    public void ExportarCsv(string ruta) => CsvManejador.Exportar(ruta, _repo.ObtenerArticulos());

    public void ImportarCsv(string ruta)
    {
        var articulos = CsvManejador.Importar(ruta);
        foreach (var a in articulos)
            _repo.InsertarArticulo(a);
    }
}
