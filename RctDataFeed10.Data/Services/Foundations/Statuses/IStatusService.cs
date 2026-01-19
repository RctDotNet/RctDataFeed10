// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.Statuses;

namespace RctDataFeed10.Data.Services.Foundations.Statuses;

public partial interface IStatusService
{
    ValueTask<Status> AddStatusAsync(Status status);
    ValueTask<Status> GetStatusByIdAsync(Guid id);
    ValueTask<IQueryable<Status>> GetAllStatusesAsync();
    ValueTask<Status> ModifyStatusAsync(Status status);
    ValueTask<Status> RemoveStatusByIdAsync(Guid id);
}
