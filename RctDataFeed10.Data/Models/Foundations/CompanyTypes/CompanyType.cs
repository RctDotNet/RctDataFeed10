// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.ComponentModel.DataAnnotations;

namespace RctDataFeed10.Data.Models.Foundations.CompanyTypes;

public partial class CompanyType
{
    [Required] public Guid Id { get; set; }
    [MaxLength(50)][Required] public required string StudioId { get; set; }
    [MaxLength(50)][Required] public required string Description { get; set; }
}
