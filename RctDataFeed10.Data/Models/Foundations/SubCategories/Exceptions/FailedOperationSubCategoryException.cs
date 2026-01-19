// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.SubCategories.Exceptions;

public class FailedOperationSubCategoryException : Xeption
{
    public FailedOperationSubCategoryException(string message, Exception innerException)
        : base(message, innerException)
    { }
}