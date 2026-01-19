// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.Customers.Exceptions;

public class CustomerDependencyException : Xeption
{
    public CustomerDependencyException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}