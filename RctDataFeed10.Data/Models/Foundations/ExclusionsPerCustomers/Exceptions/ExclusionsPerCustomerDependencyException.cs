// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.ExclusionsPerCustomers.Exceptions;

public class ExclusionsPerCustomerDependencyException : Xeption
{
    public ExclusionsPerCustomerDependencyException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}