using TaskManagerAPI.Interfaces;
using TaskManagerAPI.Models;
using TaskManagerAPI.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Caching.Memory;

namespace TaskManagerAPI.Services;

public class TaskService
{
    private readonly ITaskRepository _repo;
    private readonly IHubContext<TaskHub> _hub;
    private readonly IMemoryCache _cache;

    public TaskService(
        ITaskRepository repo,
        IHubContext<TaskHub> hub,
        IMemoryCache cache)
    {
        _repo = repo;
        _hub = hub;
        _cache = cache;
    }

    public async Task<IEnumerable<TaskItem>> GetUserTaskAsync(int userId)
    {
        return await _repo.GetAllByUserAsync(userId);
    }
}