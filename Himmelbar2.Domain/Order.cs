namespace Himmelbar2.Domain;

public class Order
{
    public int Id {get; set;}

    public int TableNumber {get; set;}
    public int UserId {get; set;}

    public DateTime CreatedAt {get; set;} = DateTime.UtcNow;

    public List<OrderLine> OrderLines {get; set;} = new();

    public decimal TotalPrice => OrderLines.Sum(line => line.TotalPrice);

    // denne gør at en bestilling kan indeholde flere cocktails og beregne den samlede pris
    public void AddOrderLine(OrderLine orderLine)
    {
        OrderLines.Add(orderLine);
    }

}
