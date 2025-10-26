# GraphQL API POC on .NET 8

A practical, production-minded GraphQL API proof of concept built with ASP.NET Core (.NET 8), Hot Chocolate, and Entity Framework Core.

Crafted by **Dheer Gupta** — <https://dheergupta.in>

---

## Highlights

- GraphQL endpoint powered by **Hot Chocolate**
- Clean EF Core model: `Author` ↔ `Book` (one-to-many)
- Query middleware: **Filtering**, **Sorting**, **Projections**
- Cursor-based **Pagination** via `UsePaging` with `totalCount`
- Seed data at startup for immediate testing
- Swagger remains for the sample REST controller

---

## Tech Stack

- Runtime: `.NET 8`
- Server: `ASP.NET Core`
- GraphQL: `HotChocolate` (`AspNetCore`, `Data`, `Data.EntityFramework`)
- Data: `EF Core InMemory`

---

## Project Structure

```
GraphQLApi.POC/
├─ GraphQLApi.POC.sln
└─ GraphQLApi.POC/
   ├─ GraphQL/
   │  ├─ Query.cs
   │  └─ Mutation.cs
   ├─ Data/
   │  └─ AppDbContext.cs
   ├─ Models/
   │  ├─ Author.cs
   │  └─ Book.cs
   ├─ Controllers/
   │  └─ WeatherForecastController.cs
   ├─ Program.cs
   ├─ appsettings.json
   ├─ Properties/launchSettings.json
   └─ Dockerfile
```

---

## Getting Started

### Prerequisites

- Install the `.NET 8 SDK`: <https://dotnet.microsoft.com/download>

### Restore, Build, Run

```bash
# From the project directory
cd GraphQLApi.POC/GraphQLApi.POC

# Restore + build
dotnet build

# Run (Development)
dotnet run
```

- GraphQL IDE: `http://localhost:5213/graphql`
- Swagger (REST sample): `http://localhost:5213/swagger`

The app seeds:
- Authors: “Isaac Asimov”, “Ursula K. Le Guin”
- Books: “Foundation” (1951), “The Left Hand of Darkness” (1969)

---

## Schema Entry Points

### Query

```csharp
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
```

### Mutation

```csharp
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
```

---

## Try It Out (GraphQL IDE)

### List books (paged, with author projection)

```graphql
query {
  books(first: 2) {
    totalCount
    pageInfo { hasNextPage endCursor }
    edges {
      cursor
      node {
        id
        title
        publishedYear
        author { id name }
      }
    }
  }
}
```

### Fetch next page using the cursor

```graphql
query($cursor: String!) {
  books(first: 2, after: $cursor) {
    pageInfo { hasNextPage endCursor }
    edges { node { id title } }
  }
}
```

### Filter authors and include books

```graphql
query {
  authors(where: { name: { contains: "Ursula" } }) {
    totalCount
    edges {
      node {
        id
        name
        books { title publishedYear }
      }
    }
  }
}
```

### Add a book

```graphql
mutation {
  addBook(input: { title: "The Dispossessed", publishedYear: 1974, authorId: 2 }) {
    id
    title
    author { id name }
  }
}
```

---

## Configuration Notes

- `Program.cs` registers EF Core InMemory and GraphQL server:
  - `AddDbContext<AppDbContext>(UseInMemoryDatabase("GraphQLPOC"))`
  - `AddGraphQLServer().AddQueryType<Query>().AddMutationType<Mutation>().AddFiltering().AddSorting().AddProjections()`
  - `app.MapGraphQL()` exposes `/graphql`

---

## Production Readiness Checklist

- Swap InMemory for a real database (SQLite/SQL Server):
  - Use `UseSqlite`/`UseSqlServer`
  - Add migrations and CI/CD schema steps
- Add authentication/authorization (`AddAuthorization`, `Authorize` attributes)
- Avoid N+1 with **DataLoader** for batched relations
- Observability: logging, tracing (OpenTelemetry), and error filters
- Integration tests for GraphQL queries via `HttpClient`

---

## Branding & Contact

Built by **Dheer Gupta**

- Website: <https://dheergupta.in>

If you use this template, consider a shoutout to Dheer Gupta and share what you’ve built!