using Application.Commands;
using Domain;
using Domain.Repositories.Books;
using MediatR;

namespace Application.Handlers.Command;

public class UpdateBookCommandHandler(IBookCommandRepository command) : IRequestHandler<UpdateBookCommand, bool>
{
    public async Task<bool> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
    {
        var book = new Book
        {
            Id = request.Id,
            Name = request.Name,
            Author = request.Author,
            Category = request.Category
        };
        var result = await command.UpdateAsync(book, cancellationToken);
        return result;
    }
}
