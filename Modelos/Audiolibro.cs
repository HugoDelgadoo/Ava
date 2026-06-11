namespace AvaloniaExam.Models;

public sealed class Audiolibro : Valorable
{
    public Audiolibro(string titulo, int anio, DateTime fechaAdquisicion, DateTime fechaInicioDisponibilidad, DateTime fechaFinDisponibilidad)
        : base(titulo, anio, fechaAdquisicion)
    {
        if (fechaFinDisponibilidad.Date < fechaInicioDisponibilidad.Date)
            throw new ArgumentException("La fecha fin debe ser posterior o igual a la de inicio.");
        FechaInicioDisponibilidad = fechaInicioDisponibilidad.Date;
        FechaFinDisponibilidad = fechaFinDisponibilidad.Date;
    }

    public DateTime FechaInicioDisponibilidad { get; set; }
    public DateTime FechaFinDisponibilidad { get; set; }
    public bool DisponibleHoy => DateTime.Today >= FechaInicioDisponibilidad && DateTime.Today <= FechaFinDisponibilidad;
    public override TipoArticulo Tipo => TipoArticulo.Audiolibro;
}
