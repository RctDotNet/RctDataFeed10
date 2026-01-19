// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.SubCategories.Exceptions;

public class NotFoundSubCategoryException : Xeption
{
    public NotFoundSubCategoryException(string message)
        : base(message)
    { }
}