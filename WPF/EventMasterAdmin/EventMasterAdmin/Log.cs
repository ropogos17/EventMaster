using System.IO;
using System.Windows;

namespace EventMasterAdmin
{
    /// <summary>
    /// Enumeration of different log types in the application.
    /// Used to categorize log entries and determine what data fields are required.
    /// </summary>
    public enum LogType
    {
        OpenApplication,
        CloseApplication,
        //Auth api
        Login,
        Logout,
        RefeshToken,
        GetUserProfile,
        //Admin api
        GetUsers,
        GetUser,
        GetUserEvents,
        DeleteUser,
        RestoreUser,
        GetRoles,
        ChangeUserRole,
        GetEventTypes,
        AddEventType,
        ModifyEventType,
        RemoveEventType,
        UpdateUserCoupons,
        ExportUsersCSV
    }

    /// <summary>
    /// Provides logging functionality for the application.
    /// Handles writing structured log entries to daily log files.
    /// </summary>
    public static class Log
    {
        /// <summary>
        /// Defines the data fields that should be logged for each log type.
        /// Maps log types to their required data fields.
        /// </summary>
        public static readonly Dictionary<LogType, List<string>> LogDataTypes = new()
        {
            { LogType.OpenApplication, [] },
            { LogType.CloseApplication, [] },
            // Auth api
            { LogType.Login, ["Email", "ResponseStatus"] },
            { LogType.Logout, ["Email", "ResponseStatus"] },
            { LogType.RefeshToken, ["Email", "ResponseStatus"] },
            { LogType.GetUserProfile, ["Email", "ResponseStatus"] },
            // Admin api
            { LogType.GetUsers, ["Email", "ResponseStatus", "UsersCount"] },
            { LogType.GetUser, ["Email", "ResponseStatus", "UserId"] },
            { LogType.GetUserEvents, ["Email", "ResponseStatus", "UserId", "EventsCount"] },
            { LogType.DeleteUser, ["Email", "ResponseStatus", "UserId"] },
            { LogType.RestoreUser, ["Email", "ResponseStatus", "UserId"] },
            { LogType.GetRoles, ["Email", "ResponseStatus", "RolesCount"] },
            { LogType.ChangeUserRole, ["Email", "ResponseStatus", "UserId", "Role"] },
            { LogType.GetEventTypes, ["Email", "ResponseStatus", "EventTypesCount"] },
            { LogType.AddEventType, ["Email", "ResponseStatus", "EventTypeName"] },
            { LogType.ModifyEventType, ["Email", "ResponseStatus", "OldEventTypeName", "NewEventTypeName"] },
            { LogType.RemoveEventType, ["Email", "ResponseStatus", "OldEventTypeName", "NewEventTypeName"] },
            { LogType.UpdateUserCoupons, ["Email", "ResponseStatus", "UserId", "CouponsCount"] },
            { LogType.ExportUsersCSV, ["Email", "ResponseStatus", "Path"] }
        };

        /// <summary>
        /// Returns the path of the log directory.
        /// Creates the directory if it doesn't exist.
        /// </summary>
        /// <returns>The absolute path to the log directory.</returns>
        public static string GetLogDirectoryPath()
        {
            string logDirectoryPath = "Logs";
            if (!Directory.Exists(logDirectoryPath))
            {
                Directory.CreateDirectory(logDirectoryPath);
            }

            return logDirectoryPath;
        }

        /// <summary>
        /// Writes a log entry to the appropriate log file.
        /// Creates a daily log file with the current date and appends the log entry.
        /// </summary>
        /// <param name="logData">The data fields to include in the log entry.</param>
        /// <param name="type">The type of log entry.</param>
        public static void WriteLog(List<string> logData, LogType type)
        {
            if (logData == null) return;

            string date = DateTime.Now.ToString("yyyy.MM.dd. HH:mm:ss");
            string logFilePath = Path.Combine(GetLogDirectoryPath(), $"{date[..10].Replace(".", "")}.log");
            logData.InsertRange(0, [$"{type}", date]);
            string logEntry = string.Join(";", logData);

            try
            {
                using StreamWriter sw = new(logFilePath, File.Exists(logFilePath));
                sw.WriteLine(logEntry);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error writing to log file: {ex.Message}");
            }
        }
    }
}