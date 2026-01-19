// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.Pillars.Exceptions;

public class InvalidPillarException : Xeption
{
    public InvalidPillarException(string message)
        : base(message)
    { }
}