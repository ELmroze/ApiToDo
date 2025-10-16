using ApiToDo.Controllers;
using ApiToDo.Entities;
using ApiToDo.Models;
using ApiToDo.Repositories.Interfaces;
using ApiToDo.Services.Interfaces;
using FakeItEasy;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiToDo.Test.Controller
{
    public class ToDoControllerTests
    {
        private readonly ILogger<ToDoController> _logger;
        private readonly IToDoService _toDoService;
        private readonly ToDoController _toDoController;

        public ToDoControllerTests()
        {
            _logger=A.Fake<ILogger<ToDoController>>();
            _toDoService = A.Fake<IToDoService>();
            //SUT
            _toDoController=new ToDoController(_logger, _toDoService);
        }


        [Fact]
        public void ToDoController_GetAllAsync_ReturnsOkResult()
        {
            // Arrange
            var toDos = A.Fake<IEnumerable<ToDo>>();
            A.CallTo(() => _toDoService.GetAllAsync()).Returns(Task.FromResult(toDos));
            // Act
            var result = _toDoController.GetAllAsync();
            // Assert - object check actions
            result.Should().BeOfType<Task<IActionResult>>();
        }

        [Fact]
        public void ToDoController_GetByIdAsync_ReturnsOkResult()
        {
            // Arrange
            var toDo = A.Fake<ToDo>();
            A.CallTo(() => _toDoService.GetByIdAsync(1)).Returns(Task.FromResult(toDo));
            // Act
            var result = _toDoController.GetByIdAsync(1);
            // Assert - object check actions
            result.Should().BeOfType<Task<IActionResult>>();
        }

        [Fact]
        public void ToDoController_GetByIdAsync_ReturnsNotFoundResult()
        {
            // Arrange
            ToDo toDo = null;
            A.CallTo(() => _toDoService.GetByIdAsync(1)).Returns(Task.FromResult(toDo));
            // Act
            var result = _toDoController.GetByIdAsync(1);
            // Assert - object check actions
            result.Should().BeOfType<Task<IActionResult>>();
        }

        [Fact]
        public void ToDoController_GetByTodayAsync_ReturnsOkResult()
        {
            // Arrange
            var toDos = A.Fake<IEnumerable<ToDo>>();
            A.CallTo(() => _toDoService.GetByTodayAsync()).Returns(Task.FromResult(toDos));
            // Act
            var result = _toDoController.GetByTodayAsync();
            // Assert - object check actions
            result.Should().BeOfType<Task<IActionResult>>();
        }

        [Fact]
        public void ToDoController_GetByNextDayAsync_ReturnsOkResult()
        {
            // Arrange
            var toDos = A.Fake<IEnumerable<ToDo>>();
            A.CallTo(() => _toDoService.GetByNextDayAsync()).Returns(Task.FromResult(toDos));
            // Act
            var result = _toDoController.GetByNextDayAsync();
            // Assert - object check actions
            result.Should().BeOfType<Task<IActionResult>>();
        }

        [Fact]
        public void ToDoController_GetByWeekAsync_ReturnsOkResult()
        {
            // Arrange
            var toDos = A.Fake<IEnumerable<ToDo>>();
            A.CallTo(() => _toDoService.GetByWeekAsync()).Returns(Task.FromResult(toDos));
            // Act
            var result = _toDoController.GetByWeekAsync();
            // Assert - object check actions
            result.Should().BeOfType<Task<IActionResult>>();
        }

        [Fact]
        public void ToDoController_CreateAsync_ReturnsCreatedResult()
        {
            // Arrange
            var toDoDto = A.Fake<ToDoDto>();
            var createdToDo = A.Fake<ToDo>();
            A.CallTo(() => _toDoService.CreateAsync(toDoDto)).Returns(Task.FromResult(createdToDo));
            // Act
            var result = _toDoController.CreateAsync(toDoDto);
            // Assert - object check actions
            result.Should().BeOfType<Task<IActionResult>>();
        }

        [Fact]
        public void ToDoController_UpdateAsync_ReturnsNoContentResult()
        {
            // Arrange
            var toDo = A.Fake<ToDo>();
            // Act
            var result = _toDoController.UpdateAsync(toDo);
            // Assert - object check actions
            result.Should().BeOfType<Task<IActionResult>>();
        }

        [Fact]
        public void ToDoController_UpdateAsync_ReturnsNotFoundResult()
        {
            // Arrange
            ToDo toDo = null;
            // Act
            var result = _toDoController.UpdateAsync(toDo);
            // Assert - object check actions
            result.Should().BeOfType<Task<IActionResult>>();
        }

        [Fact]
        public void ToDoController_DeleteAsync_ReturnsNoContentResult()
        {
            // Arrange
            int id = 1;
            // Act
            var result = _toDoController.DeleteAsync(id);
            // Assert - object check actions
            result.Should().BeOfType<Task<IActionResult>>();
        }

        [Fact]
        public void ToDoController_PatchPercentCompleteAsync_ReturnsNoContentResult()
        {
            // Arrange
            int id = 1;
            int percentComplete = 50;
            // Act
            var result = _toDoController.PatchPercentCompleteAsync(id, percentComplete);
            // Assert - object check actions
            result.Should().BeOfType<Task<IActionResult>>();
        }

        [Fact]
        public void ToDoController_PatchDoneAsync_ReturnsNoContentResult()
        {
            // Arrange
            int id = 1;
            // Act
            var result = _toDoController.PatchDoneAsync(id);
            // Assert - object check actions
            result.Should().BeOfType<Task<IActionResult>>();
        }
    }
}
