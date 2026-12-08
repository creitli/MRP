namespace mrp.Backend.Repositories;

using mrp.Backend.Models;

public interface IMediaRepository
{
    //returns the entryId
    int CreateEntry(MediaEntry newEntry);
    MediaEntry? GetById(int entryId);
    List<MediaEntry> GetAll();
    void UpdateEntry(MediaEntry entryUpdate);
    void DeleteEntry(int entryId);
}