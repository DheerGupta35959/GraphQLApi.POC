using GraphQLApi.POC.Data;
using GraphQLApi.POC.GraphQL;
using GraphQLApi.POC.Models;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("GraphQLPOC"));

builder.Services.AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>()
    .AddFiltering()
    .AddSorting()
    .AddProjections();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!db.Authors.Any())
    {
        var author1 = new Author { Name = "Isaac Asimov" };
        var author2 = new Author { Name = "Ursula K. Le Guin" };
        db.Authors.AddRange(author1, author2);
        db.Books.AddRange(
            new Book { Title = "Foundation", PublishedYear = 1951, Author = author1 },
            new Book { Title = "The Left Hand of Darkness", PublishedYear = 1969, Author = author2 }
        );
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapGraphQL();

app.Run();
