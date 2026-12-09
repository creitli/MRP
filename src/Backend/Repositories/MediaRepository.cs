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
        cmd.Parameters.AddWithValue("creator_id", newEntry.CreatorId);
        cmd.Parameters.AddWithValue("title", newEntry.Title);
        cmd.Parameters.AddWithValue("type", newEntry.Type);
        cmd.Parameters.AddWithValue("description", (object?)newEntry.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("release_year", (object?)newEntry.ReleaseYear ?? DBNull.Value);
        cmd.Parameters.AddWithValue("age_restriction", newEntry.AgeRestriction);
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

    //ausgewählte Genres werden aggregiert und in einem Array zurückgegeben
    private const string SelectTemplate = @"
    SELECT e.entry_id, e.creator_id, e.title, e.type, e.description,
           e.release_year, e.age_restriction,
           COALESCE(array_agg(g.genre) FILTER (WHERE g.genre IS NOT NULL), '{}') AS genres
    FROM entries e
    LEFT JOIN entry_genres g ON g.entry_id = e.entry_id ";
    public MediaEntry? GetById(int entryID)
    {

        using var cmd = _db.CreateCommand(SelectTemplate + "WHERE e.entry_id = @entry_id GROUP BY e.entry_id");
        cmd.Parameters.AddWithValue("entry_id", entryID);
        using var reader = cmd.ExecuteReader();
        return reader.Read()? MapEntry(reader) : null;
    }
    public List<MediaEntry> GetAll()
    {
        using var cmd = new NpgsqlCommand(SelectTemplate + "GROUP BY e.entry_id ORDER BY e.entry_id");
        using var reader = cmd.ExecuteReader();
        var entries = new List<MediaEntry>();
        while(reader.Read())
        {
            entries.Add(MapEntry(reader));
        }
        return entries;
    }
    public void UpdateEntry(MediaEntry entryUpdate)
    {
        //erstelle Transaktion, um mehrere SQL-Befehle auszuführen
        using var conn = _db.OpenConnection();
        using var trx = conn.BeginTransaction();
        //update entries table
        using var cmd = new NpgsqlCommand("UPDATE entries SET title = @title, type = @type, description = @description, release_year = @release_year, age_restriction = @age_restriction WHERE entry_id = @entry_id", conn, trx);
        cmd.Parameters.AddWithValue("entry_id", entryUpdate.Id);
        cmd.Parameters.AddWithValue("title", entryUpdate.Title);
        cmd.Parameters.AddWithValue("type", entryUpdate.Type);
        cmd.Parameters.AddWithValue("description", (object?)entryUpdate.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("release_year", (object?)entryUpdate.ReleaseYear ?? DBNull.Value);
        cmd.Parameters.AddWithValue("age_restriction", entryUpdate.AgeRestriction);
        cmd.ExecuteNonQuery();
        //lösche alle Genres für den Eintrag
        using var cmd2 = new NpgsqlCommand("DELETE FROM entry_genres WHERE entry_id = @entry_id", conn, trx);
        cmd2.Parameters.AddWithValue("entry_id",entryUpdate.Id);
        cmd2.ExecuteNonQuery();
        //füge die neuen Genres für den Eintrag hinzu
        foreach(string genre in entryUpdate.Genres)
        {
            using var cmd3 = new NpgsqlCommand("INSERT INTO entry_genres (entry_id, genre) VALUES(@entry_id, @genre)", conn, trx);
            cmd3.Parameters.AddWithValue("entry_id", entryUpdate.Id);
            cmd3.Parameters.AddWithValue("genre", genre);
            cmd3.ExecuteNonQuery(); 
        }
        trx.Commit();
        
    }
    public void DeleteEntry(int entryId)
    {
        //Zugehörige Genres werden laut DatenbankDef ON DELETE CASCADE gelöscht.
        using var cmd = _db.CreateCommand("DELETE FROM entries WHERE entry_id = @entry_id");
        cmd.Parameters.AddWithValue("entry_id", entryId);
        cmd.ExecuteNonQuery();
    }
    //Hilfsmethode, um die Datenbankergebnisse in ein MediaEntry-Objekt zu konvertieren
    private static MediaEntry MapEntry(NpgsqlDataReader reader)
    {
        return new MediaEntry
        {
            Id = reader.GetInt32(0),
            CreatorId = reader.GetInt32(1),
            Title = reader.GetString(2),
            Type = reader.GetString(3),
            Description = reader.IsDBNull(4) ? null : reader.GetString(4),
            ReleaseYear = reader.IsDBNull(5) ? null : reader.GetInt32(5),
            AgeRestriction = reader.GetInt32(6),
            Genres = reader.GetFieldValue<string[]>(7).ToList()
        };
    }
}