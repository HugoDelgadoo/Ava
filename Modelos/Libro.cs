using AvaloniaExam.Utils;

namespace AvaloniaExam.Models;

public sealed class Libro : Prestable
{
    public Libro(string titulo, int anio, DateTime fechaAdquisicion, string isbn10, bool prestado = false)
        : base(titulo, anio, fechaAdquisicion, prestado)
    {
        if (!Validaciones.ValidarIsbn(isbn10))
            throw new ArgumentException("ISBN-10 inválido.");
        Isbn10 = isbn10;
    }

    public string Isbn10 { get; set; }
    public override TipoArticulo Tipo => TipoArticulo.Libro;
}
