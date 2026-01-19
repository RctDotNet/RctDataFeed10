// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.Collections;

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.WarpSubClasses.Exceptions;

public class AlreadyExistsWarpSubClassException : Xeption
{
    public AlreadyExistsWarpSubClassException(string message, Exception innerException, IDictionary data)
        : base(message, innerException, data)
    { }
}