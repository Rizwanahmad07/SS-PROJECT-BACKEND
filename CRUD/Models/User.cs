public class User
{
    public int Id { get; set; }

    public string? Username { get; set; }   // ✅ match DB
    public string? Password { get; set; }

    public string? Role { get; set; }       // add only if exists in DB
}