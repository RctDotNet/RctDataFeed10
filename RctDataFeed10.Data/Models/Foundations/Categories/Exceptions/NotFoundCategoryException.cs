// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.Categories.Exceptions;

public class NotFoundCategoryException : Xeption
{
    public NotFoundCategoryException(string message)
        : base(message)
    { }
}