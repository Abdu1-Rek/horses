using System.ComponentModel.DataAnnotations;

namespace HorseRDR.Models;

public class Horse
{
    public int Id { get; set; }
    [Required]
    [StringLength(100)]
    public string Name { get; set; }
    
    [StringLength(50)]
    public string TypeOfHorse { get; set; }
    
    [Range(1, 2000)]
    public int MinCostOfHorse { get; set; }
    [Range(1, 2000)]
    public int MaxCostOfHorse { get; set; }
    
    [StringLength(200)]
    public string Suits { get; set; }
    
    [StringLength(1000)]
    public string DescriptionOfPosition { get; set; }
}