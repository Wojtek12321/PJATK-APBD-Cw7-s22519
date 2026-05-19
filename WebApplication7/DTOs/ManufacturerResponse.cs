using System.ComponentModel.DataAnnotations;

namespace WebApplication7.DTOs;

public record ManufacturerResponse(
    int Id,
    [MaxLength(30)] string Abbreviation,
    [MaxLength(300)] string FullName,
    DateOnly FoundationDate
);