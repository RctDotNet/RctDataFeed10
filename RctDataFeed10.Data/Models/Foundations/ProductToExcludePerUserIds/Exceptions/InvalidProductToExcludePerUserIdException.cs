// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.ProductToExcludePerUserIds.Exceptions;

public class InvalidProductToExcludePerUserIdException : Xeption
{
    public InvalidProductToExcludePerUserIdException(string message)
        : base(message)
    { }
}