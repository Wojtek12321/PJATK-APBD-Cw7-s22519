using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication7.Models;

[Table("Component")]
public class Component
{
    [Key]
    [StringLength(10)]
    [Column(TypeName = "char(10)")]
    public string Code { get; set; } = String.Empty;
    
    [MaxLength(300)]
    public string Name { get; set; } = string.Empty;
    
    [Column(TypeName = "nvarchar(max)")]
    public string Description { get; set; } = string.Empty;
    
    public int ComponentManufacturedId { get; set; }
    
    public int ComponentTypeId { get; set; }
    
    [ForeignKey(nameof(ComponentManufacturedId))]
    public ComponentManufacturer ComponentManufacturer { get; set; } = null!;
    
    [ForeignKey(nameof(ComponentTypeId))]
    public ComponentType ComponentType { get; set; } = null!;
    
    public IEnumerable<PCComponent> PCComponents { get; set; } = [];
}