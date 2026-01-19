// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.Categories.Exceptions;

public class NullCategoryException : Xeption
{
    public NullCategoryException(string message)
        : base(message)
    { }
}