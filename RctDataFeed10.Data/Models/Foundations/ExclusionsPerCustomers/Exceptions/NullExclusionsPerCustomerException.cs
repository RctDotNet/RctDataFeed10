// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.ExclusionsPerCustomers.Exceptions;

public class NullExclusionsPerCustomerException : Xeption
{
    public NullExclusionsPerCustomerException(string message)
        : base(message)
    { }
}