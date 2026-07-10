using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using RKCheckList.Services;
using RolandK.AvaloniaExtensions.DependencyInjection;

namespace RKCheckList;

public partial class App : Application
{
    public App()
    {
        var feature = this.TryGetFeature<IActivatableLifetime>();
        if (feature is not null)
        {
            feature.Activated += OnActivated;
        }
    }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private async void OnActivated(object? sender, ActivatedEventArgs e)
    {
        if ((e.Kind == ActivationKind.File) &&
            (e is FileActivatedEventArgs fileActivatedEventArgs))
        {
            if (fileActivatedEventArgs.Files.Count == 0)
            {
                return;
            }

            try
            {
                var fileUrl = fileActivatedEventArgs.Files.First().Path;
                var filePath = HttpUtility.UrlDecode(fileUrl.AbsolutePath);
                if (!File.Exists(filePath))
                {
                    return;
                }
             
                var serviceProvider = this.GetServiceProvider();
                var srvArgumentsContainer = serviceProvider.GetRequiredService<IRKCheckListArgumentsContainer>();

                srvArgumentsContainer.NotifyFileOpened(filePath);
            }
            catch
            {
                // Nothing we can do here
            }
        }
    }
    
    public override void OnFrameworkInitializationCompleted()
    {
        if (this.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }
}