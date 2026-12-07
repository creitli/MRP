//Das ist nur ein Datenbehälter ohne Logik
//Aufgabe des Speicherns liegt bei der Repository-Klasse
namespace mrp.Backend.Models;
public sealed class User
{
    public required int Id { get; init; }
    public required string Username { get; init; }
    public required string PasswordHash { get; set;}
    public string? Email { get; set;} 
}
