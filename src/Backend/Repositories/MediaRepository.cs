namespace mrp.Backend.Repositories;
using mrp.Backend.Models;
using Npgsql;

public class MediaRepository: IMediaRepository
{
    private readonly NpgsqlDataSource _db;
    public MediaRepository(NpgsqlDataSource db)
    {
        _db = db;
    }
    public int CreateEntry(MediaEntry newEntry)
    {
    //es wird in 2 Tabellen geschrieben
    //2 Befehle verknüpft ausführen
    //falls irgendwo hängt, dann wird alles verworfen
    //keine halbe Datensätze speichern
    //1. Transaktion definieren
    //2. create beied sql commands
    //3. run sql commands on commit
        using var conn = _db.OpenConnection();
        using var trx = conn.BeginTransaction();

        using var cmd = new NpgsqlCommand("INSERT INTO entries (creator_id, title, type, description, release_year, age_restriction) VALUES(@creator_id, @title, @type, @description,@release_year, @age_restriction) RETURNING entry_id",conn, trx);   
        cmd.Parameters.AddWithValue("creatorId", newEntry.CreatorId);
        cmd.Parameters.AddWithValue("title", newEntry.Title);
        cmd.Parameters.AddWithValue("type", newEntry.Type);
        cmd.Parameters.AddWithValue("description", (object?)newEntry.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("release_year", (object?)newEntry.ReleaseYear ?? DBNull.Value);
        cmd.Parameters.AddWithValue("age_restricion", newEntry.AgeRestriction);
        int newId = (int)cmd.ExecuteScalar()!;
        foreach(string genre in newEntry.Genres)
        {
            using var cmd2 = new NpgsqlCommand("INSERT INTO entry_genres (entry_id, genre) VALUES(@entryId, @genre)", conn, trx);
            cmd2.Parameters.AddWithValue("entryId", newId);
            cmd2.Parameters.AddWithValue("genre", genre);
            cmd2.ExecuteNonQuery();
        }
        trx.Commit();
        return newId;
    }

    public MediaEntry? GetById(int entryID)
    {
        throw new NotImplementedException();
    }
    public List<MediaEntry> GetAll()
    {
        throw new NotImplementedException();
    }
    public void UpdateEntry(MediaEntry entryUpdate)
    {
        throw new NotImplementedException();
    }
    public void DeleteEntry(int entryId)
    {
        throw new NotImplementedException();
    }
}