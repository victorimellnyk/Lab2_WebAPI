using Lab2Api.DTOs;
using Lab2Api.Infrastructure;
using Lab2Api.Models;
using Lab2Api.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Lab2Api.Tests;

public class EntityDeleteIntegrationTests
{
    [Fact]
    public async Task DeleteAsync_ExistingEntity_RemovesEntityFromSqliteDatabase()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var entity = new Entity
        {
            Name = "SQLite entity",
            Description = "Entity stored in SQLite in-memory database"
        };
        context.Entities.Add(entity);
        await context.SaveChangesAsync();

        var service = new EntityService(context);

        await service.DeleteAsync(entity.Id);

        Assert.False(await context.Entities.AnyAsync(item => item.Id == entity.Id));
    }
}
