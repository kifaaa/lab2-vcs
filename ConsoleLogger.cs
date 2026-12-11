// -----------------------------------------------------------------------
// <copyright file="ConsoleLogger.cs" company="IST-41">
// Copyright (c) IST-41. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace LoggingSystem
{
    using System;
    using System.Globalization;
    using System.IO;

    /// <summary>
    /// Выводит события в консоль цветом по уровню.
    /// </summary>
    internal sealed class ConsoleLogger : ILogger
    {
        /// <summary>
        /// Печатает событие и восстанавливает цвет консоли.
        /// </summary>
        /// <param name="level">Уровень события.</param>
        /// <param name="message">Текст события.</param>
        public void Log(string level, string message)
        {
            Serilog.Log.Information("ConsoleLogger.Log: вывод события {Level}", level);
            ConsoleColor originalColor = Console.ForegroundColor;
            try
            {
                Console.ForegroundColor = ColorFor(level);
                string entry = LoggerHelper.Format(level, message);
                string line = string.Format(CultureInfo.InvariantCulture, "[CONSOLE] {0}", entry);
                Console.WriteLine(line);
                Serilog.Log.Debug("Событие {Level} выведено в консоль", level);
            }
            catch (IOException ex)
            {
                Serilog.Log.Error(ex, "Ошибка вывода в консоль");
                throw new InvalidOperationException("Не удалось вывести событие в консоль.", ex);
            }
            finally
            {
                Console.ForegroundColor = originalColor;
            }
        }

        private static ConsoleColor ColorFor(string level)
        {
            if (string.Equals(level, "ERROR", StringComparison.Ordinal))
            {
                return ConsoleColor.Red;
            }

            if (string.Equals(level, "WARNING", StringComparison.Ordinal))
            {
                return ConsoleColor.Yellow;
            }

            if (string.Equals(level, "INFO", StringComparison.Ordinal))
            {
                return ConsoleColor.Green;
            }

            Serilog.Log.Warning("Неизвестный уровень логирования: {Level}", level);
            return ConsoleColor.White;
        }
    }
}
