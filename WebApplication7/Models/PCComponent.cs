using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebApplication7.Models;

[Table("PCComponent"), PrimaryKey(nameof(PCId), nameof(ComponentCode))]
public class PCComponent
{
    public int PCId { get; set; }
    
    [StringLength(10)]
    [Column(TypeName = "char(10)")]
    public string ComponentCode { get; set; }
    
    public int Amount { get; set; }
   
    [ForeignKey(nameof(PCId))]
    public PC PC { get; set; } = null!;
    
    [ForeignKey(nameof(ComponentCode))]
    public Component Component { get; set; } = null!;

} 