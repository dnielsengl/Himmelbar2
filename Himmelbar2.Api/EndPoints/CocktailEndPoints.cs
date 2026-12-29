using Himmelbar2.Domain;

namespace Himmelbar2.Api.EndPoints;

public static class CocktailEndPoints
{
    public static void MapCocktailEndPoints(
        this WebApplication app, List<Cocktail> cocktails)
    {
        app.MapGet("/cocktails", () => cocktails);

        app.MapGet("/cocktails/{id}", (int id) =>
        {
            var cocktail = cocktails.Find(c => c.Id == id);

            if (cocktail == null)
                return Results.NotFound();
            return Results.Ok(cocktail);
        });
    }
}