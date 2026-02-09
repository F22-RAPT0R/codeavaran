using MediatR;

namespace Application.Commands;

public class DeleteBookCommand : IRequest<bool>
{
    public Guid Id { get; set; }
}