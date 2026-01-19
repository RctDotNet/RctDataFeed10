// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.WarpSubCategories.Exceptions;

public class InvalidWarpSubCategoryException : Xeption
{
    public InvalidWarpSubCategoryException(string message)
        : base(message)
    { }
}