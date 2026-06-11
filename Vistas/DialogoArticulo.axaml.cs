using Avalonia.Controls;
using Avalonia.Interactivity;
using AvaloniaExam.Models;

namespace AvaloniaExam.Views;

public partial class ArticuloDialog : Window
{
    public ArticuloDialog()
    {
        InitializeComponent();
        TxtFechaAdq.Text = DateTime.Today.ToString("yyyy-MM-dd");
        TxtInicioDisp.Text = DateTime.Today.ToString("yyyy-MM-dd");
        TxtFinDisp.Text = DateTime.Today.AddMonths(1).ToString("yyyy-MM-dd");
    }

    public ArticuloDialog(Articulo art) : this()
    {
        TxtTitulo.Text = art.Titulo;
        TxtAnio.Text = art.Anio.ToString();
        TxtFechaAdq.Text = art.FechaAdquisicion.ToString("yyyy-MM-dd");

        if (art is Libro l)
        {
            CbTipo.SelectedIndex = 0;
            TxtIsbn.Text = l.Isbn10;
            ChkPrestado.IsChecked = l.Prestado;
        }
        else if (art is Audiolibro a)
        {
            CbTipo.SelectedIndex = 1;
            TxtInicioDisp.Text = a.FechaInicioDisponibilidad.ToString("yyyy-MM-dd");
            TxtFinDisp.Text = a.FechaFinDisponibilidad.ToString("yyyy-MM-dd");
        }
    }

    private void Guardar_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            var tipo = (CbTipo.SelectedItem as ComboBoxItem)?.Content?.ToString();
            var titulo = TxtTitulo.Text ?? string.Empty;
            var anio = int.Parse(TxtAnio.Text ?? "0");
            var fechaAdq = DateTime.Parse(TxtFechaAdq.Text ?? string.Empty);

            Articulo art = tipo == "Libro"
                ? new Libro(titulo, anio, fechaAdq, TxtIsbn.Text ?? string.Empty, ChkPrestado.IsChecked == true)
                : new Audiolibro(titulo, anio, fechaAdq, DateTime.Parse(TxtInicioDisp.Text ?? string.Empty), DateTime.Parse(TxtFinDisp.Text ?? string.Empty));

            Close(art);
        }
        catch (Exception ex)
        {
            TxtError.Text = ex.Message;
        }
    }

    private void Cancelar_Click(object? sender, RoutedEventArgs e) => Close(null);
}
