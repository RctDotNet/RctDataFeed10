// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.SubCategories.Exceptions;

public class LockedSubCategoryException : Xeption
{
    public LockedSubCategoryException(string message, Exception innerException)
        : base(message, innerException)
    { }
}