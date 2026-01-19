// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.DataFeedAdmins;

namespace RctDataFeed10.Data.Services.Foundations.DataFeedAdmins;

public partial interface IDataFeedAdminService
{
    ValueTask<DataFeedAdmin> AddDataFeedAdminAsync(DataFeedAdmin dataFeedAdmin);
    ValueTask<DataFeedAdmin> GetDataFeedAdminByIdAsync(Guid id);
    ValueTask<IQueryable<DataFeedAdmin>> GetAllDataFeedAdminsAsync();
    ValueTask<DataFeedAdmin> ModifyDataFeedAdminAsync(DataFeedAdmin dataFeedAdmin);
    ValueTask<DataFeedAdmin> RemoveDataFeedAdminByIdAsync(Guid id);
}
