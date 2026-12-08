namespace mrp.Backend.Repositories;

using mrp.Backend.Models;

public interface IUserRepository
{
    User? GetByUserName(string username);
    User? GetByToken(string token);
    void CreateUser(string username, string passwordHash);
    void SetToken(int userId, string? token);
}