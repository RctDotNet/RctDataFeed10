// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.ProductToExcludePerUserIds.Exceptions;

public class ProductToExcludePerUserIdValidationException : Xeption
{
    public ProductToExcludePerUserIdValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}