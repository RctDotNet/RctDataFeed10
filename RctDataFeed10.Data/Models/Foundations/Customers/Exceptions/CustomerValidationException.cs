// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.Customers.Exceptions;

public class CustomerValidationException : Xeption
{
    public CustomerValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}