// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.ExclusionsPerCustomers.Exceptions;

public class InvalidExclusionsPerCustomerException : Xeption
{
    public InvalidExclusionsPerCustomerException(string message)
        : base(message)
    { }
}