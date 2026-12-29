namespace Himmelbar2.Web.Services;

public class UserSession
{
    [System.Text.Json.Serialization.JsonPropertyName("id")]
    public int UserId {get; set;}
    public string Username {get; set;} = string.Empty;

    public bool IsLoggedIn => UserId > 0;

    public void Logout()
    {
        UserId = 0;
        Username = string.Empty;
    }
}