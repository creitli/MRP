
namespace mrp.Backend.Handlers;

using mrp.Backend.Server;
using mrp.Backend.Services;

public class UserHandler : Handler
{
    public UserHandler(UserService userService): base(userService){}
    protected override bool HandleRequest(HttpRestServerEventArgs e, string[] splittedPath)
    {
        if(splittedPath.Length != 3 || e.Method != HttpMethod.Post || splittedPath[1] !="users") return false;

        string userName = e.Content?["username"]?.GetValue<String>() ?? string.Empty;
        string password = e.Content?["password"]?.GetValue<String>() ?? string.Empty;
        

        switch(splittedPath[2])
        {
            case "register":
                _userService.RegisterUser(userName, password);
                Console.Write("user registered");
                e.Respond(201, new(){["message"] = "Registration successful"});
                return true;
            case "login":
                string? token =_userService.LoginUser(userName, password);
                e.Respond(200, new(){["token"] = token});
                return true;
            default:
                return false;
        }
    }
}