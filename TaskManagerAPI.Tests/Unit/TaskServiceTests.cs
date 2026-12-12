using TaskManagerAPI.Interfaces;
using TaskManagerAPI.Models;
using TaskManagerAPI.Services;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Caching.Memory;
using TaskManagerAPI.Hubs;
using Xunit;
using Moq;

namespace TaskManagerAPI.Tests.Unit;

public class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _repo = new();
    private readonly Mock<IHubContext<TaskHub>> _hub = new();
    private readonly Mock<IMemoryCache> _cache = new();

    private TaskService CreateSut() =>
        new(_repo.Object, _hub.Object, _cache.Object);

    [Fact]
    public async Task GetUserTasksAsync_ReturnsMappedDtos()
    {
        _repo.Setup(r => r.GetAllByUserAsync(1))
            .ReturnsAsync(new List<TaskItem>
            {
                new() { Id = 1, Title = "Task 1", UserId = 1 },
                new() { Id = 2, Title = "Task 2", UserId = 1 }
            });

        var result = (await CreateSut().GetUserTaskAsync(1)).ToList();

        Assert.Equal(2, result.Count);
        Assert.Equal("Task 1", result[0].Title);
    }
}