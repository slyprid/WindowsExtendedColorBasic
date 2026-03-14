using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using System;
using WindowsExtendedColorBasic.Core.Basic;
using WindowsExtendedColorBasic.Core.Console;
using WindowsExtendedColorBasic.Core.Graphics;
using WindowsExtendedColorBasic.Services;
using WindowsExtendedColorBasic.Views;

namespace WindowsExtendedColorBasic
{
    public partial class App : Application
    {
        public static IServiceProvider? Services { get; private set; }
        public static T GetService<T>() where T : notnull => (T)Services.GetRequiredService(typeof(T));

        private Window? _window;

        public App()
        {
            InitializeComponent();
            Services = ConfigureServices();
        }

        private static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();
                        
            // Core services
            services.AddSingleton<IConsoleSink, ConsoleBuffer>();
            services.AddSingleton<IGraphicsDevice, GraphicsDevice>();
            services.AddSingleton<IBasicInterpreter, BasicInterpreter>();

            // Windows / app services
            services.AddSingleton<MainWindow>();

            // App services (add your own later)
            services.AddSingleton<ILogService, LogService>();

            // ViewModels
            services.AddTransient<ViewModels.MainViewModel>();

            // Views (optional; many prefer not to register pages)
            //services.AddTransient<Views.ExportPage>();

            return services.BuildServiceProvider();
        }

        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            _window = new MainWindow();
            _window.Activate();
        }
    }
}
