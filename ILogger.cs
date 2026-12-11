// -----------------------------------------------------------------------
// <copyright file="ILogger.cs" company="IST-41">
// Copyright (c) IST-41. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace LoggingSystem
{
    /// <summary>
    /// Контракт приёмника событий приложения.
    /// </summary>
    internal interface ILogger
    {
        /// <summary>
        /// Сохраняет одно событие.
        /// </summary>
        /// <param name="level">Уровень события.</param>
        /// <param name="message">Текст события.</param>
        void Log(string level, string message);
    }
}
