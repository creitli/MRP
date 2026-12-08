namespace mrp.Backend.Models;

public sealed class MediaEntry
{
    public int Id {get; init;}
    //creator Id immer vom token berechnen und nicht vom request nehmen
    public required int CreatorId{get; init;}
    public required string Title{get; init;}
    public required string Type {get; init;}
    public string? Description {get; init;}
    public int? ReleaseYear {get; init;}
    public int AgeRestriction {get; init;}
    public List<string> Genres {get; init;} = [];
}