using System.Text.Json.Schema;
using Himmelbar2.Api.Persistence;

namespace Himmelbar2.Api.EndPoints;

public static class UserEndPoints
{
    public static void MapUserEndPoints(
        this WebApplication app,
        List<User> users,
        JsonStorage storage,
        string userPath)
    {
    }    
}