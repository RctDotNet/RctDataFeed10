// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.Categories.Exceptions;

public class CategoryServiceException : Xeption
{
    public CategoryServiceException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}