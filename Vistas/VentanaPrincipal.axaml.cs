using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using AvaloniaExam.Controllers;
using AvaloniaExam.Models;
using System.Collections.ObjectModel;

namespace AvaloniaExam.Views;

public partial class MainWindow : Window
{
    private readonly CatalogoController _controller;
    private readonly ObservableCollection<ArticuloGridItem> _items = new();

    public MainWindow() : this(DesignTimeControllerFactory.Create())
    {
    }

    public MainWindow(CatalogoController controller)
    {
        InitializeComponent();
        _controller = controller;
        GridArticulos.ItemsSource = _items;
        CbTipoFiltro.SelectedIndex = 0;
        CargarGrid();
    }

    private void CargarGrid(IEnumerable<Articulo>? items = null)
    {
        _items.Clear();
        foreach (var art in (items ?? _controller.ObtenerTodos()))
            _items.Add(ArticuloGridItem.FromModel(art));
        TxtEstado.Text = $"Total registros: {_items.Count}";
    }

    private void Buscar_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            var tipo = (CbTipoFiltro.SelectedItem as ComboBoxItem)?.Content?.ToString();
            if (string.Equals(tipo, "Todos", StringComparison.OrdinalIgnoreCase)) tipo = null;
            var titulos = string.IsNullOrWhiteSpace(TxtBuscar.Text) ? null : new[] { TxtBuscar.Text };
            CargarGrid(_controller.BuscarItems(titulos, tipo));
        }
        catch (Exception ex)
        {
            TxtEstado.Text = ex.Message;
        }
    }

    private void Refrescar_Click(object? sender, RoutedEventArgs e)
    {
        TxtBuscar.Text = string.Empty;
        CbTipoFiltro.SelectedIndex = 0;
        CargarGrid();
    }

    private async void Crear_Click(object? sender, RoutedEventArgs e)
    {
        var dlg = new ArticuloDialog();
        var nuevo = await dlg.ShowDialog<Articulo?>(this);
        if (nuevo is null) return;

        try
        {
            _controller.CrearArticulo(nuevo);
            Refrescar_Click(sender, e);
            TxtEstado.Text = "Articulo creado.";
        }
        catch (Exception ex) { TxtEstado.Text = ex.Message; }
    }

    private async void Editar_Click(object? sender, RoutedEventArgs e)
    {
        var selected = GridArticulos.SelectedItem as ArticuloGridItem;
        if (selected is null) return;

        var current = _controller.ObtenerTodos().FirstOrDefault(a => a.Id == selected.Id);
        if (current is null) return;

        var dlg = new ArticuloDialog(current);
        var edited = await dlg.ShowDialog<Articulo?>(this);
        if (edited is null) return;

        try
        {
            edited.Id = current.Id;
            _controller.EditarArticulo(edited);
            Refrescar_Click(sender, e);
            TxtEstado.Text = "Articulo actualizado.";
        }
        catch (Exception ex) { TxtEstado.Text = ex.Message; }
    }

    private void Eliminar_Click(object? sender, RoutedEventArgs e)
    {
        var selected = GridArticulos.SelectedItem as ArticuloGridItem;
        if (selected is null) return;
        _controller.EliminarArticulo(selected.Id);
        Refrescar_Click(sender, e);
        TxtEstado.Text = "Articulo eliminado.";
    }

    private async void AnadirValoracion_Click(object? sender, RoutedEventArgs e)
    {
        var selected = GridArticulos.SelectedItem as ArticuloGridItem;
        if (selected is null) return;
        var dlg = new ValoracionDialog();
        var data = await dlg.ShowDialog<(int nota, string? comentario, string? claves, string usuario)?>(this);
        if (data is null) return;

        try
        {
            _controller.AnadirValoracion(selected.Id, data.Value.nota, data.Value.comentario, data.Value.claves, data.Value.usuario);
            Refrescar_Click(sender, e);
        }
        catch (Exception ex) { TxtEstado.Text = ex.Message; }
    }

    private async void VerValoraciones_Click(object? sender, RoutedEventArgs e)
    {
        var selected = GridArticulos.SelectedItem as ArticuloGridItem;
        if (selected is null) return;
        var vals = _controller.VerValoraciones(selected.Id);
        var text = vals.Count == 0
            ? "Sin valoraciones"
            : string.Join(Environment.NewLine, vals.Select(v => $"[{v.Puntuacion}] {v.IdentificadorUsuario} - {v.Comentario}"));

        var win = new Window { Title = "Valoraciones", Width = 550, Height = 350, Content = new TextBox { Text = text, AcceptsReturn = true, IsReadOnly = true } };
        await win.ShowDialog(this);
    }

    private async void ExportarCsv_Click(object? sender, RoutedEventArgs e)
    {
        var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            SuggestedFileName = "catalogo.csv",
            Title = "Exportar catalogo"
        });
        if (file is null) return;

        _controller.ExportarCsv(file.Path.LocalPath);
        TxtEstado.Text = "CSV exportado.";
    }

    private async void ImportarCsv_Click(object? sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Importar catalogo",
            AllowMultiple = false
        });
        var file = files.FirstOrDefault();
        if (file is null) return;

        _controller.ImportarCsv(file.Path.LocalPath);
        Refrescar_Click(sender, e);
        TxtEstado.Text = "CSV importado.";
    }
}
