using Microsoft.Extensions.DependencyInjection;
using RctDataFeed10.Data.Brokers.Apis;
using RctDataFeed10.Data.Brokers.DateTimes;
using RctDataFeed10.Data.Brokers.Loggings;
using RctDataFeed10.Data.Models.Settings;
using RctDataFeed10.Data.Services.Foundations.Customers;
using RctDataFeed10.Data.Services.Foundations.People;
using RctDataFeed10.Data.Services.Foundations.RegisteredUsers;
using RctDataFeed10.Data.Services.Foundations.Statuses;
using RctDataFeed10.Data.Services.Views;

namespace RctDataFeed10.Data.Services;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers data layer services and brokers.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="baseAddress">Optional API base address passed from host. If null we rely on Setting.</param>
    /// <returns></returns>
    public static IServiceCollection AddDataServices(this IServiceCollection services, Uri? baseAddress = null)
    {
        // Settings
        services.AddSingleton<Setting>();

        // HttpClient (scoped) with base address if provided
        services.AddHttpClient<IApiBroker, ApiBroker>(client =>
        {
            if (baseAddress is not null)
            {
                client.BaseAddress = baseAddress;
            }
        });

        // Brokers
        services.AddScoped<IDateTimeBroker, DateTimeBroker>();
        services.AddScoped<ILoggingBroker, LoggingBroker>();

        // Foundation Services
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IPersonService, PersonService>();
        services.AddScoped<IRegisteredUserViewService, RegisteredUserViewService>();
        services.AddScoped<IRegisteredUserService, RegisteredUserService>();
        services.AddScoped<IStatusService, StatusService>();

        return services;
    }
}
