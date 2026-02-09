using System.ComponentModel.DataAnnotations;

namespace Domain;

public class User : BaseEntity
{
    public required string Name { get; set; }
    public required string PhoneNumber { get; set; }
}