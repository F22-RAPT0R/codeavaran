using System.ComponentModel.DataAnnotations;

namespace Domain;

public class User
{
    [Key]
    public required int Id { get; set; }
    public required string Name { get; set; }
    public required string PhoneNumber { get; set; }
}