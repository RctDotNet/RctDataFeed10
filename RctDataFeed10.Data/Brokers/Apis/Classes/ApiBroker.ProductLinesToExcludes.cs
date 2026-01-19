// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.ProductLinesToExcludes;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial class ApiBroker
    {
        private const string ProductLinesToExcludesRelativeUrl = "api/ProductLinesToExcludes";

        public async ValueTask<ProductLinesToExclude> PostProductLinesToExcludeAsync(ProductLinesToExclude productLinesToExclude) =>
            await this.PostAsync(ProductLinesToExcludesRelativeUrl, productLinesToExclude);

        public async ValueTask<List<ProductLinesToExclude>> GetAllProductLinesToExcludesAsync() =>
            await this.GetAsync<List<ProductLinesToExclude>>(ProductLinesToExcludesRelativeUrl);

        public async ValueTask<ProductLinesToExclude> GetProductLinesToExcludeByIdAsync(Guid productLinesToExcludeId) =>
            await this.GetAsync<ProductLinesToExclude>($"{ProductLinesToExcludesRelativeUrl}/{productLinesToExcludeId}");

        public async ValueTask<ProductLinesToExclude> PutProductLinesToExcludeAsync(ProductLinesToExclude productLinesToExclude) =>
            await this.PutAsync(ProductLinesToExcludesRelativeUrl, productLinesToExclude);

        public async ValueTask<ProductLinesToExclude> DeleteProductLinesToExcludeByIdAsync(Guid productLinesToExcludeId) =>
            await this.DeleteAsync<ProductLinesToExclude>($"{ProductLinesToExcludesRelativeUrl}/{productLinesToExcludeId}");
    }
}
