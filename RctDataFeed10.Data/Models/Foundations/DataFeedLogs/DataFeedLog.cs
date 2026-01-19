// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.ComponentModel.DataAnnotations;

namespace RctDataFeed10.Data.Models.Foundations.DataFeedLogs;

public partial class DataFeedLog
{
    [Required] public Guid Id { get; set; }
    [Required] public Guid UserId { get; set; }
    [Required] public DateTimeOffset DateCreated { get; set; }
    [MaxLength(50)][Required] public required string Output { get; set; }
    [MaxLength(50)][Required] public required string Action { get; set; }
}
