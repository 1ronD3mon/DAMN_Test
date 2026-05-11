using SQLite;

namespace DAMN.Models;

[Table("Pets")]
public class Pet
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public int UserId { get; set; } // Foreign key to User

    public string Name { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty; // Dog, Cat, Other

    public string Breed { get; set; } = string.Empty;

    public int Age { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}