// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Views;

namespace RctDataFeed10.Data.Services.Views;

public partial interface IRegisteredUserViewService
{
    ValueTask<List<RegisteredUserView>> GetAllRegisteredUsersViewAsync();
    ValueTask<RegisteredUserView?> GetRegisteredUserViewByIdAsync(Guid ID);
    ValueTask<RegisteredUserView?> GetRegisteredUserViewByAccountNumberAsync(string accountNumber);
}
