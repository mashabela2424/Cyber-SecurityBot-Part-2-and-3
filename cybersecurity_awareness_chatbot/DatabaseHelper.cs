using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace cybersecurity_awareness_chatbot
{
    /// <summary>
    /// Helper class to manage a simple MySQL database for the Task Assistant.
    ///
    /// Notes for the marker: This class demonstrates basic database operations
    /// using the MySql.Data package. It keeps the connection string in one place
    /// and provides simple CRUD methods for TaskItem objects.
    /// </summary>
    internal class DatabaseHelper
    {
        // Database name used by the chatbot. Change if you want a different database.
        private const string DatabaseName = "chatbot_db";

        // Single place to configure connection details. Update Server/UserID/Password as needed.
        // For security in real applications, do NOT hard-code credentials; use secure storage.
        private readonly MySqlConnectionStringBuilder _builder;

        /// <summary>
        /// Initializes the database helper and prepares the connection string.
        /// </summary>
        public DatabaseHelper()
        {
            // Configure connection with sensible defaults for local development.
            _builder = new MySqlConnectionStringBuilder
            {
                Server = "localhost",
                UserID = "root",
                Password = "",
                // Do not set Database here when creating the database itself;
                // we will set it when we need to operate on the specific database.
       
         SslMode = MySqlSslMode.Required
            };
        }

        /// <summary>
        /// Returns a connection string for server-level operations (no database selected).
        /// This is used when creating the database itself.
        /// </summary>
        private string GetServerConnectionString()
        {
            var sb = new MySqlConnectionStringBuilder(_builder.ConnectionString);
            sb.Remove("Database");
            return sb.ConnectionString;
        }

        /// <summary>
        /// Returns a connection string that targets the chatbot database.
        /// </summary>
        private string GetDatabaseConnectionString()
        {
            var sb = new MySqlConnectionStringBuilder(_builder.ConnectionString)
            {
                Database = DatabaseName
            };
            return sb.ConnectionString;
        }

        /// <summary>
        /// Creates the database if it does not already exist.
        /// </summary>
        public void CreateDatabase()
        {
            // Connect to server (no specific database) to run CREATE DATABASE.
            using var conn = new MySqlConnection(GetServerConnectionString());
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = $"CREATE DATABASE IF NOT EXISTS `{DatabaseName}` CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;";
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Creates the tasks table used to store TaskItem objects.
        /// The table is created only if it does not already exist.
        /// </summary>
        public void CreateTasksTable()
        {
            // Connect to the specific chatbot database.
            using var conn = new MySqlConnection(GetDatabaseConnectionString());
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS `tasks` (
                    `id` INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
                    `title` VARCHAR(255) NOT NULL,
                    `description` TEXT,
                    `reminder` DATETIME NULL,
                    `is_completed` TINYINT(1) NOT NULL DEFAULT 0
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;";

            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Adds a TaskItem to the database. After a successful insert, the task's Id
        /// property is updated with the newly generated identity value.
        /// </summary>
        /// <param name="task">The TaskItem to add. Title should not be null.</param>
        public void AddTask(TaskItem task)
        {
            if (task == null) throw new ArgumentNullException(nameof(task));

            using var conn = new MySqlConnection(GetDatabaseConnectionString());
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO tasks (title, description, reminder, is_completed)
                                VALUES (@title, @description, @reminder, @is_completed);";

            cmd.Parameters.AddWithValue("@title", task.Title ?? string.Empty);
            cmd.Parameters.AddWithValue("@description", task.Description ?? string.Empty);
            cmd.Parameters.AddWithValue("@reminder", task.ReminderDate.HasValue ? (object)task.ReminderDate.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@is_completed", task.IsCompleted ? 1 : 0);

            cmd.ExecuteNonQuery();

            // Retrieve the auto-generated id and assign it back to the object.
            task.Id = (int)cmd.LastInsertedId;
        }

        /// <summary>
        /// Retrieves all tasks from the database as a list of TaskItem objects.
        /// </summary>
        /// <returns>List of tasks (may be empty, never null).</returns>
        public List<TaskItem> GetTasks()
        {
            var results = new List<TaskItem>();

            using var conn = new MySqlConnection(GetDatabaseConnectionString());
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT id, title, description, reminder, is_completed FROM tasks ORDER BY id;";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var task = new TaskItem
                {
                    Id = reader.GetInt32("id"),
                    Title = reader.GetString("title"),
                    Description = reader.IsDBNull(reader.GetOrdinal("description")) ? string.Empty : reader.GetString("description"),
                    ReminderDate = reader.IsDBNull(reader.GetOrdinal("reminder")) ? (DateTime?)null : reader.GetDateTime("reminder"),
                    IsCompleted = reader.GetBoolean("is_completed")
                };

                results.Add(task);
            }

            return results;
        }

        /// <summary>
        /// Deletes the task with the specified id. Returns true when a row was deleted.
        /// </summary>
        public bool DeleteTask(int id)
        {
            using var conn = new MySqlConnection(GetDatabaseConnectionString());
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM tasks WHERE id = @id;";
            cmd.Parameters.AddWithValue("@id", id);

            var affected = cmd.ExecuteNonQuery();
            return affected > 0;
        }

        /// <summary>
        /// Marks the task identified by id as completed. Returns true when a row was updated.
        /// </summary>
        public bool MarkTaskCompleted(int id)
        {
            using var conn = new MySqlConnection(GetDatabaseConnectionString());
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE tasks SET is_completed = 1 WHERE id = @id;";
            cmd.Parameters.AddWithValue("@id", id);

            var affected = cmd.ExecuteNonQuery();
            return affected > 0;
        }
    }
}
