// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.SubCategories.Exceptions;

public class InvalidSubCategoryException : Xeption
{
    public InvalidSubCategoryException(string message)
        : base(message)
    { }
}