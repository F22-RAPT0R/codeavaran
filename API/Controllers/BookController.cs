using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace API.Controllers;

public class BookController(AppDbContext context) : BaseController
{
    [HttpGet("GetAll")]
    public async Task<ActionResult<ICollection<Book>>> GetBooks()
    {
        var books = await context.Books.ToListAsync();
        return Ok(books);
    }

    [HttpGet("GetById/{id:int}")]
    public async Task<ActionResult<Book?>> GetBook(int id)
    {
        var book=await context.Books.FindAsync(id);
        return Ok(book);
    }
    
    [HttpPost("Add")]
    public async Task<ActionResult> AddBook([FromBody] Book book)
    {
        // await context.Books.AddAsync(book);
        // await context.SaveChangesAsync();
        // return  Ok($"Book {book.Id} Added");
        throw new NotImplementedException();
    }

    [HttpPut("Update")]
    public async Task<ActionResult> UpdateBook([FromBody] Book book)
    {
        throw new  NotImplementedException();
    }

    [HttpDelete("Delete/{id:int}")]
    public async Task<ActionResult> DeleteBook(int id)
    {
        // context.Books.remo
        throw new NotImplementedException();
    }
}