using System.ComponentModel;
using Himmelbar2.Domain;
using Newtonsoft.Json.Bson;

namespace Himmelbar2.Tests;

[TestClass]
public class CocktailTests
{
    [TestMethod]
    public void ReduceStock_EnoughStock()
    {
        var cocktail = new Cocktail
        {
            StockQuantity = 10
        };

        bool result = cocktail.ReduceStock(3);

        Assert.IsTrue(result);
        Assert.AreEqual(7, cocktail.StockQuantity);
    }

    [TestMethod]
    public void ReduceStock_NotEnoughStock()
    {
        var cocktail = new Cocktail
        {
            StockQuantity = 2
        };

        bool result = cocktail.ReduceStock(5);

        Assert.IsFalse(result);
        Assert.AreEqual(2, cocktail.StockQuantity);
    }

    [TestMethod]
    public void OrderLine_CalculateTotalPrice()
    {
        var line = new OrderLine
        {
            Quantity = 3,
            UnitPrice = 85m
        };

        Assert.AreEqual(255m, line.TotalPrice);
    }

    [TestMethod]
    public void ReduceStock_ConcurrentOrders()
    {
        var cocktail = new Cocktail
        {
            StockQuantity = 10
        };

        int successfullOrders = 0;

        Parallel.For(0, 100, i =>
        {
           if (cocktail.ReduceStock(1))
            {
                Interlocked.Increment(ref successfullOrders);
            } 
        });

        Assert.AreEqual(10, successfullOrders);
        Assert.AreEqual(0, cocktail.StockQuantity);
    }
}
