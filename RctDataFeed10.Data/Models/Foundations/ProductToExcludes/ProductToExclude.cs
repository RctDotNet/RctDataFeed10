// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.ComponentModel.DataAnnotations;

namespace RctDataFeed10.Data.Models.Foundations.ProductToExcludes;

public partial class ProductToExclude
{
    [Required] public Guid Id { get; set; }
    [MaxLength(64)][Required] public required string Code { get; set; }
}
