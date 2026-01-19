// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.WarpSubClasses;

namespace RctDataFeed10.Data.Brokers.Apis
{
    public partial interface IApiBroker
    {
        ValueTask<WarpSubClass> PostWarpSubClassAsync(WarpSubClass warpSubClass);
        ValueTask<List<WarpSubClass>> GetAllWarpSubClassesAsync();
        ValueTask<WarpSubClass> GetWarpSubClassByIdAsync(Guid warpSubClassId);
        ValueTask<WarpSubClass> PutWarpSubClassAsync(WarpSubClass warpSubClass);
        ValueTask<WarpSubClass> DeleteWarpSubClassByIdAsync(Guid warpSubClassId);
    }
}
