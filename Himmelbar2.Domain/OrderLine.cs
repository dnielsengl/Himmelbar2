namespace Himmelbar2.Domain;

public class OrderLine
{
    public int CocktailId {get; set;}

    public int Quantity {get; set;}

    public decimal UnitPrice {get; set;}

    public decimal TotalPrice => Quantity * UnitPrice;

}
