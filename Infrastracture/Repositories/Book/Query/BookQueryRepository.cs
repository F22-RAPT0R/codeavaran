using Persistence.Repositories.Base;
using Domain.Repositories.Books;

namespace Persistence.Repositories.Book.Query;

public class BookQueryRepository(AppDbContext context)
    : BaseQueryRepository<Domain.Book>(context), IBookQueryRepository
{

}
