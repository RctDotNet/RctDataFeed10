// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.ProductToExcludePerUserIds;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial class ApiBroker
    {
        private const string ProductToExcludePerUserIdsRelativeUrl = "api/productToExcludePerUserId";

        public async ValueTask<ProductToExcludePerUserId> PostProductToExcludePerUserIdAsync(ProductToExcludePerUserId productToExcludePerUserId) =>
            await this.PostAsync(ProductToExcludePerUserIdsRelativeUrl, productToExcludePerUserId);

        public async ValueTask<List<ProductToExcludePerUserId>> GetAllProductToExcludePerUserIdsAsync() =>
            await this.GetAsync<List<ProductToExcludePerUserId>>(ProductToExcludePerUserIdsRelativeUrl);

        public async ValueTask<ProductToExcludePerUserId> GetProductToExcludePerUserIdByIdAsync(Guid productToExcludePerUserIdId) =>
            await this.GetAsync<ProductToExcludePerUserId>($"{ProductToExcludePerUserIdsRelativeUrl}/{productToExcludePerUserIdId}");

        public async ValueTask<ProductToExcludePerUserId> PutProductToExcludePerUserIdAsync(ProductToExcludePerUserId productToExcludePerUserId) =>
            await this.PutAsync(ProductToExcludePerUserIdsRelativeUrl, productToExcludePerUserId);

        public async ValueTask<ProductToExcludePerUserId> DeleteProductToExcludePerUserIdByIdAsync(Guid productToExcludePerUserIdId) =>
            await this.DeleteAsync<ProductToExcludePerUserId>($"{ProductToExcludePerUserIdsRelativeUrl}/{productToExcludePerUserIdId}");
    }
}
