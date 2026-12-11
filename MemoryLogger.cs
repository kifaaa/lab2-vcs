// -----------------------------------------------------------------------
// <copyright file="MemoryLogger.cs" company="IST-41">
// Copyright (c) IST-41. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace LoggingSystem
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;

    /// <summary>
    /// Хранит события в оперативной памяти.
    /// Добавлен в ЛР №2 без изменения модуля Application.
    /// </summary>
    internal sealed class MemoryLogger : ILogger
    {
        private readonly List<string> entries = new List<string>();

        /// <summary>
        /// Gets сохранённые записи журнала.
        /// </summary>
        public IReadOnlyList<string> Entries
        {
            get { return this.entries; }
        }

        /// <summary>
        /// Добавляет событие в список в памяти.
        /// </summary>
        /// <param name="level">Уровень события.</param>
        /// <param name="message">Текст события.</param>
        public void Log(string level, string message)
        {
            string entry = LoggerHelper.Format(level, message);
            this.entries.Add(entry);
            string line = string.Format(CultureInfo.InvariantCulture, "[MEMORY] {0}", entry);
            Console.WriteLine(line);
        }
    }
}
