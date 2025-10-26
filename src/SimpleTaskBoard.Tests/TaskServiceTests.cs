using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SimpleTaskBoard.src.SimpleTaskBoard.Api.Services;
using SimpleTaskBoard.src.SimpleTaskBoard.Core.Models;
using SimpleTaskBoard.src.SimpleTaskBoard.Infrastructure;
using Xunit;

namespace SimpleTaskBoard.Tests
{
    public class TaskServiceTests
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly TaskService _service;

        public TaskServiceTests()
        {
            // Create InMemory DB context
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _dbContext = new ApplicationDbContext(options);
            _dbContext.Database.EnsureCreated();

            // Seed test columns
            var todo = new Column { Id = Guid.NewGuid(), Name = "To Do", SortOrder = 1 };
            var inProgress = new Column { Id = Guid.NewGuid(), Name = "In Progress", SortOrder = 2 };
            _dbContext.Columns.AddRange(todo, inProgress);
            _dbContext.SaveChanges();

            _service = new TaskService(_dbContext);
        }

        [Fact]
        public async Task CreateAsync_Should_Add_Task()
        {
            // Arrange
            var column = _dbContext.Columns.First();
            var task = new TaskItem
            {
                Name = "Test Task",
                Description = "Unit Test Task",
                Deadline = DateTime.Now.AddDays(1),
                ColumnId = column.Id,
                AttachmentUrl = ""
            };

            // Act
            var result = await _service.CreateAsync(task);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Task", result.Name);
            Assert.Single(_dbContext.Tasks);
        }

        [Fact]
        public async Task GetAsync_Should_Return_Correct_Task()
        {
            // Arrange
            var column = _dbContext.Columns.First();
            var task = new TaskItem { Name = "GetTest", Description = "Get me", ColumnId = column.Id };
            _dbContext.Tasks.Add(task);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _service.GetAsync(task.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("GetTest", result.Name);
        }

        [Fact]
        public async Task UpdateAsync_Should_Modify_Task()
        {
            // Arrange
            var column = _dbContext.Columns.First();
            var task = new TaskItem { Name = "OldName", Description = "Update me", ColumnId = column.Id };
            _dbContext.Tasks.Add(task);
            await _dbContext.SaveChangesAsync();

            // Act
            task.Name = "UpdatedName";
            var result = await _service.UpdateAsync(task);

            // Assert
            Assert.Equal("UpdatedName", result.Name);
        }

        [Fact]
        public async Task DeleteAsync_Should_Remove_Task()
        {
            // Arrange
            var column = _dbContext.Columns.First();
            var task = new TaskItem { Name = "DeleteTest", Description = "Delete me", ColumnId = column.Id };
            _dbContext.Tasks.Add(task);
            await _dbContext.SaveChangesAsync();

            // Act
            await _service.DeleteAsync(task.Id);

            // Assert
            Assert.Empty(_dbContext.Tasks);
        }

        [Fact]
        public async Task MoveTaskAsync_Should_Change_Column_And_Order()
        {
            // Arrange
            var todo = _dbContext.Columns.First(c => c.Name == "To Do");
            var inProgress = _dbContext.Columns.First(c => c.Name == "In Progress");

            var task = new TaskItem
            {
                Name = "MoveMe",
                ColumnId = todo.Id,
                Description = "Get me",
                SortOrder = 1
            };
            _dbContext.Tasks.Add(task);
            await _dbContext.SaveChangesAsync();

            // Act
            await _service.MoveTaskAsync(task.Id, inProgress.Id, 5);
            var updated = await _dbContext.Tasks.FindAsync(task.Id);

            // Assert
            Assert.Equal(inProgress.Id, updated.ColumnId);
            Assert.Equal(5, updated.SortOrder);
        }

        [Fact]
        public async Task GetByColumnAsync_Should_Sort_Favorited_To_Top()
        {
            // Arrange
            var column = _dbContext.Columns.First();

            var t1 = new TaskItem { Name = "B-Task", Description = "Get me", Favorite = false, ColumnId = column.Id };
            var t2 = new TaskItem { Name = "A-Task", Description = "Get me", Favorite = true, ColumnId = column.Id };

            _dbContext.Tasks.AddRange(t1, t2);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _service.GetByColumnAsync(column.Id, sortAlphabetical: true);

            // Assert
            var ordered = result.ToList();
            Assert.Equal("A-Task", ordered.First().Name); // Favorite should come first
        }
    }
}