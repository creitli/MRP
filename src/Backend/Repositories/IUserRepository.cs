using mrp.Backend.Models;
namespace mrp.Backend.Repositories;
public interface IUserRepository
{
    User? GetByUserName(string username);
    User? GetByToken(string token);
    int CreateUser(string username, string passwordHash);
    void SetToken(int userId, string? token);
}