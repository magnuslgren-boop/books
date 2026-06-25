namespace BookLibrary.Common;

public interface IBusinessContext
{
    string Username { get; }
    int UserId { get; }
    void SetUser(string username, int userId);
}
