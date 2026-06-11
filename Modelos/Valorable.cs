using AvaloniaExam.Utils;

namespace AvaloniaExam.Models;

public abstract class Valorable : Articulo
{
    protected Valorable(string titulo, int anio, DateTime fechaAdquisicion)
        : base(titulo, anio, fechaAdquisicion)
    {
    }

    public List<Valoracion> Valoraciones { get; } = new();
    public double ValoracionMedia => Valoraciones.Count == 0 ? 0 : Valoraciones.Average(v => v.Puntuacion);

    public void AnadirValoracion(int puntuacion, string? comentario, string? palabrasClave, string identificadorUsuario)
    {
        Validaciones.ValidarPuntuacion(puntuacion);
        if (string.IsNullOrWhiteSpace(identificadorUsuario))
            throw new ArgumentException("El identificador de usuario es obligatorio.");

        Valoraciones.Add(new Valoracion
        {
            Puntuacion = puntuacion,
            Comentario = comentario,
            PalabrasClave = palabrasClave,
            IdentificadorUsuario = identificadorUsuario.Trim()
        });
    }
}
