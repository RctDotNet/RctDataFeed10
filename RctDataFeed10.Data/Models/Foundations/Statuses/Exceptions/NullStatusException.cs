// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.Statuses.Exceptions;

public class NullStatusException : Xeption
{
    public NullStatusException(string message)
        : base(message)
    { }
}