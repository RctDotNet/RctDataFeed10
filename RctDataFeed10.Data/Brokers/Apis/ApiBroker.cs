// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RESTFulSense.Clients;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial class ApiBroker : IApiBroker
    {
        private readonly HttpClient httpClient;
        private readonly RESTFulApiFactoryClient restClient;

        public ApiBroker(HttpClient httpClient)
        {
            // This HttpClient is the typed one from Program.cs with TokenAuthorizationHandler
            this.httpClient = httpClient;
            this.restClient = new RESTFulApiFactoryClient(httpClient);
        }

        private async ValueTask<T> GetAsync<T>(string relativeUrl) =>
            await this.restClient.GetContentAsync<T>(relativeUrl);

        private async ValueTask<T> PostAsync<T>(string relativeUrl, T content) =>
            await this.restClient.PostContentAsync<T>(relativeUrl, content);

        private async ValueTask<T> PutAsync<T>(string relativeUrl, T content) =>
            await this.restClient.PutContentAsync<T>(relativeUrl, content);

        private async ValueTask<T> DeleteAsync<T>(string relativeUrl) =>
            await this.restClient.DeleteContentAsync<T>(relativeUrl);


        //private IRESTFulApiFactoryClient GetApiClient(IConfiguration configuration)
        //{
        //    //string? baseAddress = configuration.GetSection("ApiConfigurations")["Url"];
        //    //string? baseAddress = configuration["AppSettings:ApiConfigurations:Url"];

        //    Setting appSetting = new Setting();
        //    string baseAddress = appSetting.Url;

        //    if (string.IsNullOrEmpty(baseAddress))
        //    {
        //        throw new InvalidOperationException("BaseAddress is not configured in the settings.");
        //    }

        //    var httpClient = new HttpClient
        //    {
        //        BaseAddress = new Uri(baseAddress)
        //    };
        //    return new RESTFulApiFactoryClient(httpClient);
        //}
    }
}