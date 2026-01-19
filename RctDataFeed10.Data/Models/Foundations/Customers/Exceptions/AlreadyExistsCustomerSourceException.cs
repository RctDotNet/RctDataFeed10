// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.Collections;

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.Customers.Exceptions;

public class AlreadyExistsCustomerException : Xeption
{
    public AlreadyExistsCustomerException(string message, Exception innerException, IDictionary data)
        : base(message, innerException, data)
    { }
}