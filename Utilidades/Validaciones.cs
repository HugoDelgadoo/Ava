using AvaloniaExam.Models;
using System.Globalization;

namespace AvaloniaExam.Utils;

public static class Validaciones
{
    public static string FormatearTitulo(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            throw new ArgumentException("El título es obligatorio.");
        var limpio = texto.Trim();
        return char.ToUpper(limpio[0], CultureInfo.CurrentCulture) + limpio[1..];
    }

    public static int ValidarAnio(int anio)
    {
        var actual = DateTime.Now.Year;
        if (anio < 1500 || anio > actual)
            throw new ArgumentException($"El año debe estar entre 1500 y {actual}.");
        return anio;
    }

    public static bool ValidarIsbn(string isbn10)
    {
        if (string.IsNullOrWhiteSpace(isbn10) || isbn10.Length != 10 || !isbn10.All(char.IsDigit))
            return false;

        var suma = 0;
        for (int i = 0; i < 10; i++)
        {
            var digito = isbn10[i] - '0';
            suma += digito * (10 - i);
        }

        return suma % 11 == 0;
    }

    public static void ValidarPuntuacion(int nota)
    {
        if (nota < 0 || nota > 10)
            throw new ArgumentException("La nota debe estar entre 0 y 10.");
    }
}
