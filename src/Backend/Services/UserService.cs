using mrp.Backend.Repositories;
using mrp.Backend.Models;
using mrp.Backend.Exceptions;
using System.Security.Cryptography;

namespace mrp.Backend.Services;
public class UserService
{
    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }
    private readonly IUserRepository _userRepository;
    
    public int RegisterUser(string userName, string password)
    {
        //Eingabevalidierung:
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
        {
            throw new ValidationException("Username and password cannot be empty");
        }

        if(_userRepository.GetByUserName(userName) != null)
        {
            Console.WriteLine("User already exists");
            //muss noch implementiert werden
            throw new ConflictException("User already exists");
        }
        else
        {
            string passwordHash = PwHasher.CreateHash(password);
            return _userRepository.CreateUser(userName, passwordHash);
        }
    }
    public string? LoginUser(string userName, string password)
    {
        User? dbUser = _userRepository.GetByUserName(userName);
        if(dbUser == null)
        {
            throw new UnauthorizedException("Username or password does not match");
        }
        else
        {
            if(PwHasher.VerifyHash(password, dbUser.PasswordHash))
            {
                string token  = RandomNumberGenerator.GetHexString(32);
                _userRepository.SetToken(dbUser.Id, token);
                return token;
            }
            else
            {
                Console.WriteLine("Password does not match");
                throw new UnauthorizedException("Username or password does not match");
            }
        }
    }

    public User AuthenticateUser(string? token)
    {
        if(string.IsNullOrWhiteSpace(token))
        {
            throw new UnauthorizedException("Token is missing");
        }
        User? dbUser = _userRepository.GetByToken(token);
        if(dbUser == null)
        {
            Console.WriteLine("Token does not match");
            throw new UnauthorizedException("Token does not match");
        }
        else
        {
            return dbUser;
        }
    }
}