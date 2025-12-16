using System.Collections.Generic;
using System.Linq;
using TaskManagementApi.Models;

namespace TaskManagementApi.Repositories
{
    /// <summary>
    /// Interface defines what operations we can do with tasks
    /// This is the "contract" that any repository must follow
    /// </summary>
    public interface ITaskRepository
    {
        List<Models.Task> GetAll();
        Models.Task? GetById(int id);
        Models.Task Add(Models.Task task);
        Models.Task? Update(Models.Task task);
        bool Delete(int id);
    }

    /// <summary>
    /// Repository handles storing and retrieving tasks
    /// For this assignment, we're using in-memory storage (a simple list)
    /// In a real application, this would connect to a database
    /// </summary>
    public class TaskRepository : ITaskRepository
    {
        // This is our "database" - just a list in memory
        // Static means all instances of this class share the same list
        private static List<Models.Task> _tasks = new List<Models.Task>();
        private static int _nextId = 1; // Counter for generating unique IDs

        /// <summary>
        /// Get all tasks from storage
        /// </summary>
        public List<Models.Task> GetAll()
        {
            return _tasks.ToList(); // Return a copy of the list
        }

        /// <summary>
        /// Find a specific task by its ID
        /// Returns null if not found
        /// </summary>
        public Models.Task? GetById(int id)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }

        /// <summary>
        /// Add a new task to storage
        /// Automatically assigns a unique ID
        /// </summary>
        public Models.Task Add(Models.Task task)
        {
            task.Id = _nextId++; // Assign ID and increment counter
            _tasks.Add(task);
            return task;
        }

        /// <summary>
        /// Update an existing task
        /// Returns null if task doesn't exist
        /// </summary>
        public Models.Task? Update(Models.Task task)
        {
            var existingTask = GetById(task.Id);
            if (existingTask == null)
            {
                return null; // Task not found
            }

            // Remove old version and add updated version
            _tasks.Remove(existingTask);
            _tasks.Add(task);
            return task;
        }

        /// <summary>
        /// Delete a task by ID
        /// Returns true if deleted, false if not found
        /// </summary>
        public bool Delete(int id)
        {
            var task = GetById(id);
            if (task == null)
            {
                return false;
            }

            _tasks.Remove(task);
            return true;
        }

        /// <summary>
        /// Utility method to clear all tasks (useful for testing)
        /// </summary>
        public void Clear()
        {
            _tasks.Clear();
            _nextId = 1;
        }
    }
}