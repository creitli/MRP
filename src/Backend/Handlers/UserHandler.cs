using mrp.Backend.Server;
using mrp.Backend.Services;

namespace mrp.Backend.Handlers;

public class UserHandler : Handler
{
    public UserHandler(UserService userService): base(userService){}
    protected override bool HandleRequest(HttpRestServerEventArgs e, string[] splittedPath)
    {
        if(splittedPath[1] != "users") return false;
        string userName;
        string password;
        switch(splittedPath[2])
        {
            case "register":
                //read json body
                userName = e.Content?["username"]?.GetValue<String>() ?? string.Empty;
                password = e.Content?["password"]?.GetValue<String>() ?? string.Empty;
                //send it to userService
                _userService.RegisterUser(userName, password);
                Console.Write("user registered");
                e.Respond(201, new(){["body"] = "Registration successful"});
                return true;
            case "login":
                userName = e.Content?["username"]?.GetValue<String>() ?? string.Empty;
                password = e.Content?["password"]?.GetValue<String>() ?? string.Empty;
                string token =_userService.LoginUser(userName, password);
                e.Respond(201, new(){["token"] = token});
                return true;
        }

        return true;
    }
}