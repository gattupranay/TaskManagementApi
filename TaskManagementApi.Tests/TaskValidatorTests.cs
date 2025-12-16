using System;
using System.Collections.Generic;
using TaskManagementApi.Models;
using TaskManagementApi.Validators;
using Xunit;

namespace TaskManagementApi.Tests
{
    public class TaskValidatorTests
    {
        private readonly TaskValidator _validator;

        public TaskValidatorTests()
        {
            _validator = new TaskValidator();
        }

        [Fact]
        public void ValidateTask_WithValidTask_ReturnsTrue()
        {
            var task = new Models.Task
            {
                Name = "Test Task",
                Description = "A valid task",
                DueDate = DateTime.Now.AddDays(7),
                Priority = Priority.Medium,
                Status = Status.New
            };

            while (task.DueDate.DayOfWeek == DayOfWeek.Saturday || 
                   task.DueDate.DayOfWeek == DayOfWeek.Sunday)
            {
                task.DueDate = task.DueDate.AddDays(1);
            }

            var (isValid, errors) = _validator.ValidateTask(task, new List<Models.Task>());

            Assert.True(isValid);
            Assert.Empty(errors);
        }

        [Fact]
        public void ValidateTask_WithPastDueDate_ReturnsFalse()
        {
            var task = new Models.Task
            {
                Name = "Test Task",
                DueDate = DateTime.Now.AddDays(-1),
                Priority = Priority.Low,
                Status = Status.New
            };

            var (isValid, errors) = _validator.ValidateTask(task, new List<Models.Task>());

            Assert.False(isValid);
            Assert.Contains("Due date cannot be in the past", errors[0]);
        }

        [Fact]
        public void ValidateTask_WithWeekendDueDate_ReturnsFalse()
        {
            var saturday = DateTime.Now.AddDays(1);
            while (saturday.DayOfWeek != DayOfWeek.Saturday)
            {
                saturday = saturday.AddDays(1);
            }

            var task = new Models.Task
            {
                Name = "Test Task",
                DueDate = saturday,
                Priority = Priority.Low,
                Status = Status.New
            };

            var (isValid, errors) = _validator.ValidateTask(task, new List<Models.Task>());

            Assert.False(isValid);
            Assert.Contains("Due date cannot be on a weekend", errors[0]);
        }

        [Fact]
        public void ValidateTask_WithHolidayDueDate_ReturnsFalse()
        {
            var task = new Models.Task
            {
                Name = "Test Task",
                DueDate = new DateTime(2026, 1, 1),
                Priority = Priority.Low,
                Status = Status.New
            };

            var (isValid, errors) = _validator.ValidateTask(task, new List<Models.Task>());

            Assert.False(isValid);
            Assert.Contains("Due date cannot be on a holiday", errors[0]);
        }

        [Fact]
        public void ValidateTask_WithEmptyName_ReturnsFalse()
        {
            var task = new Models.Task
            {
                Name = "",
                DueDate = DateTime.Now.AddDays(5),
                Priority = Priority.Low,
                Status = Status.New
            };

            var (isValid, errors) = _validator.ValidateTask(task, new List<Models.Task>());

            Assert.False(isValid);
            Assert.Contains("Task name is required", errors[0]);
        }

        [Fact]
        public void ValidateTask_With100HighPriorityTasksOnSameDate_ReturnsFalse()
        {
            var testDate = new DateTime(2026, 6, 16);

            var existingTasks = new List<Models.Task>();
            for (int i = 0; i < 100; i++)
            {
                existingTasks.Add(new Models.Task
                {
                    Id = i + 1,
                    Name = $"Existing Task {i}",
                    DueDate = testDate,
                    Priority = Priority.High,
                    Status = Status.New
                });
            }

            var newTask = new Models.Task
            {
                Id = 101,
                Name = "101st High Priority Task",
                DueDate = testDate,
                Priority = Priority.High,
                Status = Status.New
            };

            var (isValid, errors) = _validator.ValidateTask(newTask, existingTasks);

            Assert.False(isValid);
            Assert.Contains("Cannot have more than 100 high-priority unfinished tasks", errors[0]);
        }

        [Fact]
        public void ValidateTask_With99HighPriorityTasksOnSameDate_ReturnsTrue()
        {
            var testDate = new DateTime(2026, 6, 16);

            var existingTasks = new List<Models.Task>();
            for (int i = 0; i < 99; i++)
            {
                existingTasks.Add(new Models.Task
                {
                    Id = i + 1,
                    Name = $"Existing Task {i}",
                    DueDate = testDate,
                    Priority = Priority.High,
                    Status = Status.New
                });
            }

            var newTask = new Models.Task
            {
                Id = 100,
                Name = "100th High Priority Task",
                DueDate = testDate,
                Priority = Priority.High,
                Status = Status.New
            };

            var (isValid, errors) = _validator.ValidateTask(newTask, existingTasks);

            Assert.True(isValid);
            Assert.Empty(errors);
        }

        [Fact]
        public void ValidateTask_HighPriorityFinishedTask_DoesNotCountTowardLimit()
        {
            var testDate = new DateTime(2026, 6, 16);

            var existingTasks = new List<Models.Task>();
            for (int i = 0; i < 100; i++)
            {
                existingTasks.Add(new Models.Task
                {
                    Id = i + 1,
                    Name = $"Finished Task {i}",
                    DueDate = testDate,
                    Priority = Priority.High,
                    Status = Status.Finished
                });
            }

            var newTask = new Models.Task
            {
                Id = 101,
                Name = "New Task",
                DueDate = testDate,
                Priority = Priority.High,
                Status = Status.New
            };

            var (isValid, errors) = _validator.ValidateTask(newTask, existingTasks);

            Assert.True(isValid);
            Assert.Empty(errors);
        }
    }
}