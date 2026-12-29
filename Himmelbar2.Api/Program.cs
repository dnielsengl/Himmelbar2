using System.Data;
using System.IO.Pipes;
using System.Text.Json.Schema;
using Himmelbar2.Api.Persistence;
using Himmelbar2.Domain;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<JsonStorage>();

var app = builder.Build();

var storage = app.Services.GetRequiredService<JsonStorage>();
string dataDirectory = Path.Combine(app.Environment.ContentRootPath, "Data");

Directory.CreateDirectory(dataDirectory);
string cocktailsPath = Path.Combine(dataDirectory, "cocktails.json");
string orderPath = Path.Combine(dataDirectory, "orders.json");


var cocktails = new List<Cocktail>
{
    new Cocktail
    {
        Id = 1,
        Name = "Mojito",
        Price = 85,
        StockQuantity = 20
    },

    new Cocktail
    {
        Id = 2,
        Name = "Margarita",
        Price = 95,
        StockQuantity = 15
    }
};

cocktails = await storage.LoadAsync<List<Cocktail>>(cocktailsPath)
    ?? cocktails;

await storage.SaveAsync(cocktailsPath, cocktails);

app.MapGet("/cocktails", () => cocktails);

app.MapGet("/cocktails/{id}", (int id) =>
{
    var cocktail = cocktails.Find(c => c.Id == id);

    if (cocktail == null)
    return Results.NotFound();

    return Results.Ok(cocktail);
});

var OrderService = new OrderService();

var savedOrder = await storage.LoadAsync<List<Order>>(orderPath)
    ?? new List<Order>();
var orders = new System.Collections.Concurrent.ConcurrentBag<Order>(savedOrder);

var userPath = "users.json";

var users = await storage.LoadAsync<List<User>>(userPath)
    ?? new List<User>();

var nextOrderId = orders.Any()
    ? orders.Max(o => o.Id)
    : 0;

app.MapPost("/orders", async (CreateOrderRequest request) =>
{
    var cocktail = cocktails.Find(c => c.Id == request.CocktailId);

    if (cocktail == null)
    return Results.NotFound();

    var order = new Order
    {
        TableNumber = request.TableNumber,
        UserId = request.UserId
    };

    if (!OrderService.AddCockTail(order, cocktail, request.Quantity))
    return Results.BadRequest("Invalid quantity or insufficient stock");

    order.Id = Interlocked.Increment(ref nextOrderId);
    orders.Add(order);

    await storage.SaveAsync(cocktailsPath, cocktails);

    await storage.SaveAsync(orderPath, orders);

    return Results.Created($"/orders/{order.Id}", order);
});

app.MapGet("/orders", () => orders);

app.MapGet("/orders/{id}", (int id) =>
{
    var order = orders.FirstOrDefault(o => o.Id == id);

    if (order == null)
    {
        return Results.NotFound();
    }

    return Results.Ok(order);
});

app.MapGet("/orders/users/{userId:int}", (int userId)=>
{
    return orders.Where(o => o.UserId == userId).ToList();
});

app.MapPost("/register", async (User user) =>
{
    if (users.Any(u => u.Username == user.Username))
    return Results.Conflict("Username already exists");

    user.Id = users.Count == 0
    ? 1
    : users.Max(u => u.Id) + 1;

    var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();

    user.PasswordHash = hasher.HashPassword(user, user.PasswordHash);

    users.Add(user);

    await storage.SaveAsync(userPath, users);

    return Results.Ok(new { user.Id, user.Username });
});

app.MapPost("/login", (User request) =>
{
    var user = users.FirstOrDefault(u =>
    u.Username == request.Username);

    if(user == null)
    return Results.Unauthorized();

    var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();

    var result = hasher.VerifyHashedPassword(
        user, user.PasswordHash, request.PasswordHash);
    
    if (result == Microsoft.AspNetCore.Identity.PasswordVerificationResult.Failed)
    return Results.Unauthorized();

    return Results.Ok(new { user.Id, user.Username});
});

app.Run();

public record CreateOrderRequest(int TableNumber, int CocktailId, int Quantity, int UserId);

