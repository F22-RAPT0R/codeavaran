using System.ComponentModel.DataAnnotations;

namespace Domain;

public class Book
{
    [Key]
    public required int Id { get; set; }
    public required string Name{ get; set; }
    public required string Author{ get; set; }
    public required string Category{ get; set; }
}