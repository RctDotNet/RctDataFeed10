// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.WarpCategories.Exceptions;

public class InvalidWarpCategoryException : Xeption
{
    public InvalidWarpCategoryException(string message)
        : base(message)
    { }
}