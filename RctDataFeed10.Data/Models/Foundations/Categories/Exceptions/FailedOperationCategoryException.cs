// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.Categories.Exceptions;

public class FailedOperationCategoryException : Xeption
{
    public FailedOperationCategoryException(string message, Exception innerException)
        : base(message, innerException)
    { }
}