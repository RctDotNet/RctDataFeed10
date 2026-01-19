// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Data.Models.Foundations.Pillars.Exceptions;

public class NotFoundPillarException : Xeption
{
    public NotFoundPillarException(string message)
        : base(message)
    { }
}