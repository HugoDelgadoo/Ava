using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AvaloniaExam.Views;

public partial class ValoracionDialog : Window
{
    public ValoracionDialog() => InitializeComponent();

    private void Guardar_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            var nota = int.Parse(TxtNota.Text ?? "0");
            var usuario = TxtUsuario.Text ?? string.Empty;
            Close((nota, TxtComentario.Text, TxtClaves.Text, usuario));
        }
        catch (Exception ex)
        {
            TxtError.Text = ex.Message;
        }
    }

    private void Cancelar_Click(object? sender, RoutedEventArgs e) => Close(null);
}
