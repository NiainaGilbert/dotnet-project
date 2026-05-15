using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Douane.Models;

public class Employees
{
    [Required]
    public int Id { get; set; }
    [Required]
    public required string FirstName { get; set; }
    [Required]
    public required string LastName { get; set; }
    [Required]
    public required string Email { get; set; }

    [Required]
    public required string Password { get; set; }
    [Required]
    [DataType(DataType.Date)]
    public required DateTime HireDate { get; set; }
    public int IdRole { get; set; }
    [ForeignKey("IdRole")]
    public Roles? Role { get; set; }
}