using Domain;
using MediatR;

namespace Application.Queries;

public record GetBookByIdQuery : IRequest<Book?>
{
    public Guid Id { get; init; }
}