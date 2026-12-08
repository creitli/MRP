namespace mrp.Backend.Handlers;

using System.ComponentModel.DataAnnotations;
using mrp.Backend.Exceptions;
using mrp.Backend.Server;
using mrp.Backend.Services;

public abstract class Handler : IHandler
{
    protected UserService _userService;
    public Handler(UserService userService)
    {
        _userService = userService;
    }
    public bool Handle(HttpRestServerEventArgs e)
    {
        string[] splittedPath = e.Path.Trim('/').Split('/');
        if (splittedPath[0] != "api")
        {
            e.Respond(400, new(){["error"] = "invalid Path"});
            return true;
        }
        try
        {
            return HandleRequest(e, splittedPath);
        }
        catch(Exceptions.ValidationException exp)
        {
             e.Respond(400, new(){["error"] = exp.Message});
             return true;
        }
        
        catch(UnauthorizedException exp)
        {
            e.Respond(401, new(){["error"] = exp.Message});
            return true;
        }
        catch(ConflictException exp)
        {
            e.Respond(409, new(){["error"] = exp.Message});
            return true;
        }
        
    }
    protected abstract bool HandleRequest(HttpRestServerEventArgs e, string[] splittedPath);
}