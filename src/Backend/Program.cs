using mrp.Backend.Handlers;
using mrp.Backend.Repositories;
using mrp.Backend.Server;
using mrp.Backend.Services;
using mrp.Backend.Models;
using Npgsql;
//Auf dem Aufbau sieht man gleich die Trennung der Schichten - eine baut sich auf dem anderen
//login credentials für Datenbank + db init
const string _connectionString = "Host=localhost;Port=5432;Username=admin;Password=test;Database=mrp_db";
NpgsqlDataSource db = NpgsqlDataSource.Create(_connectionString);

//Repo initialisieren --> Service auf dem Repo initialisieren
var userRepository = new UserRepository(db);
var mediaRepository = new MediaRepository(db);
var userService = new UserService(userRepository);
var mediaService = new MediaService(mediaRepository);

//Handler auf Service initialisieren
List<IHandler> handlers =
[
    new UserHandler(userService),
    new MediaHandler(mediaService, userService)
] ;

//create server + add Eventlisteners
using HttpRestServer server = new();
server.RequestReceived +=(sender, e)=>
{
  foreach(IHandler handler in handlers)
    {
        if(handler.Handle(e)) break;
    }  
};

server.Run();