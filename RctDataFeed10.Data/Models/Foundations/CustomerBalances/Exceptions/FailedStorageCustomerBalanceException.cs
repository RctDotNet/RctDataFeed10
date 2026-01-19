// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.CustomerBalances.Exceptions;

public class FailedStorageCustomerBalanceException : Xeption
{
    public FailedStorageCustomerBalanceException(string message, Exception innerException)
        : base(message, innerException)
    { }
}