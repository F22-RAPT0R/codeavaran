using MediatR;

namespace Application.Commands;

public class UpdateBookCommand : IRequest<bool>
{
    public Guid Id { get; set; }
    public required string Name{ get; set; }
    public required string Author{ get; set; }
    public required string Category{ get; set; }
}
