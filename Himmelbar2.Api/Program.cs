using Himmelbar2.Domain;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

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

app.MapGet("/cocktails", () => cocktails);

app.MapGet("/cocktails/{id}", (int id) =>
{
    var cocktail = cocktails.Find(c => c.Id == id);

    if (cocktail == null)
    return Results.NotFound();

    return Results.Ok(cocktail);
});

var OrderService = new OrderService();
var orders = new System.Collections.Concurrent.ConcurrentBag<Order>();
var nextOrderId = 0;

app.MapPost("/orders", (CreateOrderRequest request) =>
{
    var cocktail = cocktails.Find(c => c.Id == request.CocktailId);

    if (cocktail == null)
    return Results.NotFound();

    var order = new Order { TableNumber = request.TableNumber};

    if (!OrderService.AddCockTail(order, cocktail, request.Quantity))
    return Results.BadRequest("Invalid quantity or insufficient stock");

    order.Id = Interlocked.Increment(ref nextOrderId);
    orders.Add(order);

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

app.Run();

public record CreateOrderRequest(int TableNumber, int CocktailId, int Quantity);

