// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.Customers.Exceptions;

public class FailedStorageCustomerException : Xeption
{
    public FailedStorageCustomerException(string message, Exception innerException)
        : base(message, innerException)
    { }
}