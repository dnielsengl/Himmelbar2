using System.Collections.Concurrent;
using Himmelbar2.Domain;
using Himmelbar2.Api.DTOs;
using Himmelbar2.Api.Persistence;

namespace Himmelbar2.Api.EndPoints;

public static class OrderEndPoints
{
    public static void MapOrderEndpoints(
        this WebApplication app,
        List<Cocktail> cocktails,
        ConcurrentBag<Order> orders,
        OrderService OrderService,
        JsonStorage storage,
        string CocktailsPath,
        string orderPath,
        int nextOrderId)
    {
        // NYT: Beskytter bestillingsprocessen
        var orderSemaphore = new SemaphoreSlim(1, 1);

        app.MapPost("/orders", async (CreateOrderRequest request) =>
        {
            // NYT: Vent på adgang
            await orderSemaphore.WaitAsync();

            try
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

                await storage.SaveAsync(CocktailsPath, cocktails);

                await storage.SaveAsync(orderPath, orders);

                return Results.Created($"/orders/{order.Id}", order);
            }
            finally
            {
                // NYT: Frigiv adgang
                orderSemaphore.Release();
            }
        });
    }
}
