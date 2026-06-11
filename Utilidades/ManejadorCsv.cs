using AvaloniaExam.Models;
using System.Text;

namespace AvaloniaExam.Utils;

public static class CsvManejador
{
    public static void Exportar(string ruta, IEnumerable<Articulo> articulos)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Tipo;Titulo;Anio;FechaAdquisicion;Isbn10;Prestado;FechaInicioDisponibilidad;FechaFinDisponibilidad;ValoracionMedia");

        foreach (var a in articulos)
        {
            if (a is Libro l)
            {
                sb.AppendLine($"libro;{l.Titulo};{l.Anio};{l.FechaAdquisicion:yyyy-MM-dd};{l.Isbn10};{l.Prestado};;;{l.ValoracionMedia:F2}");
            }
            else if (a is Audiolibro au)
            {
                sb.AppendLine($"audiolibro;{au.Titulo};{au.Anio};{au.FechaAdquisicion:yyyy-MM-dd};;;{au.FechaInicioDisponibilidad:yyyy-MM-dd};{au.FechaFinDisponibilidad:yyyy-MM-dd};{au.ValoracionMedia:F2}");
            }
        }

        File.WriteAllText(ruta, sb.ToString(), Encoding.UTF8);
    }

    public static List<Articulo> Importar(string ruta)
    {
        var list = new List<Articulo>();
        var lines = File.ReadAllLines(ruta).Skip(1);
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var p = line.Split(';');
            if (p[0] == "libro")
            {
                list.Add(new Libro(p[1], int.Parse(p[2]), DateTime.Parse(p[3]), p[4], bool.Parse(p[5])));
            }
            else
            {
                list.Add(new Audiolibro(p[1], int.Parse(p[2]), DateTime.Parse(p[3]), DateTime.Parse(p[6]), DateTime.Parse(p[7])));
            }
        }

        return list;
    }
}
