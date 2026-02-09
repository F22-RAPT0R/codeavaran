using Application.Commands;
using Domain;
using Domain.Repositories.Books;
using MediatR;

namespace Application.Handlers.Command;

public class AddBookCommandHandler(IBookCommandRepository command) : IRequestHandler<AddBookCommand, bool>
{
    public async Task<bool> Handle(AddBookCommand request, CancellationToken cancellationToken)
    {
        var book = new Book
        {
            Name = request.Name,
            Author = request.Author,
            Category = request.Category
        };
        var result = await command.AddAsync(book, cancellationToken);
        return result;
    }
}