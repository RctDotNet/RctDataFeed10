// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.ComponentModel.DataAnnotations;

namespace RctDataFeed10.Data.Models.Foundations.DataFeedAdmins;

public partial class DataFeedAdmin
{
    [Required] public Guid Id { get; set; }
    [MaxLength(96)][Required] public required string AdminUser { get; set; }
}
