// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.WarpSubClasses;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial class ApiBroker
    {
        private const string WarpSubClassesRelativeUrl = "api/warpSubClasses";

        public async ValueTask<WarpSubClass> PostWarpSubClassAsync(WarpSubClass warpSubClass) =>
            await this.PostAsync(WarpSubClassesRelativeUrl, warpSubClass);

        public async ValueTask<List<WarpSubClass>> GetAllWarpSubClassesAsync() =>
            await this.GetAsync<List<WarpSubClass>>(WarpSubClassesRelativeUrl);

        public async ValueTask<WarpSubClass> GetWarpSubClassByIdAsync(Guid warpSubClassId) =>
            await this.GetAsync<WarpSubClass>($"{WarpSubClassesRelativeUrl}/{warpSubClassId}");

        public async ValueTask<WarpSubClass> PutWarpSubClassAsync(WarpSubClass warpSubClass) =>
            await this.PutAsync(WarpSubClassesRelativeUrl, warpSubClass);

        public async ValueTask<WarpSubClass> DeleteWarpSubClassByIdAsync(Guid warpSubClassId) =>
            await this.DeleteAsync<WarpSubClass>($"{WarpSubClassesRelativeUrl}/{warpSubClassId}");
    }
}
