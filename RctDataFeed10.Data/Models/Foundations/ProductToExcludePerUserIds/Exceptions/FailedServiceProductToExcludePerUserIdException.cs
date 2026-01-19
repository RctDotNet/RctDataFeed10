// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.ProductToExcludePerUserIds.Exceptions;

public class FailedServiceProductToExcludePerUserIdException : Xeption
{
    public FailedServiceProductToExcludePerUserIdException(string message, Exception innerException)
        : base(message, innerException)
    { }
}