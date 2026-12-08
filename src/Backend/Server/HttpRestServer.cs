using System.Net;

namespace mrp.Backend.Server;
public sealed class HttpRestServer: IDisposable
{
    private readonly HttpListener _listener;
    public event EventHandler<HttpRestServerEventArgs>? RequestReceived;
    public HttpRestServer(int port = 8080)
    {
        _listener = new HttpListener();
        _listener.Prefixes.Add($"http://localhost:{port}/");
    }
    public bool Running
    {
        get; private set;
    }
    public void Stop()
    {
        _listener.Close();
        Running = false;
    }
    public void Run()
    {
        _listener.Start();
        Console.WriteLine($"HTTP REST server running on port {_listener.Prefixes.First()}");
        Running = true;
        while (Running)
        {
            HttpListenerContext context = _listener.GetContext();
            _= Task.Run(()=>
            {
                try
                {
                    HttpRestServerEventArgs args = new(context);
                RequestReceived?.Invoke(this, args);
                if(!args.Responded)
                {
                    args.Respond(404);
                }    
                
                }
                catch(System.Text.Json.JsonException)
                {
                    context.Response.StatusCode = 400;
                    context.Response.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error handling request: {ex.Message}");
                    context.Response.StatusCode = 500;
                    context.Response.Close();
                }
            });
        }
    }
    public void Dispose()
        {
            _listener.Stop();
            _listener.Close();
        }
}