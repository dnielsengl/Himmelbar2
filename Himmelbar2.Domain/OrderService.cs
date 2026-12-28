namespace Himmelbar2.Domain;

public class OrderService
{
    public bool AddCockTail(Order order, Cocktail cocktail, int quantity)
    {
        if(!cocktail.ReduceStock(quantity))
        return false;

        var orderline = new OrderLine
        {
            CocktailId = cocktail.Id, Quantity = quantity, UnitPrice = cocktail.Price
        };

        order.AddOrderLine(orderline);

        return true;
    }
}
