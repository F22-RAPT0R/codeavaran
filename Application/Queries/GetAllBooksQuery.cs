using Domain;
using MediatR;

namespace Application.Queries;

public record GetAllBooksQuery : IRequest<ICollection<Book>>
{
    
}