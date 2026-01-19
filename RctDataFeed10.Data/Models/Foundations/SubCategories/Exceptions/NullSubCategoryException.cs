// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.SubCategories.Exceptions;

public class NullSubCategoryException : Xeption
{
    public NullSubCategoryException(string message)
        : base(message)
    { }
}