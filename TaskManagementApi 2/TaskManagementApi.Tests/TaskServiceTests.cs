using System;
using System.Collections.Generic;
using TaskManagementApi.Models;
using TaskManagementApi.Repositories;
using TaskManagementApi.Services;
using TaskManagementApi.Validators;
using Xunit;

namespace TaskManagementApi.Tests
{
    public class TaskServiceTests
    {
        private readonly ITaskService _service;
        private readonly TaskRepository _repository;

        public TaskServiceTests()
        {
            _repository = new TaskRepository();
            _repository.Clear();
            var validator = new TaskValidator();
            _service = new TaskService(_repository, validator);
        }

        [Fact]
        public void CreateTask_WithValidTask_ReturnsSuccess()
        {
            var task = new Models.Task
            {
                Name = "Test Task",
                Description = "Test Description",
                DueDate = new DateTime(2026, 6, 16),
                Priority = Priority.Medium,
                Status = Status.New
            };

            var (success, createdTask, errors) = _service.CreateTask(task);

            Assert.True(success);
            Assert.NotNull(createdTask);
            Assert.Empty(errors);
            Assert.True(createdTask.Id > 0);
        }

        [Fact]
        public void CreateTask_WithInvalidTask_ReturnsFailure()
        {
            var task = new Models.Task
            {
                Name = "Invalid Task",
                DueDate = DateTime.Now.AddDays(-1),
                Priority = Priority.Low,
                Status = Status.New
            };

            var (success, createdTask, errors) = _service.CreateTask(task);

            Assert.False(success);
            Assert.Null(createdTask);
            Assert.NotEmpty(errors);
        }

        [Fact]
        public void UpdateTask_WithValidChanges_ReturnsSuccess()
        {
            var task = new Models.Task
            {
                Name = "Original Task",
                Description = "Original Description",
                DueDate = new DateTime(2026, 6, 16),
                Priority = Priority.Low,
                Status = Status.New
            };

            var (_, createdTask, _) = _service.CreateTask(task);

            createdTask!.Name = "Updated Task";
            createdTask.Description = "Updated Description";
            createdTask.Priority = Priority.High;

            var (success, updatedTask, errors) = _service.UpdateTask(createdTask);

            Assert.True(success);
            Assert.NotNull(updatedTask);
            Assert.Equal("Updated Task", updatedTask.Name);
            Assert.Equal(Priority.High, updatedTask.Priority);
            Assert.Empty(errors);
        }

        [Fact]
        public void UpdateTask_NonExistentTask_ReturnsFailure()
        {
            var task = new Models.Task
            {
                Id = 999,
                Name = "Non-existent Task",
                DueDate = new DateTime(2026, 6, 16),
                Priority = Priority.Low,
                Status = Status.New
            };

            var (success, updatedTask, errors) = _service.UpdateTask(task);

            Assert.False(success);
            Assert.Null(updatedTask);
            Assert.Contains("not found", errors[0]);
        }

        [Fact]
        public void UpdateTask_WithInvalidData_ReturnsFailure()
        {
            var task = new Models.Task
            {
                Name = "Original Task",
                DueDate = new DateTime(2026, 6, 16),
                Priority = Priority.Low,
                Status = Status.New
            };

            var (_, createdTask, _) = _service.CreateTask(task);

            createdTask!.DueDate = DateTime.Now.AddDays(-1);

            var (success, updatedTask, errors) = _service.UpdateTask(createdTask);

            Assert.False(success);
            Assert.Null(updatedTask);
            Assert.NotEmpty(errors);
        }

[Fact]
public void GetAllTasks_ReturnsAllTasks()
{
    var task1 = new Models.Task
    {
        Name = "Task 1",
        DueDate = new DateTime(2026, 6, 16), // Monday
        Priority = Priority.Low,
        Status = Status.New
    };

    var task2 = new Models.Task
    {
        Name = "Task 2",
        DueDate = new DateTime(2026, 6, 18), // Wednesday
        Priority = Priority.Medium,
        Status = Status.InProgress
    };

    _service.CreateTask(task1);
    _service.CreateTask(task2);

    var allTasks = _service.GetAllTasks();

    Assert.Equal(2, allTasks.Count);
}

        [Fact]
        public void GetTaskById_ExistingTask_ReturnsTask()
        {
            var task = new Models.Task
            {
                Name = "Test Task",
                DueDate = new DateTime(2026, 6, 16),
                Priority = Priority.Low,
                Status = Status.New
            };

            var (_, createdTask, _) = _service.CreateTask(task);

            var retrievedTask = _service.GetTaskById(createdTask!.Id);

            Assert.NotNull(retrievedTask);
            Assert.Equal(createdTask.Id, retrievedTask.Id);
            Assert.Equal("Test Task", retrievedTask.Name);
        }

        [Fact]
        public void GetTaskById_NonExistentTask_ReturnsNull()
        {
            var task = _service.GetTaskById(999);

            Assert.Null(task);
        }
    }
}