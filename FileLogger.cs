// -----------------------------------------------------------------------
// <copyright file="FileLogger.cs" company="IST-41">
// Copyright (c) IST-41. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace LoggingSystem
{
    using System;
    using System.Globalization;
    using System.IO;

    /// <summary>
    /// Записывает события в текстовый файл.
    /// </summary>
    internal sealed class FileLogger : ILogger
    {
        private readonly string filePath;

        /// <summary>
        /// Initializes a new instance of the <see cref="FileLogger"/> class.
        /// </summary>
        /// <param name="filePath">Путь к файлу журнала.</param>
        /// <exception cref="ArgumentException">Путь не задан.</exception>
        public FileLogger(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Путь к файлу журнала не задан.", nameof(filePath));
            }

            this.filePath = filePath;
        }

        /// <summary>
        /// Дописывает событие в файл.
        /// </summary>
        /// <param name="level">Уровень события.</param>
        /// <param name="message">Текст события.</param>
        public void Log(string level, string message)
        {
            Serilog.Log.Information("FileLogger.Log: запись события {Level}", level);
            string entry = LoggerHelper.Format(level, message);
            try
            {
                string directory = Path.GetDirectoryName(this.filePath);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                using (var writer = new StreamWriter(this.filePath, append: true))
                {
                    writer.WriteLine(entry);
                }

                Serilog.Log.Debug("Событие сохранено в {Path}", this.filePath);
                string line = string.Format(CultureInfo.InvariantCulture, "[FILE] {0}", entry);
                Console.WriteLine(line);
            }
            catch (IOException ex)
            {
                Serilog.Log.Error(ex, "Ошибка ввода-вывода при записи в {Path}", this.filePath);
                throw new InvalidOperationException("Не удалось записать событие в файл.", ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                Serilog.Log.Error(ex, "Нет доступа к файлу {Path}", this.filePath);
                throw new InvalidOperationException("Нет доступа к файлу журнала.", ex);
            }
        }
    }
}
