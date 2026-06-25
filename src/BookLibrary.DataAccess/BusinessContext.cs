using BookLibrary.Common;

namespace BookLibrary.DataAccess;

public class BusinessContext : IBusinessContext
{
    public string Username { get; private set; } = string.Empty;
    public int UserId { get; private set; }

    public void SetUser(string username, int userId)
    {
        Username = username;
        UserId = userId;
    }
}
