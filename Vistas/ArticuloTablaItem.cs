using AvaloniaExam.Models;

namespace AvaloniaExam.Views;

public sealed class ArticuloGridItem
{
    public int Id { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public int Anio { get; set; }
    public string FechaAdquisicion { get; set; } = string.Empty;
    public string Disponible { get; set; } = string.Empty;
    public string ValoracionMedia { get; set; } = "0.00";

    public static ArticuloGridItem FromModel(Articulo a)
    {
        var disponible = a switch
        {
            Libro l => l.Prestado ? "No" : "Sí",
            Audiolibro au => au.DisponibleHoy ? "Sí" : "No",
            _ => "N/A"
        };

        var media = a is Valorable v ? v.ValoracionMedia.ToString("F2") : "0.00";

        return new ArticuloGridItem
        {
            Id = a.Id,
            Tipo = a.Tipo.ToString(),
            Titulo = a.Titulo,
            Anio = a.Anio,
            FechaAdquisicion = a.FechaAdquisicion.ToString("yyyy-MM-dd"),
            Disponible = disponible,
            ValoracionMedia = media
        };
    }
}
