// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.WarpSubCategories.Exceptions;

public class LockedWarpSubCategoryException : Xeption
{
    public LockedWarpSubCategoryException(string message, Exception innerException)
        : base(message, innerException)
    { }
}