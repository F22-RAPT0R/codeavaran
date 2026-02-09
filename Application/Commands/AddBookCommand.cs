using Application.Dtos;
using MediatR;

namespace Application.Commands;

public class AddBookCommand : IRequest<bool>
{
    public required string Name{ get; set; }
    public required string Author{ get; set; }
    public required string Category{ get; set; }
    
}