// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.RegisteredUsers;

namespace RctDataFeed10.Data.Services.Foundations.RegisteredUsers;

public partial interface IRegisteredUserService
{
    ValueTask<RegisteredUser> AddRegisteredUserAsync(RegisteredUser registeredUser);
    ValueTask<RegisteredUser> GetRegisteredUserByIdAsync(Guid id);
    ValueTask<IQueryable<RegisteredUser>> GetAllRegisteredUsersAsync();
    ValueTask<RegisteredUser> ModifyRegisteredUserAsync(RegisteredUser registeredUser);
    ValueTask<RegisteredUser> RemoveRegisteredUserByIdAsync(Guid id);
}
