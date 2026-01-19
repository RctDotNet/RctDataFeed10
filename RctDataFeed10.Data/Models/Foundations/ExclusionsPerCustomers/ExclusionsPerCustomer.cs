// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.ComponentModel.DataAnnotations;

namespace RctDataFeed10.Data.Models.Foundations.ExclusionsPerCustomers;

public partial class ExclusionsPerCustomer
{
    [Required] public int Id { get; set; }
    [MaxLength(8)][Required] public required string AccountNumber { get; set; }
    [MaxLength(50)][Required] public required string ProductLine { get; set; }
}
