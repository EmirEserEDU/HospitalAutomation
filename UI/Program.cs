using Microsoft.Extensions.DependencyInjection;
using UI.Forms;

using Business.Abstract;
using Business.Concrete;
using Business.Mapping;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework;
using UI.Pages;
using Core.Utilities.Mapping;
using UI.Factories;
using UI.Factories.Concrete;
using UI.Factories.Abstract;
using UI.Components;

namespace UI
{
    internal static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var services = new ServiceCollection();

            ConfigureServices(services);

            ServiceProvider = services.BuildServiceProvider();

            var loginForm = ServiceProvider.GetRequiredService<LoginForm>();

            Application.Run(loginForm);
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            // Forms Pages and Components
            services.AddTransient<MainForm>();
            services.AddTransient<MainPage>();

            services.AddTransient<LoginForm>();
            services.AddTransient<LoginPage>();

            services.AddTransient<PolyclinicsPage>();
            services.AddTransient<UsersPage>();

            services.AddTransient<PageHeader>();

            // Services and Data Access Layers
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserDal, EfUserDal>();

            services.AddScoped<IMappingService, MappingService>();

            // Factories
            services.AddScoped<IMainFormFactory, MainFormFactory>();
            services.AddScoped<IPolyclinicsPageFactory, PolyclinicsPageFactory>();
            services.AddScoped<IUsersPageFactory, UsersPageFactory>();
        }
    }
}