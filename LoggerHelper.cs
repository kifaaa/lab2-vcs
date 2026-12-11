// -----------------------------------------------------------------------
// <copyright file="LoggerHelper.cs" company="IST-41">
// Copyright (c) IST-41. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace LoggingSystem
{
    using System;
    using System.Globalization;

    /// <summary>
    /// Единое форматирование событий для всех приёмников.
    /// </summary>
    internal static class LoggerHelper
    {
        /// <summary>
        /// Собирает строку журнала с меткой времени и уровнем.
        /// </summary>
        /// <param name="level">Уровень события.</param>
        /// <param name="message">Текст события.</param>
        /// <returns>Отформатированная строка журнала.</returns>
        public static string Format(string level, string message)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            string normalizedLevel = string.IsNullOrWhiteSpace(level)
                ? "INFO"
                : level.ToUpperInvariant();
            return string.Format(
                CultureInfo.InvariantCulture,
                "[{0}] [{1}] {2}",
                timestamp,
                normalizedLevel,
                message);
        }

        /// <summary>
        /// Записывает событие уровня INFO.
        /// </summary>
        /// <param name="logger">Приёмник события.</param>
        /// <param name="message">Текст события.</param>
        public static void WriteInfo(ILogger logger, string message)
        {
            logger.Log("INFO", message);
        }

        /// <summary>
        /// Записывает событие уровня WARNING.
        /// </summary>
        /// <param name="logger">Приёмник события.</param>
        /// <param name="message">Текст события.</param>
        public static void WriteWarning(ILogger logger, string message)
        {
            logger.Log("WARNING", message);
        }

        /// <summary>
        /// Записывает событие уровня ERROR.
        /// </summary>
        /// <param name="logger">Приёмник события.</param>
        /// <param name="message">Текст события.</param>
        public static void WriteError(ILogger logger, string message)
        {
            logger.Log("ERROR", message);
        }
    }
}
