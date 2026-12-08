namespace mrp.Backend.Handlers;

using mrp.Backend.Server;
using mrp.Backend.Services;

public interface IHandler
{
    public bool Handle(HttpRestServerEventArgs e);
}