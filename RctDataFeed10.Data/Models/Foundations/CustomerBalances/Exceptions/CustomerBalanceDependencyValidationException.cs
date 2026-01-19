// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.CustomerBalances.Exceptions;

public class CustomerBalanceDependencyValidationException : Xeption
{
    public CustomerBalanceDependencyValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}