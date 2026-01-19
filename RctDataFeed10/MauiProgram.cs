using BlazorPro.BlazorSize;

using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.FluentUI.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components.Components.Tooltip;

using RctDataFeed10.Data.Brokers.Apis;
using RctDataFeed10.Data.Brokers.DateTimes;
using RctDataFeed10.Data.Brokers.Loggings;
using RctDataFeed10.Data.Models.Settings;
using RctDataFeed10.Data.Services.Foundations.Customers;
using RctDataFeed10.Data.Services.Foundations.DataFeedAdmins;
using RctDataFeed10.Data.Services.Foundations.DataFeedUsers;
using RctDataFeed10.Data.Services.Foundations.People;
using RctDataFeed10.Data.Services.Foundations.ProductLines;
using RctDataFeed10.Data.Services.Foundations.ProductLinesToExcludes;
using RctDataFeed10.Data.Services.Foundations.RegisteredUsers;
using RctDataFeed10.Data.Services.Foundations.Statuses;
using RctDataFeed10.Data.Services.Settings;
using RctDataFeed10.Data.Services.Views;
using RctDataFeed10.Services;
using RctDataFeed10.Shared.Services;

namespace RctDataFeed10
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            InteractiveRenderSettings.ConfigureBlazorHybridRenderModes();

            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddMauiBlazorWebView();
#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
#endif

            // Authorization (no AddCascadingAuthenticationState needed if provider registered)
            builder.Services.AddAuthorizationCore();
            builder.Services.AddSingleton<IGetCurrentUserService, GetCurrentUserService>();
            builder.Services.AddScoped<AuthenticationStateProvider, MsalAuthenticationStateProvider>();

            builder.Services.AddFluentUIComponents();
            builder.Services.AddScoped<ITooltipService, TooltipService>();
            builder.Services.AddScoped<IDialogService, DialogService>();

            builder.Services.AddSingleton<Setting>();
            builder.Services.AddSingleton<IFormFactor, FormFactor>();
            builder.Services.AddScoped<IResizeListener, ResizeListener>();

            builder.Services.AddSingleton<IPlatformAuthService, PlatformAuthService>();

            builder.Services.AddTransient<TokenAuthorizationHandler>();
            builder.Services.AddTransient<HttpLoggingHandler>();

            builder.Services.AddHttpClient<IApiBroker, ApiBroker>()
                .ConfigureHttpClient((sp, client) =>
                {
                    var setting = sp.GetRequiredService<Setting>();
                    if (!string.IsNullOrWhiteSpace(setting.Url) &&
                        Uri.TryCreate(setting.Url, UriKind.Absolute, out var baseUri))
                    {
                        client.BaseAddress = baseUri;
                    }
                    client.Timeout = TimeSpan.FromSeconds(100);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(
                        new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                })
                .AddHttpMessageHandler<TokenAuthorizationHandler>()
                .AddHttpMessageHandler<HttpLoggingHandler>();

            builder.Services.AddScoped<IDateTimeBroker, DateTimeBroker>();
            builder.Services.AddScoped<ILoggingBroker, LoggingBroker>();
            builder.Services.AddScoped<ICustomerService, CustomerService>();
            builder.Services.AddScoped<IPersonService, PersonService>();
            builder.Services.AddScoped<IRegisteredUserViewService, RegisteredUserViewService>();
            builder.Services.AddScoped<IRegisteredUserService, RegisteredUserService>();
            builder.Services.AddScoped<IStatusService, StatusService>();
            builder.Services.AddScoped<IProductLineService, ProductLineService>();
            builder.Services.AddScoped<IProductLinesToExcludeService, ProductLinesToExcludeService>();
            builder.Services.AddScoped<IDataFeedUserService, DataFeedUserService>();
            builder.Services.AddScoped<IDataFeedAdminService, DataFeedAdminService>();
            builder.Services.AddScoped<ExcelExportService>();
            builder.Services.AddScoped<IFileDownloadService, FileDownloadService>();
            builder.Services.AddSingleton<IUserBootstrapService, UserBootstrapService>();

            // Initialize Setting.Url if missing (no BuildServiceProvider call)
            builder.Services.PostConfigure<Setting>(s =>
            {
                if (string.IsNullOrWhiteSpace(s.Url))
                    s.Url = "https://localhost:63861/";
                //s.Url = "https://localhost:63861/";
            });

            return builder.Build();
        }
    }
}
