using System.ComponentModel.DataAnnotations;

namespace WebApplication7.DTOs;

public record PostResponse(
    int Id,
    [MaxLength(50)] string Name,
    float Weight,
    int Warranty,
    DateTime CreatedAt,
    int Stock
);