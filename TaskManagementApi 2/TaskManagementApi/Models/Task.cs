using System;

namespace TaskManagementApi.Models
{
    /// <summary>
    /// Represents a task in the system
    /// This is our main data structure that holds all task information
    /// </summary>
    public class Task
    {
        // Unique identifier for each task (like an ID card number)
        public int Id { get; set; }

        // Name/Title of the task (required, can't be empty)
        public string Name { get; set; } = string.Empty;

        // Detailed description of what needs to be done
        public string Description { get; set; } = string.Empty;

        // When the task must be completed by
        public DateTime DueDate { get; set; }

        // When work on the task began
        public DateTime? StartDate { get; set; }

        // When the task was actually completed (null if not finished)
        public DateTime? EndDate { get; set; }

        // How important this task is
        public Priority Priority { get; set; }

        // Current state of the task
        public Status Status { get; set; }

        // Constructor - creates a new task with default values
        public Task()
        {
            Status = Status.New; // All new tasks start as "New"
            Priority = Priority.Medium; // Default priority is Medium
        }
    }

    /// <summary>
    /// Priority levels for tasks
    /// Enum means these are the ONLY valid values
    /// </summary>
    public enum Priority
    {
        Low = 0,
        Medium = 1,
        High = 2
    }

    /// <summary>
    /// Status options for tasks
    /// Shows what stage the task is in
    /// </summary>
    public enum Status
    {
        New = 0,
        InProgress = 1,
        Finished = 2
    }
}