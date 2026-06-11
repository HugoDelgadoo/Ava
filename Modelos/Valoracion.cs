namespace AvaloniaExam.Models;

public sealed class Valoracion
{
    public int Id { get; set; }
    public int ArticuloId { get; set; }
    public int Puntuacion { get; set; }
    public string? Comentario { get; set; }
    public string? PalabrasClave { get; set; }
    public string IdentificadorUsuario { get; set; } = string.Empty;
}
