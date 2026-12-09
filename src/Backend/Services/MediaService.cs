namespace mrp.Backend.Services;

using mrp.Backend.Repositories;
using mrp.Backend.Models;
using mrp.Backend.Exceptions;
public class MediaService
{
    private static readonly string[] TypesOpt = ["movie", "series", "game"];
    private static readonly int[] AgeRestrictionOpt = [0, 6, 12, 16, 18];
    private readonly IMediaRepository _mediaRepository;
    public MediaService(IMediaRepository mediaRepository)
    {
        _mediaRepository = mediaRepository;
    }
    //Validierungsmethoden werfen entsprechende Ausnahmen und werden beim Handler abgefangen
    private void ValidateEntry(MediaEntry entry)
    {
        if (string.IsNullOrWhiteSpace(entry.Title))
            throw new ValidationException("Title is required");
        if (!TypesOpt.Contains(entry.Type))
            throw new ValidationException("mediaType must be movie, series or game");
        if (!AgeRestrictionOpt.Contains(entry.AgeRestriction))
            throw new ValidationException("ageRestriction must be 0, 6, 12, 16 or 18");
    }
    private static void ValidateOwner(MediaEntry entry, User user)
    {
        if(entry.CreatorId != user.Id)
            throw new ForbiddenException("only creator can modify an entry");
    }
    
    //hier werden ForbiddenException und NotFoundException geworfen
    public MediaEntry CreateEntry(MediaEntry entry)
    {
        ValidateEntry(entry);
        int newId =_mediaRepository.CreateEntry(entry);
        return _mediaRepository.GetById(newId)!;
    }

    public MediaEntry GetById(int id)
    {
        return _mediaRepository.GetById(id) ?? throw new NotFoundException($"There is no entry with id: {id}");
    }
    public List<MediaEntry> GetAll()
    {
        return _mediaRepository.GetAll();
    }
    public MediaEntry UpdateEntry(int id, MediaEntry entry, User user)
    {
        //404 falls nonexistent
        MediaEntry target = GetById(id);
        //403 falls nicht übereinstimmt
        ValidateOwner(target, user);
        //400 - neuen Eintrag auf Gültigkeit prüfen
        ValidateEntry(entry);
        _mediaRepository.UpdateEntry(new MediaEntry
        {
            Id = id,
            CreatorId = target.CreatorId,             // Besitzer bleibt gleich
            Title = entry.Title,
            Type = entry.Type,
            Description = entry.Description,
            ReleaseYear = entry.ReleaseYear,
            AgeRestriction = entry.AgeRestriction,
            Genres = entry.Genres
        });
        return _mediaRepository.GetById(id)!;
    }
    public void DeleteEntry(int id, User user)
    {
        //404 falls nonexistent
        MediaEntry targetEntry = GetById(id);
        //403 falls nicht übereinstimmt
        ValidateOwner(targetEntry, user);
        _mediaRepository.DeleteEntry(id);
    }
}