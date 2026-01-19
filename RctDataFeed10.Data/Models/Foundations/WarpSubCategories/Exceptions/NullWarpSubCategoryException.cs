// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.WarpSubCategories.Exceptions;

public class NullWarpSubCategoryException : Xeption
{
    public NullWarpSubCategoryException(string message)
        : base(message)
    { }
}