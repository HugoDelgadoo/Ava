using AvaloniaExam.Utils;

namespace AvaloniaExam.Models;

public abstract class Articulo
{
    protected Articulo(string titulo, int anio, DateTime fechaAdquisicion)
    {
        Titulo = Validaciones.FormatearTitulo(titulo);
        Anio = Validaciones.ValidarAnio(anio);
        FechaAdquisicion = fechaAdquisicion.Date;
    }

    public int Id { get; set; }
    public string Titulo { get; set; }
    public int Anio { get; set; }
    public DateTime FechaAdquisicion { get; set; }
    public abstract TipoArticulo Tipo { get; }
}
