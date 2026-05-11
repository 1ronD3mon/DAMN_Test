using SQLite;
using DAMN.Models;

namespace DAMN.Services;

public class UserDatabase
{
    private readonly SQLiteAsyncConnection db;

    public UserDatabase(string dbPath)
    {
        db = new SQLiteAsyncConnection(dbPath);
        db.CreateTableAsync<User>().Wait();
        db.CreateTableAsync<Pet>().Wait();
        db.CreateTableAsync<Appointment>().Wait();
    }

    // Register a new user
    public async Task<int> RegisterUserAsync(User user)
    {
        // Optional: check if email exists first
        var existing = await GetUserByEmailAsync(user.Email);
        if (existing != null)
            throw new Exception("Email already registered");

        return await db.InsertAsync(user);
    }

    // Login user by email and password
    public async Task<User?> LoginUserAsync(string email, string password)
    {
        var user = await GetUserByEmailAsync(email);
        if (user == null)
            return null;

        // For now, compare password hash directly (replace with proper hashing in production)
        if (user.PasswordHash == password)
            return user;

        return null;
    }

    // ------------------- Users -------------------

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        return await db.Table<User>()
                       .Where(u => u.Email == email)
                       .FirstOrDefaultAsync();
    }

    public async Task<int> AddUserAsync(User user)
    {
        return await db.InsertAsync(user);
    }

    // ------------------- Pets -------------------

    public async Task<List<Pet>> GetUserPetsAsync(int userId)
    {
        return await db.Table<Pet>()
                       .Where(p => p.UserId == userId)
                       .ToListAsync();
    }

    public async Task<int> AddPetAsync(Pet pet)
    {
        return await db.InsertAsync(pet);
    }

    // ------------------- Appointments -------------------

    public async Task<List<Appointment>> GetUserAppointmentsAsync(int userId)
    {
        return await db.Table<Appointment>()
                       .Where(a => a.PetId != 0) // Or join with Pet table if needed
                       .ToListAsync();
    }

    public async Task<int> AddAppointmentAsync(Appointment appointment)
    {
        return await db.InsertAsync(appointment);
    }
}