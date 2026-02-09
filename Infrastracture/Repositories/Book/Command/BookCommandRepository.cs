using Domain.Repositories.Books;
using Persistence.Repositories.Base;

namespace Persistence.Repositories.Book.Command;

public class BookCommandRepository(AppDbContext context)
    : BaseCommandRepository<Domain.Book>(context), IBookCommandRepository
{

}
