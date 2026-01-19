// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.ExclusionsPerCustomers.Exceptions;

public class FailedOperationExclusionsPerCustomerException : Xeption
{
    public FailedOperationExclusionsPerCustomerException(string message, Exception innerException)
        : base(message, innerException)
    { }
}