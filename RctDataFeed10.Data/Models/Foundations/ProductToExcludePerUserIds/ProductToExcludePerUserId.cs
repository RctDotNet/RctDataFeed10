// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.ComponentModel.DataAnnotations;

namespace RctDataFeed10.Data.Models.Foundations.ProductToExcludePerUserIds;

public partial class ProductToExcludePerUserId
{
    [Required] public Guid Id { get; set; }
    [Required] public Guid UserId { get; set; }
    [MaxLength(64)][Required] public required string Code { get; set; }
}
