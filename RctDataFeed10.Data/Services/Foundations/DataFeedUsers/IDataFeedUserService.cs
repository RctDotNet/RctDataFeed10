// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.DataFeedUsers;

namespace RctDataFeed10.Data.Services.Foundations.DataFeedUsers;

public partial interface IDataFeedUserService
{
    ValueTask<DataFeedUser> AddDataFeedUserAsync(DataFeedUser dataFeedUser);
    ValueTask<DataFeedUser> GetDataFeedUserByIdAsync(Guid id);
    ValueTask<IQueryable<DataFeedUser>> GetAllDataFeedUsersAsync();
    ValueTask<DataFeedUser> ModifyDataFeedUserAsync(DataFeedUser dataFeedUser);
    ValueTask<DataFeedUser> RemoveDataFeedUserByIdAsync(Guid id);
}
