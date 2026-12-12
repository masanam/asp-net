using Microsoft.EntityFrameworkCore;
using TaskManagerAPI.Data;
using TaskManagerAPI.Interfaces;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Repositories;

public class SqlTaskRepository : ITaskRepository
{
    private readonly AppDbContext _db;
    public SqlTaskRepository(AppDbContext db) => _db = db;

    public async Task<IEnumerable<TaskItem>> GetAllByUserAsync(int userId)=>
        await _db.Tasks.Where(t => t.UserId == userId)
                       .AsNoTracking()
                       .OrderByDescending( t => t.CreatedAt)
                       .ToListAsync(); 
    public async Task<TaskItem?> GetByIdAsync(int id, int userId) =>
        await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

    public async Task<TaskItem> CreateAsync(TaskItem task)
    {
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();
        return task;
    }   

    public async Task UpdateAsync(TaskItem task)
    {
        _db.Tasks.Update(task);
        await _db.SaveChangesAsync();
    }   
    public async Task<bool> DeleteAsync(int id, int userId)
    {
        var task = await GetByIdAsync(id, userId);
        if (task is null) return false;

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();
        return true;
    }  

    public async Task<bool> ExistsAsync(int id) =>
        await _db.Tasks.AnyAsync(t => t.Id == id);

}