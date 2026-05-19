using System.ComponentModel.DataAnnotations;

namespace WebApplication7.DTOs;

public record ComponentResponse(
    [MaxLength(10)] string Code,
    [MaxLength(300)] string Name, 
    string Description,
    ManufacturerResponse Manufacturer,
    TypeResponse Type
);