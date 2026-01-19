// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.CustomerBalances.Exceptions;

public class NotFoundCustomerBalanceException : Xeption
{
    public NotFoundCustomerBalanceException(string message)
        : base(message) { }
}