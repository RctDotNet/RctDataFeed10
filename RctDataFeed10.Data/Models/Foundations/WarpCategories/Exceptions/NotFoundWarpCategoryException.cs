// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.WarpCategories.Exceptions;

public class NotFoundWarpCategoryException : Xeption
{
    public NotFoundWarpCategoryException(string message)
        : base(message)
    { }
}