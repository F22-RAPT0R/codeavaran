using System.ComponentModel.DataAnnotations;

namespace Domain;

public class Book : BaseEntity
{
    public required string Name{ get; set; }
    public required string Author{ get; set; }
    public required string Category{ get; set; }
    // foreign keys
    public Guid? UserId { get; set; }
    // navigation property
    public User? User { get; set; }
}