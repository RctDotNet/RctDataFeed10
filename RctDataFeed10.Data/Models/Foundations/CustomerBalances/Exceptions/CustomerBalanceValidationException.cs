// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.CustomerBalances.Exceptions;

public class CustomerBalanceValidationException : Xeption
{
    public CustomerBalanceValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}