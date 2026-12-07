using System.Security.Cryptography;

namespace mrp.Backend.Services;
public static class PwHasher
{
    private const int SaltSize = 16; // 128 bit
    private const int HashSize = 32; // 256 bit
    private const int Iterations = 100000;
    private static readonly HashAlgorithmName _hashAlgorithm = HashAlgorithmName.SHA256;

    public static string CreateHash(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, _hashAlgorithm, HashSize);
        return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

//first parameter is the password that just came in with the request
//second parameter is the hash that is stored in the database
    public static bool VerifyHash(string password, string storedHash)
    {
        string[] _hashComponents = storedHash.Split(':');
        if (_hashComponents.Length != 2){
            return false; // Invalid hash format
        }
        else{
            byte[] salt = Convert.FromBase64String(_hashComponents[0]);
            byte[] hash = Convert.FromBase64String(_hashComponents[1]);
        //Erstelle einen neuen Hash mit dem übergebenen Passwort und dem gespeicherten Salt
        //restliche Parameter sind gleich wie beim Erstellen des Hashes - kommt aus der Klassenkonstanten
            byte[] computedHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, _hashAlgorithm, HashSize);
        //fixed time equals verhindert timing attacks -- Berechnung dauert immer gleich lang.
            return CryptographicOperations.FixedTimeEquals(computedHash, hash);
        }
    }
}