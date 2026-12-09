namespace mrp.Backend.Handlers;

using System.Text.Json.Nodes;
using mrp.Backend.Exceptions;
using mrp.Backend.Models;
using mrp.Backend.Server;
using mrp.Backend.Services;

public class MediaHandler : Handler
{
    public MediaHandler(MediaService mediaService, UserService userService) : base(userService)
    {
        _mediaService = mediaService;
    }
    private readonly MediaService _mediaService;
    //Hiflsfunktionen Json ins MediaEntry zu konvertieren
    private static MediaEntry FromJson(HttpRestServerEventArgs e, int creatorId)
    {
        JsonObject c = e.Content;
        return new MediaEntry
        {
          CreatorId      = creatorId,
            Title          = c["title"]?.GetValue<string>() ?? string.Empty,
            Type           = c["mediaType"]?.GetValue<string>() ?? string.Empty,
            Description    = c["description"]?.GetValue<string>(),
            ReleaseYear    = c["releaseYear"]?.GetValue<int>(),
            AgeRestriction = c["ageRestriction"]?.GetValue<int>() ?? 0,
            Genres = c["genres"] is JsonArray arr
                ? arr.Select(g => g!.GetValue<string>()).ToList()
                : []  
        };
    }
    private static JsonObject ToJson(MediaEntry entry)
    {
        return new JsonObject
        {
        ["id"]             = entry.Id,
        ["creatorId"]      = entry.CreatorId,
        ["title"]          = entry.Title,
        ["description"]    = entry.Description,
        ["mediaType"]      = entry.Type,
        ["releaseYear"]    = entry.ReleaseYear,
        ["ageRestriction"] = entry.AgeRestriction,
        ["genres"]         = new JsonArray(entry.Genres.Select(g => (JsonNode?)g).ToArray())  
        };
    }
    

    protected override bool HandleRequest(HttpRestServerEventArgs e, string[] splittedPath)
    {
        //gehandelt wird nur was nach seinem Geschmack ist
        if(splittedPath.Length < 2 || splittedPath[1] != "media") return false;
        //Authenticate wirft 401
        User user = _userService.AuthenticateUser(e.Token);

        // /api/media
        if(splittedPath.Length == 2 )
        {
        //Post - create new entry
            if(e.Method == HttpMethod.Post)
            {
                MediaEntry newEntry = _mediaService.CreateEntry(FromJson(e, user.Id));
                e.Respond(201, ToJson(newEntry));
                return true;
            }
        //Get - get all entries
            if(e.Method == HttpMethod.Get)
            {
                List<MediaEntry> newEntry = _mediaService.GetAll();
                JsonArray entriesList = new();
                foreach(MediaEntry entry in newEntry) entriesList.Add(ToJson(entry));
                e.Respond(200, new(){["media"] = entriesList});
                return true;
            }
            return false;
        }
        // API/MEDIA/id
        if(splittedPath.Length == 3)
        {
            //versuch ob die Stelle im Array ein int ist, falls true returniert value in eine neue Variable
            if(!int.TryParse(splittedPath[2], out int id))
                throw new NotFoundException("Invalid media id format");
        // Method GET - Eintrag mit bestimmten Id holen
            if(e.Method == HttpMethod.Get)
            {
                MediaEntry newEntry = _mediaService.GetById(id);
                e.Respond(200, ToJson(newEntry));
                return true;
            }
        // Method PUT - Update Eintrag
            if(e.Method == HttpMethod.Put)
            {
                MediaEntry newEntry = _mediaService.UpdateEntry(id, FromJson(e, user.Id),user);
                e.Respond(200, ToJson(newEntry));
                return true;
            }
        // Method Delete - update löschen
            if(e.Method == HttpMethod.Delete)
            {
                _mediaService.DeleteEntry(id, user);
                e.Respond(204);
                return true;
            }
            return false;
        }
    return false;
    }
    
}