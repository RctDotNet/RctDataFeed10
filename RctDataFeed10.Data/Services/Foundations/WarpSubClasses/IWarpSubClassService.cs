// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.WarpSubClasses;

namespace RctDataFeed10.Data.Services.Foundations.WarpSubClasses;

public partial interface IWarpSubClassService
{
    ValueTask<WarpSubClass> AddWarpSubClassAsync(WarpSubClass warpSubClass);
    ValueTask<WarpSubClass> GetWarpSubClassByIdAsync(Guid id);
    ValueTask<IQueryable<WarpSubClass>> GetAllWarpSubClassesAsync();
    ValueTask<WarpSubClass> ModifyWarpSubClassAsync(WarpSubClass warpSubClass);
    ValueTask<WarpSubClass> RemoveWarpSubClassByIdAsync(Guid id);
}
