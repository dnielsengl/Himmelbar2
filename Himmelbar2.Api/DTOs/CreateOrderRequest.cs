namespace Himmelbar2.Api.DTOs;
public record CreateOrderRequest(
    int TableNumber,
    int CocktailId,
    int Quantity,
    int UserId
    );