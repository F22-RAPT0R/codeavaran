using Application.Commands;
using Application.Dtos;
using Application.Queries;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class BooksController(IMediator mediator) : BaseController
{
    [HttpGet]
    public async Task<ActionResult<ICollection<Book>>> GetAllBooks(CancellationToken cancellationToken)
    {
        try
        {
            var query = new GetAllBooksQuery();
            var books = await mediator.Send(query, cancellationToken);
            return Ok(books);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Book?>> GetBook(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var query = new GetBookByIdQuery() { Id = id };
            var book = await mediator.Send(query, cancellationToken);
            if (book is null)
                return NotFound($"book {id} not found");
            return Ok(book);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    [HttpPost]
    public async Task<ActionResult> AddBook([FromBody] BookDto book, CancellationToken cancellationToken)
    {
        try
        {
            var command = new AddBookCommand
            {
                Name = book.Name,
                Author = book.Author,
                Category = book.Category
            };
            var result = await mediator.Send(command, cancellationToken);
            return Ok(result);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult> UpdateBook(Guid id, [FromBody] BookDto book, CancellationToken cancellationToken)
    {
        try
        {
            var command = new UpdateBookCommand
            {
                Id = id,
                Name = book.Name,
                Author = book.Author,
                Category = book.Category
            };
            var result = await mediator.Send(command, cancellationToken);
            return Ok(result);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> DeleteBook(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var command = new DeleteBookCommand { Id = id };
            var result = await mediator.Send(command, cancellationToken);
            if (!result)
                return NotFound($"book {id} not found");
            return Ok(result);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}
