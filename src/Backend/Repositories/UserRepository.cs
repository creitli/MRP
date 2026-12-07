using Npgsql;
using mrp.Backend.Models;

namespace mrp.Backend.Repositories;
public class UserRepository : IUserRepository
{
    private readonly NpgsqlDataSource _db;
    public UserRepository(NpgsqlDataSource db)
    {
        _db = db;
    }

    public User? GetByUserName(string username)
    {
        //create command
        using var cmd = _db.CreateCommand("SELECT user_id, user_name, password_hash FROM users WHERE user_name = @username");
        //set parameter
        cmd.Parameters.AddWithValue("username", username);
        //execute command
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapUser(reader) : null;
    }
    public User? GetByToken(string token)
    {
        using var cmd = _db.CreateCommand("SELECT user_id, user_name, password_hash FROM users WHERE token = @token");
        cmd.Parameters.AddWithValue("token", token);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapUser(reader) : null;
    }
    public int CreateUser(string username, string passwordHash)
    {
        using var cmd = _db.CreateCommand("INSERT INTO users (user_name, password_hash) VALUES (@username, @passwordHash) RETURNING user_id");
        cmd.Parameters.AddWithValue("username", username);
        cmd.Parameters.AddWithValue("passwordHash", passwordHash);
        return (int)cmd.ExecuteScalar();
    }
    public void SetToken(int userId, string? token)
    {
        using var cmd = _db.CreateCommand("UPDATE users SET token = @token WHERE user_id = @userId");
        cmd.Parameters.AddWithValue("token", (Object?)token ?? DBNull.Value);
        cmd.Parameters.AddWithValue("userId", userId);
        cmd.ExecuteNonQuery();
    }

    //Hilfsmethode zum Mappen eines SQL-Readers auf ein User-Objekt
    private User? MapUser(NpgsqlDataReader reader)
    {
        return new User
        {
            Id = reader.GetInt32(0),
            Username = reader.GetString(1),
            PasswordHash = reader.GetString(2),
        };
    }

}