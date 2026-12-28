namespace Himmelbar2.Domain;

public class Cocktail
{
    public string Name {get; set;} = string.Empty;

    public decimal Price {get; set;}

    public int Id {get; set;}

    public int StockQuantity {get; set;}

    // den sørger for at vi ikke kan bestille mere end det vi har på lager
    private readonly object _lock = new();

    public bool ReduceStock(int quantity)
    {
        lock (_lock)  // hvad gør lock den sikre at kun en tråd kan kontrollere og reducere lageret på den samme cocktail object
        {
            if (quantity <= 0 || quantity > StockQuantity)
            return false;

            StockQuantity -= quantity;

            return true;
        }
    }
}
