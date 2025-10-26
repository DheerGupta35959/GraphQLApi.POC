using GraphQLApi.POC.Data;
using GraphQLApi.POC.Models;
using HotChocolate;
using HotChocolate.Data;

namespace GraphQLApi.POC.GraphQL;

public class Query
{
    [UsePaging(MaxPageSize = 50, IncludeTotalCount = true)]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<Book> GetBooks([Service] AppDbContext db) => db.Books;

    [UsePaging(MaxPageSize = 50, IncludeTotalCount = true)]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<Author> GetAuthors([Service] AppDbContext db) => db.Authors;
}