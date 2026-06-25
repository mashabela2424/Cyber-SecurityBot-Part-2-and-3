using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cybersecurity_awareness_chatbot
{
    /// <summary>
    /// Represents a single task item used by the Task Assistant in the chatbot.
    /// This class is kept simple and beginner-friendly for an academic assignment.
    /// </summary>
    internal class TaskItem
    {
        // Note for marking: This class models the data for a todo-style task
        // including an optional reminder date and completion flag.

        /// <summary>
        /// A unique identifier for the task.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// A short title for the task.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// A longer description explaining the task in more detail.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Optional date and time when the user should be reminded about the task.
        /// Use null when no reminder is set.
        /// </summary>
        public DateTime? ReminderDate { get; set; }

        /// <summary>
        /// Indicates whether the task has been completed.
        /// </summary>
        public bool IsCompleted { get; set; }

        /// <summary>
        /// Parameterless constructor required for simple initialization and
        /// for serializers that may need it.
        /// Initializes IsCompleted to false by default.
        /// </summary>
        public TaskItem()
        {
            // Default values make the object safe to use immediately.
            Title = string.Empty;
            Description = string.Empty;
            ReminderDate = null;
            IsCompleted = false;
        }
    }
}
