using GraphQLApi.POC.Data;
using GraphQLApi.POC.Models;
using HotChocolate;

namespace GraphQLApi.POC.GraphQL;

public class Mutation
{
    public async Task<Book> AddBook(CreateBookInput input, [Service] AppDbContext db)
    {
        var book = new Book
        {
            Title = input.Title,
            PublishedYear = input.PublishedYear,
            AuthorId = input.AuthorId
        };

        db.Books.Add(book);
        await db.SaveChangesAsync();
        return book;
    }
}

public record CreateBookInput(string Title, int PublishedYear, int AuthorId);