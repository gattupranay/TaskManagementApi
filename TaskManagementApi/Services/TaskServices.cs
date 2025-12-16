using System.Collections.Generic;
using TaskManagementApi.Models;
using TaskManagementApi.Repositories;
using TaskManagementApi.Validators;

namespace TaskManagementApi.Services
{
    /// <summary>
    /// Service interface - defines what operations our service provides
    /// </summary>
    public interface ITaskService
    {
        (bool success, Models.Task? task, List<string> errors) CreateTask(Models.Task task);
        (bool success, Models.Task? task, List<string> errors) UpdateTask(Models.Task task);
        List<Models.Task> GetAllTasks();
        Models.Task? GetTaskById(int id);
    }

    /// <summary>
    /// Service layer - coordinates between repository (data) and validator (rules)
    /// This is where the business logic lives
    /// Think of it as the "brain" that makes decisions
    /// </summary>
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repository;
        private readonly ITaskValidator _validator;

        // Constructor - Dependency Injection happens here
        // Instead of creating repository and validator ourselves, they're "injected"
        // This makes testing easier and follows the DI principle mentioned in requirements
        public TaskService(ITaskRepository repository, ITaskValidator validator)
        {
            _repository = repository;
            _validator = validator;
        }

        /// <summary>
        /// Create a new task
        /// Steps: 
        /// 1. Validate the task
        /// 2. If valid, save it
        /// 3. Return result with success status and any errors
        /// </summary>
        public (bool success, Models.Task? task, List<string> errors) CreateTask(Models.Task task)
        {
            // Get all existing tasks to check validation rules (like the 100 task limit)
            var existingTasks = _repository.GetAll();

            // Validate the task
            var (isValid, errors) = _validator.ValidateTask(task, existingTasks);

            if (!isValid)
            {
                // Validation failed - return errors
                return (false, null, errors);
            }

            // Validation passed - save the task
            var createdTask = _repository.Add(task);
            return (true, createdTask, new List<string>());
        }

        /// <summary>
        /// Update an existing task
        /// Similar to Create, but checks if task exists first
        /// </summary>
        public (bool success, Models.Task? task, List<string> errors) UpdateTask(Models.Task task)
        {
            // Check if task exists
            var existingTask = _repository.GetById(task.Id);
            if (existingTask == null)
            {
                return (false, null, new List<string> { $"Task with ID {task.Id} not found." });
            }

            // Get all tasks for validation
            var allTasks = _repository.GetAll();

            // Validate the updated task
            var (isValid, errors) = _validator.ValidateTask(task, allTasks);

            if (!isValid)
            {
                return (false, null, errors);
            }

            // Update the task
            var updatedTask = _repository.Update(task);
            return (true, updatedTask, new List<string>());
        }

        /// <summary>
        /// Get all tasks - simple pass-through to repository
        /// </summary>
        public List<Models.Task> GetAllTasks()
        {
            return _repository.GetAll();
        }

        /// <summary>
        /// Get a specific task by ID
        /// </summary>
        public Models.Task? GetTaskById(int id)
        {
            return _repository.GetById(id);
        }
    }
}