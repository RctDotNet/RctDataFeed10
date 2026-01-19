// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.SubCategories.Exceptions;

public class SubCategoryDependencyException : Xeption
{
    public SubCategoryDependencyException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}