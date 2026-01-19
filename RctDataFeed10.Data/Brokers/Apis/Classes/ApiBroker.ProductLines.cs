// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.ProductLines;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial class ApiBroker
    {
        private const string ProductLinesRelativeUrl = "api/productLines";

        public async ValueTask<ProductLine> PostProductLineAsync(ProductLine productLine) =>
            await this.PostAsync(ProductLinesRelativeUrl, productLine);

        public async ValueTask<List<ProductLine>> GetAllProductLinesAsync() =>
            await this.GetAsync<List<ProductLine>>(ProductLinesRelativeUrl);

        public async ValueTask<ProductLine> GetProductLineByIdAsync(Guid productLineId) =>
            await this.GetAsync<ProductLine>($"{ProductLinesRelativeUrl}/{productLineId}");

        public async ValueTask<ProductLine> PutProductLineAsync(ProductLine productLine) =>
            await this.PutAsync(ProductLinesRelativeUrl, productLine);

        public async ValueTask<ProductLine> DeleteProductLineByIdAsync(Guid productLineId) =>
            await this.DeleteAsync<ProductLine>($"{ProductLinesRelativeUrl}/{productLineId}");
    }
}
