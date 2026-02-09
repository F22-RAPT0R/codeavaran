using Application.Commands;
using Domain.Repositories.Books;
using MediatR;

namespace Application.Handlers.Command;

public class DeleteBookCommandHandler(IBookCommandRepository command) : IRequestHandler<DeleteBookCommand, bool>
{
    public async Task<bool> Handle(DeleteBookCommand request, CancellationToken cancellationToken)
    {
        var result = await command.DeleteAsync(request.Id, cancellationToken);
        return result;
    }
}