// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.Categories.Exceptions;

public class InvalidCategoryException : Xeption
{
    public InvalidCategoryException(string message)
        : base(message)
    { }
}