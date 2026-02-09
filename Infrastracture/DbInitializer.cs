using Domain;

namespace Persistence;

public class DbInitializer
{
    public static async Task Initialize(AppDbContext context)
    {
        if (!context.Users.Any())
        {
            var users = new List<User>()
            {
                new User { Name = "mamad", PhoneNumber = "123" },
                new User { Name = "reza", PhoneNumber = "456" },
                new User { Name = "saber", PhoneNumber = "789" },
                new User { Name = "milad", PhoneNumber = "843" }
            };
            
            context.Users.AddRange(users);
        }

        if (!context.Books.Any())
        {
            var books = new List<Book>()
            {
                new Book { Name = "book 1", Author = "author 1", Category = "category 1" },
                new Book { Name = "book 2", Author = "author 2", Category = "category 2" },
                new Book { Name = "book 3", Author = "author 3", Category = "category 3" },
                new Book { Name = "book 4", Author = "author 4", Category = "category 4" },
                new Book { Name = "book 5", Author = "author 5", Category = "category 5" },
                new Book { Name = "book 6", Author = "author 6", Category = "category 6" },
                new Book { Name = "book 7", Author = "author 7", Category = "category 7" },
                new Book { Name = "book 8", Author = "author 8", Category = "category 8" },
                new Book { Name = "book 9", Author = "author 9", Category = "category 9" },
            };
            
            context.Books.AddRange(books);
        }
        
        await context.SaveChangesAsync();
    }
}