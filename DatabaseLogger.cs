// -----------------------------------------------------------------------
// <copyright file="DatabaseLogger.cs" company="IST-41">
// Copyright (c) IST-41. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace LoggingSystem
{
    using System;
    using System.Globalization;

    /// <summary>
    /// Имитация записи событий в базу данных.
    /// Строка подключения в журнал не попадает.
    /// </summary>
    internal sealed class DatabaseLogger : ILogger
    {
        private readonly string connectionName;

        /// <summary>
        /// Initializes a new instance of the <see cref="DatabaseLogger"/> class.
        /// </summary>
        /// <param name="connectionName">Имя базы без пароля и строки подключения.</param>
        /// <exception cref="ArgumentException">Имя базы не задано.</exception>
        public DatabaseLogger(string connectionName)
        {
            if (string.IsNullOrWhiteSpace(connectionName))
            {
                throw new ArgumentException("Имя базы не задано.", nameof(connectionName));
            }

            this.connectionName = connectionName;
        }

        /// <summary>
        /// Фиксирует событие как запись в базу.
        /// </summary>
        /// <param name="level">Уровень события.</param>
        /// <param name="message">Текст события.</param>
        public void Log(string level, string message)
        {
            Serilog.Log.Information("DatabaseLogger.Log: событие {Level} для базы {Database}", level, this.connectionName);
            string entry = LoggerHelper.Format(level, message);
            Serilog.Log.Debug("База настроена: {Configured}", this.connectionName.Length > 0);
            string line = string.Format(CultureInfo.InvariantCulture, "[DATABASE] {0}", entry);
            Console.WriteLine(line);
        }
    }
}
