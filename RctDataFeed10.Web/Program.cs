using BlazorPro.BlazorSize;

using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.FluentUI.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components.Components.Tooltip;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.UI;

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
using RctDataFeed10.Shared.Services;
using RctDataFeed10.Web.Services;

using WebFileDownloadService = RctDataFeed10.Web.Services.FileDownloadService;
using WebFormFactor = RctDataFeed10.Web.Services.FormFactor;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
    .AddEnvironmentVariables();

var azureAdSection = builder.Configuration.GetSection("AzureAd");
if (string.IsNullOrWhiteSpace(azureAdSection["ClientId"]))
{
    throw new InvalidOperationException("AzureAd:ClientId is missing from configuration.");
}

var apiScope = "api://c02ee8a1-c0f0-4bc0-8962-16844decc433/API.Access";
var graphScope = "User.Read";

builder.Services
    .AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApp(options =>
    {
        builder.Configuration.Bind("AzureAd", options);
    })
    .EnableTokenAcquisitionToCallDownstreamApi(new[] { apiScope, graphScope })
    .AddInMemoryTokenCaches();

builder.Services.AddAuthorization();

builder.Services.AddControllersWithViews()
    .AddMicrosoftIdentityUI();

builder.Services.AddFluentUIComponents();
builder.Services.AddScoped<ITooltipService, TooltipService>();
builder.Services.AddScoped<IDialogService, DialogService>(); // ADDED registration for dialog service

builder.Services.AddResizeListener();
builder.Services.AddSingleton<IFormFactor, WebFormFactor>();

builder.Services.AddSingleton<Setting>();

builder.Services.AddScoped<ExcelExportService>();
builder.Services.AddScoped<IFileDownloadService, WebFileDownloadService>();

builder.Services.AddScoped<IGetCurrentUserService, RctDataFeed10.Web.Services.GetCurrentUserService>();
builder.Services.AddScoped<IPlatformAuthService, WebPlatformAuthService>();
builder.Services.AddScoped<IUserBootstrapService, WebUserBootstrapService>();

// Register custom AuthenticationStateProvider for Blazor components
builder.Services.AddScoped<AuthenticationStateProvider, WebAuthenticationStateProvider>();
builder.Services.AddHttpContextAccessor();

builder.Services.AddTransient<TokenAuthorizationHandler>();
builder.Services.AddTransient<HttpLoggingHandler>();

builder.Services.AddHttpClient<IApiBroker, ApiBroker>()
    .ConfigureHttpClient((sp, client) =>
    {
        var appSetting = sp.GetRequiredService<Setting>();
        if (Uri.TryCreate(appSetting.Url, UriKind.Absolute, out var baseUri))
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

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", b => b.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents(options =>
    {
        options.DetailedErrors = true;
    });

builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

// Middleware to populate CurrentUser from HttpContext for authenticated requests
app.Use(async (context, next) =>
{
    if (context.User?.Identity?.IsAuthenticated == true)
    {
        // Get services from request scope
        var platformAuth = context.RequestServices.GetService<IPlatformAuthService>();
        var currentUserService = context.RequestServices.GetService<IGetCurrentUserService>();
        var userBootstrap = context.RequestServices.GetService<IUserBootstrapService>();

        if (platformAuth != null && currentUserService != null)
        {
            // Populate from claims if CurrentUser is empty
            if (string.IsNullOrWhiteSpace(currentUserService.Current.DisplayName))
            {
                platformAuth.PopulateFromClaims(context.User);
            }

            // Always try to load full profile from Graph (including photo) if not already loaded
            if (userBootstrap != null && currentUserService.Current.PhotoBytes == null)
            {
                try
                {
                    await userBootstrap.EnsureUserLoadedAsync(context.RequestAborted);
                }
                catch
                {
                    // Swallow errors - user data from claims is sufficient
                }
            }
        }
    }

    await next();
});

app.UseAntiforgery();

app.MapControllers();
app.MapRazorComponents<RctDataFeed10.Web.Components.App>()
 .AddInteractiveServerRenderMode()
 .AddAdditionalAssemblies(typeof(RctDataFeed10.Shared.Services.ISharedStateService).Assembly);

app.Run();
