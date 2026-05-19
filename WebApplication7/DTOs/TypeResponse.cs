using System.ComponentModel.DataAnnotations;

namespace WebApplication7.DTOs;

public record TypeResponse(
    int Id,
    [MaxLength(30)]string Abbreviation,
    [MaxLength(160)]string Name
);