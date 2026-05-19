using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication7.Models;

[Table("ComponentManufacturer")]
public class ComponentManufacturer
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(30)]
    public string Abbreviation { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(300)]
    public string FullName { get; set; } = string.Empty;
    
    [Required]
    [Column(TypeName = "date")]
    public DateOnly FoundationDate { get; set; }
    
    
    public IEnumerable<Component> Componetns { get; set; } = [];

} 