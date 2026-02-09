using Application.Queries;
using Domain;
using Domain.Repositories.Books;
using MediatR;

namespace Application.Handlers.Query;

public class GetAllBooksQueryHandler(IBookQueryRepository query) : IRequestHandler<GetAllBooksQuery, ICollection<Book>>
{
    public async Task<ICollection<Book>> Handle(GetAllBooksQuery request, CancellationToken cancellationToken)
    {
        return await query.GetAllAsync(cancellationToken);
    }
}