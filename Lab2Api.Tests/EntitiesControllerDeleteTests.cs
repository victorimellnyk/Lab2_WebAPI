using Lab2Api.Controllers;
using Lab2Api.DTOs;
using Lab2Api.Services;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Lab2Api.Tests;

public class EntitiesControllerDeleteTests
{
    [Fact]
    public async Task Delete_ExistingEntity_ReturnsNoContent()
    {
        var service = new StubEntityService();
        service.ExistingIds.Add(1);
        var controller = new EntitiesController(service);

        var result = await controller.Delete(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_NonExistingEntity_ReturnsNotFound()
    {
        var controller = new EntitiesController(new StubEntityService());

        var result = await controller.Delete(999);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Delete_IdZero_ReturnsBadRequest()
    {
        var controller = new EntitiesController(new StubEntityService());

        var result = await controller.Delete(0);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Delete_NegativeId_ReturnsBadRequest()
    {
        var controller = new EntitiesController(new StubEntityService());

        var result = await controller.Delete(-1);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    private sealed class StubEntityService : IEntityService
    {
        public HashSet<int> ExistingIds { get; } = new();

        public Task<EntityResponseDto> CreateAsync(CreateEntityDto dto) =>
            throw new NotImplementedException();

        public Task<PagedResultDto<EntityResponseDto>> GetAllAsync(
            int page = 1,
            int pageSize = 10,
            string? search = null) =>
            throw new NotImplementedException();

        public Task<EntityResponseDto> UpdateAsync(int id, UpdateEntityDto dto) =>
            throw new NotImplementedException();

        public Task DeleteAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Id must be greater than 0");
            }

            if (!ExistingIds.Contains(id))
            {
                throw new KeyNotFoundException($"Entity with ID {id} not found");
            }

            ExistingIds.Remove(id);
            return Task.CompletedTask;
        }
    }
}
