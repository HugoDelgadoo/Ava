namespace AvaloniaExam.Models;

public abstract class Prestable : Valorable
{
    protected Prestable(string titulo, int anio, DateTime fechaAdquisicion, bool prestado)
        : base(titulo, anio, fechaAdquisicion)
    {
        Prestado = prestado;
    }

    public static int MaxDiasPrestamo { get; set; } = 31;
    public bool Prestado { get; set; }
}
