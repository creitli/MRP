using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Security.Cryptography.X509Certificates;
namespace mrp.Backend.Server;
public class HttpRestServerEventArgs: EventArgs
{
    public HttpListenerContext Context { get; }
    public HttpMethod Method { get; }
    public string Path { get; }
    public string Body { get; }
    public JsonObject Content { get; }
    public bool Responded { get; private set; } = false;
    public string? Token
    {
        get
        {
            string? header = Context.Request.Headers["Authorization"];
            if (header != null && header.StartsWith("Bearer "))
            {
                return header.Substring("Bearer ".Length).Trim();
            }else
            {
                return null;
            }
        }
    }

    //CTOR
    public HttpRestServerEventArgs(HttpListenerContext context)
    {
        Context = context;
        Method = HttpMethod.Parse(context.Request.HttpMethod);
        Path = context.Request.Url?.AbsolutePath ?? string.Empty;
        Console.WriteLine($"Request received: {Method} {Path}");
        if (context.Request.HasEntityBody)
        {
            using Stream inputStream = context.Request.InputStream;
            using StreamReader reader = new(inputStream, context.Request.ContentEncoding);
            Body = reader.ReadToEnd();
            //falls body kein Json, leeres JsonObject zurückgeben
            Content = JsonObject.Parse(Body)?.AsObject() ?? new();
            Console.WriteLine($"Request body: {Body}");
        }
        else
        {
            Body = string.Empty;
            Content = new();
        }
    }
    public void Respond(int statusCode, JsonObject? content = null)
    {
        HttpListenerResponse response = Context.Response;
        response.StatusCode = statusCode;
        HttpRestServer.AddCorsHeaders(response);
        string responseString = content?.ToString() ?? string.Empty;
        byte[] buffer = Encoding.UTF8.GetBytes(responseString);
        response.ContentLength64 = buffer.Length;
        response.ContentType = "application/json";
        using Stream output = response.OutputStream;
        output.Write(buffer, 0, buffer.Length);
        Responded = true;
    }
    
}