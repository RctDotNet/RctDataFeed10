// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.Customers.Exceptions;

public class NotFoundCustomerException : Xeption
{
    public NotFoundCustomerException(string message)
        : base(message) { }
}