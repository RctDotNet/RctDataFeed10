// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.ProductToExcludes;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial class ApiBroker
    {
        private const string ProductToExcludesRelativeUrl = "api/productToExclude";

        public async ValueTask<ProductToExclude> PostProductToExcludeAsync(ProductToExclude productToExclude) =>
            await this.PostAsync(ProductToExcludesRelativeUrl, productToExclude);

        public async ValueTask<List<ProductToExclude>> GetAllProductToExcludesAsync() =>
            await this.GetAsync<List<ProductToExclude>>(ProductToExcludesRelativeUrl);

        public async ValueTask<ProductToExclude> GetProductToExcludeByIdAsync(Guid productToExcludeId) =>
            await this.GetAsync<ProductToExclude>($"{ProductToExcludesRelativeUrl}/{productToExcludeId}");

        public async ValueTask<ProductToExclude> PutProductToExcludeAsync(ProductToExclude productToExclude) =>
            await this.PutAsync(ProductToExcludesRelativeUrl, productToExclude);

        public async ValueTask<ProductToExclude> DeleteProductToExcludeByIdAsync(Guid productToExcludeId) =>
            await this.DeleteAsync<ProductToExclude>($"{ProductToExcludesRelativeUrl}/{productToExcludeId}");
    }
}
