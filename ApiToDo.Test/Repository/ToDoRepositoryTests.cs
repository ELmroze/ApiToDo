using ApiToDo.Data;
using ApiToDo.Entities;
using ApiToDo.Repositories;
using FakeItEasy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiToDo.Test.Repository
{
    public class ToDoRepositoryTests
    {
        private DataContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<DataContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) 
                .Options;

            return new DataContext(options);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllToDos()
        {
            //Arrange
            var context = GetInMemoryDbContext();
            var repository = new ToDoRepository(context);
            var toDo1 = new ToDo
            {
                Title = "Test Title 1",
                Description = "Test Description 1",
                ExpiryDate = DateTime.Now.AddDays(1),
                PercentComplete = 0,
                IsDone = false
            };
            var toDo2 = new ToDo
            {
                Title = "Test Title 2",
                Description = "Test Description 2",
                ExpiryDate = DateTime.Now.AddDays(2),
                PercentComplete = 0,
                IsDone = false
            };

            await repository.CreateAsync(toDo1);
            await repository.CreateAsync(toDo2);

            //Act
            var result = await repository.GetAllAsync();

            //Assert
            result.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnCorrectToDo()
        {
            //Arrange
            var context = GetInMemoryDbContext();
            var repository = new ToDoRepository(context);
            var toDo = new ToDo
            {
                Title = "Test Title",
                Description = "Test Description",
                ExpiryDate = DateTime.Now.AddDays(1),
                PercentComplete = 0,
                IsDone = false
            };
            await repository.CreateAsync(toDo);

            //Act
            var result = await repository.GetByIdAsync(toDo.Id);

            //Assert
            result.Should().NotBeNull();
            result.Title.Should().Be("Test Title");
        }

        [Fact]
        public async Task GetByTodayAsync_ShouldReturnToDosExpiringToday()
        {
            //Arrange
            var context = GetInMemoryDbContext();
            var repository = new ToDoRepository(context);
            var toDoToday = new ToDo
            {
                Title = "Test Title1",
                Description = "Test Description",
                ExpiryDate = DateTime.Now,
                PercentComplete = 0,
                IsDone = false
            };
            var toDoTomorrow= new ToDo
            {
                Title = "Test Title2",
                Description = "Test Description",
                ExpiryDate = DateTime.Now.AddDays(1),
                PercentComplete = 0,
                IsDone = false
            };
            await repository.CreateAsync(toDoToday);
            await repository.CreateAsync(toDoTomorrow);
            //Act
            var result = await repository.GetByTodayAsync();

            //Assert

            result.Should().HaveCount(1);
            result.First().Title.Should().Be("Test Title1");
        }

        [Fact] 
        public async Task GetByNextDayAsync_ShouldReturnToDosExpiringNextDay()
        {
            //Arrange
            var context = GetInMemoryDbContext();
            var repository = new ToDoRepository(context);
            var toDoTomorrow = new ToDo
            {
                Title = "Test Title1",
                Description = "Test Description",
                ExpiryDate = DateTime.Now.AddDays(1),
                PercentComplete = 0,
                IsDone = false
            };
            var toDoDayAfterTomorrow = new ToDo
            {
                Title = "Test Title2",
                Description = "Test Description",
                ExpiryDate = DateTime.Now.AddDays(2),
                PercentComplete = 0,
                IsDone = false
            };
            await repository.CreateAsync(toDoTomorrow);
            await repository.CreateAsync(toDoDayAfterTomorrow);

            //Act
            var result = await repository.GetByNextDayAsync();

            //Assert
            result.Should().HaveCount(1);
            result.First().Title.Should().Be("Test Title1");
        }

        [Fact]
        public async Task GetByWeekAsync_ShouldReturnToDosExpiringThisWeek()
        {
            //Arrange
            var context = GetInMemoryDbContext();
            var repository = new ToDoRepository(context);
            var toDoInWeek = new ToDo
            {
                Title = "Test Title1",
                Description = "Test Description",
                ExpiryDate = DateTime.Now.AddDays(3),
                PercentComplete = 0,
                IsDone = false
            };
            var toDoNextWeek = new ToDo
            {
                Title = "Test Title2",
                Description = "Test Description",
                ExpiryDate = DateTime.Now.AddDays(8),
                PercentComplete = 0,
                IsDone = false
            };
            await repository.CreateAsync(toDoInWeek);
            await repository.CreateAsync(toDoNextWeek);

            //Act
            var result = await repository.GetByWeekAsync();

            //Assert
            result.Should().HaveCount(1);
            result.First().Title.Should().Be("Test Title1");
        }

        [Fact]
        public async Task CreateAsync_ShouldAddToDoDatabase()
        {
            //Arrange
            var context = GetInMemoryDbContext();
            var repository = new ToDoRepository(context);

            var toDo = new ToDo
            {
                Title = "Test Title",
                Description = "Test Description",
                ExpiryDate = DateTime.Now.AddDays(1),
                PercentComplete = 0,
                IsDone = false
            };

            //Act
            await repository.CreateAsync(toDo);
            var toDos = await repository.GetAllAsync();

            //Assert
            toDos.Should().HaveCount(1);
            toDos.First().Title.Should().Be("Test Title");
        }

        [Fact]
        public async Task UpdateAsync_ShouldModifyExistingToDo()
        {
            //Arrange
            var context = GetInMemoryDbContext();
            var repository = new ToDoRepository(context);
            var toDo = new ToDo
            {
                Title = "Test Title",
                Description = "Test Description",
                ExpiryDate = DateTime.Now.AddDays(1),
                PercentComplete = 0,
                IsDone = false
            };
            await repository.CreateAsync(toDo);

            //Act
            toDo.Title = "Updated Title";
            toDo.PercentComplete = 50;
            await repository.UpdateAsync(toDo);
            var updatedToDo = await repository.GetByIdAsync(toDo.Id);

            //Assert
            updatedToDo.Title.Should().Be("Updated Title");
            updatedToDo.PercentComplete.Should().Be(50);
        }

        [Fact]
        public async Task DeleteAsync_ShouldRemoveToDoFromDatabase()
        {
            //Arrange
            var context = GetInMemoryDbContext();
            var repository = new ToDoRepository(context);

            var toDo = new ToDo
            {
                Title = "Test Title",
                Description = "Test Description",
                ExpiryDate = DateTime.Now.AddDays(3),
                PercentComplete = 0,
                IsDone = false
            };
            await repository.CreateAsync(toDo);

            //Act
            await repository.DeleteAsync(toDo.Id);
            var toDos = await repository.GetAllAsync();

            //Assert
            toDos.Should().BeEmpty();
        }

        [Theory]
        [InlineData(25)]
        [InlineData(50)]
        public async Task PatchPercentCompleteAsync_ShouldUpdatePercentComplete(int percentComplete)
        {
            //Arrange
            var context = GetInMemoryDbContext();
            var repository = new ToDoRepository(context);
            var toDo = new ToDo
            {
                Title = "Test Title",
                Description = "Test Description",
                ExpiryDate = DateTime.Now.AddDays(1),
                PercentComplete = 0,
                IsDone = false
            };
            await repository.CreateAsync(toDo);

            //Act
            await repository.PatchPercentCompleteAsync(toDo.Id, percentComplete);
            var updatedToDo = await repository.GetByIdAsync(toDo.Id);

            //Assert
            updatedToDo.PercentComplete.Should().Be(percentComplete);
        }

        [Fact]
        public async Task PatchDoneAsync_ShouldUpdateIsDone()
        {
            //Arrange
            var context = GetInMemoryDbContext();
            var repository = new ToDoRepository(context);
            var toDo = new ToDo
            {
                Title = "Test Title",
                Description = "Test Description",
                ExpiryDate = DateTime.Now.AddDays(1),
                PercentComplete = 0,
                IsDone = false
            };
            await repository.CreateAsync(toDo);

            //Act
            await repository.PatchDoneAsync(toDo.Id);
            var updatedToDo = await repository.GetByIdAsync(toDo.Id);

            //Assert
            updatedToDo.IsDone.Should().BeTrue();
        }

        [Fact]
        public async Task CheckIfExist_ShouldReturnTrueIfToDoExists()
        {
            //Arrange
            var context = GetInMemoryDbContext();
            var repository = new ToDoRepository(context);
            var toDo = new ToDo
            {
                Title = "Test Title",
                Description = "Test Description",
                ExpiryDate = DateTime.Now.AddDays(1),
                PercentComplete = 0,
                IsDone = false
            };
            await repository.CreateAsync(toDo);

            //Act
            var exists = await repository.CheckIfExist(toDo.Id);
            var notExists = await repository.CheckIfExist(999); // Non-existing ID

            //Assert
            exists.Should().BeTrue();
            notExists.Should().BeFalse();
        }
    }
}
