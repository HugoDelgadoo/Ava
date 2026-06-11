using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using AvaloniaExam.Controllers;
using AvaloniaExam.Data;
using AvaloniaExam.Views;
using System;
using System.IO;

namespace AvaloniaExam;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var dbPath = Path.Combine(AppContext.BaseDirectory, "catalogo.db");
            var conn = DbInitializer.CrearConexionBd(dbPath);
            DbInitializer.InicializarBd(conn);
            var controller = new CatalogoController(conn);
            desktop.MainWindow = new MainWindow(controller);
        }

        base.OnFrameworkInitializationCompleted();
    }
}
