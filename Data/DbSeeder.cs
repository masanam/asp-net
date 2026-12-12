using TaskManagerAPI.Models;

namespace TaskManagerAPI.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if(db.Users.Any()) return;

        var user = new User{ Name ="Admin", Email ="admin@taskmanager.com", PasswordHash ="hashed"};
        db.Users.Add(user);
        await db.SaveChangesAsync();

        db.Tasks.AddRange (
            new TaskItem{ Title ="Setup Project", IsCompleted = true, UserId = user.Id},
            new TaskItem{ Title ="Connect Database", UserId = user.Id},
            new TaskItem{ Title ="Build Rest API", IsCompleted = true, UserId = user.Id}
        );
        await  db.SaveChangesAsync();
    }
}