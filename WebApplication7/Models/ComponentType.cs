using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication7.Models;

[Table("ComponentType")]
public class ComponentType
{
    [Key]
    public int Id { get; set; }
    
    [MaxLength(30)]
    public string Abbreviation { get; set; } = string.Empty;
    
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;
    
    public IEnumerable<Component> Componetns { get; set; } = [];

} 
