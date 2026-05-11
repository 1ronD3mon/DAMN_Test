using SQLite;

namespace DAMN.Models;

[Table("Appointments")]
public class Appointment
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public int PetId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty; // Feeding, Vaccination, Medication

    public DateTime Schedule { get; set; }

    public bool Done { get; set; } = false;
}