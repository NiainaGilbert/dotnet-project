using System.ComponentModel.DataAnnotations;


namespace Douane.Models;

public class Roles
{
    public int Id { get; set; }
    [Required]
    public required string Name { get; set; }
}