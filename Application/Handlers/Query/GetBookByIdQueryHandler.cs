using Application.Queries;
using Domain;
using Domain.Repositories.Books;
using MediatR;

namespace Application.Handlers.Query;

public class GetBookByIdQueryHandler(IBookQueryRepository query) : IRequestHandler<GetBookByIdQuery, Book?>
{
    public async Task<Book?> Handle(GetBookByIdQuery request, CancellationToken cancellationToken)
    {
        var book = await query.GetByIdAsync(request.Id, cancellationToken);
        return book;
    }
}