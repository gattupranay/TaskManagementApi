using System;
using System.Collections.Generic;
using System.Linq;
using TaskManagementApi.Models;

namespace TaskManagementApi.Validators
{
    /// <summary>
    /// This class checks if tasks follow all the business rules
    /// Think of it as a "bouncer" that makes sure tasks are valid before they enter the system
    /// </summary>
    public interface ITaskValidator
    {
        (bool isValid, List<string> errors) ValidateTask(Models.Task task, List<Models.Task> existingTasks);
    }

    public class TaskValidator : ITaskValidator
    {

        // In a real application, this would come from a database or configuration
        private readonly HashSet<DateTime> _holidays = new HashSet<DateTime>
        {
            new DateTime(2024, 1, 1),   // New Year's Day
            new DateTime(2024, 7, 4),   // Independence Day
            new DateTime(2024, 12, 25), // Christmas
            new DateTime(2025, 1, 1),   // New Year's Day
            new DateTime(2025, 7, 4),   // Independence Day
            new DateTime(2025, 12, 25), // Christmas
            new DateTime(2026, 1 ,1),   // New Year's Day
            new DateTime(2026, 7, 4),   //Independence Day
            new DateTime(2026, 12, 25), // Christmas 

        };

        /// <summary>
        /// Main validation method - checks ALL rules
        /// Returns: (true/false, list of error messages)
        /// </summary>
        public (bool isValid, List<string> errors) ValidateTask(Models.Task task, List<Models.Task> existingTasks)
        {
            var errors = new List<string>();

            // Rule 1: Basic field validation
            if (string.IsNullOrWhiteSpace(task.Name))
            {
                errors.Add("Task name is required.");
            }

            // Rule 2: Due date cannot be in the past
            // We remove the time part to compare only dates
            if (task.DueDate.Date < DateTime.Now.Date)
            {
                errors.Add("Due date cannot be in the past.");
            }

            // Rule 3: Due date cannot be on a weekend
            if (task.DueDate.DayOfWeek == DayOfWeek.Saturday ||
                task.DueDate.DayOfWeek == DayOfWeek.Sunday)
            {
                errors.Add("Due date cannot be on a weekend.");
            }

            // Rule 4: Due date cannot be on a holiday
            if (_holidays.Contains(task.DueDate.Date))
            {
                errors.Add("Due date cannot be on a holiday.");
            }

            // Rule 5: Maximum 100 high-priority unfinished tasks with same due date
            if (task.Priority == Priority.High && task.Status != Status.Finished)
            {
                // Count how many high-priority, unfinished tasks already have this due date
                var highPriorityTasksOnSameDate = existingTasks
                    .Where(t => t.Id != task.Id) // Don't count the task we're updating
                    .Where(t => t.Priority == Priority.High)
                    .Where(t => t.Status != Status.Finished)
                    .Where(t => t.DueDate.Date == task.DueDate.Date)
                    .Count();

                if (highPriorityTasksOnSameDate >= 100)
                {
                    errors.Add($"Cannot have more than 100 high-priority unfinished tasks on {task.DueDate.Date:yyyy-MM-dd}.");
                }
            }

            // If errors list is empty, validation passed!
            return (errors.Count == 0, errors);
        }
    }
}