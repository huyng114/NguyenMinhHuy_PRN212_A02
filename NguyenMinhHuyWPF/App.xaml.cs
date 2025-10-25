using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using System;
using System.Windows;
using DataAccess.Context; // nơi chứa FUMiniHotelContext
using Services;
using Repositories;

namespace NguyenMinhHuyWPF
{
    public partial class App : Application
    {
        public static ServiceProvider Services { get; private set; } = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            var cfg = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var sc = new ServiceCollection();

            // Đăng ký config để dùng ở toàn app
            sc.AddSingleton<IConfiguration>(cfg);

            // DbContext
            sc.AddSingleton<FUMiniHotelContext>();

            // Repositories (tạm thời chỉ vài cái, sau thêm tiếp)
            sc.AddSingleton<ICustomerRepository, CustomerRepository>();
            sc.AddSingleton<IRoomRepository, RoomRepository>();

            // Services
            sc.AddSingleton<IAuthService, AuthService>();
            sc.AddSingleton<ICustomerService, CustomerService>();
            sc.AddSingleton<IRoomService, RoomService>();

            Services = sc.BuildServiceProvider();

            base.OnStartup(e);
        }
    }
}
