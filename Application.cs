// -----------------------------------------------------------------------
// <copyright file="Application.cs" company="IST-41">
// Copyright (c) IST-41. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace LoggingSystem
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using Serilog;

    /// <summary>
    /// Рассылает события всем подключённым приёмникам.
    /// </summary>
    internal sealed class Application
    {
        private readonly IReadOnlyList<ILogger> loggers;

        /// <summary>
        /// Initializes a new instance of the <see cref="Application"/> class.
        /// </summary>
        /// <param name="loggers">Набор приёмников. Новый приёмник добавляется без правки этого класса.</param>
        /// <exception cref="ArgumentNullException">Список приёмников не задан.</exception>
        public Application(IReadOnlyList<ILogger> loggers)
        {
            ArgumentNullException.ThrowIfNull(loggers);

            this.loggers = loggers;
        }

        /// <summary>
        /// Передаёт событие каждому приёмнику.
        /// </summary>
        /// <param name="level">Уровень события.</param>
        /// <param name="message">Текст события.</param>
        public void LogEvent(string level, string message)
        {
            Log.Information("Application.LogEvent: уровень {Level}", level);
            if (string.IsNullOrWhiteSpace(level))
            {
                throw new ArgumentException("Уровень события не задан.", nameof(level));
            }

            ArgumentNullException.ThrowIfNull(message);

            if (this.loggers.Count == 0)
            {
                Log.Warning("Список логгеров пуст, событие некуда записать");
                return;
            }

            for (int index = 0; index < this.loggers.Count; index++)
            {
                ILogger logger = this.loggers[index];
                Log.Debug("Передача события в {Logger}", logger.GetType().Name);
                try
                {
                    logger.Log(level, message);
                }
                catch (InvalidOperationException ex)
                {
                    Log.Error(ex, "Сбой логгера {Logger}", logger.GetType().Name);
                    throw new InvalidOperationException(
                        string.Format(CultureInfo.InvariantCulture, "Сбой логгера {0}.", logger.GetType().Name),
                        ex);
                }
            }
        }

        /// <summary>
        /// Выполняет демонстрационный сценарий из ЛР №1.
        /// </summary>
        public void Run()
        {
            Log.Information("Application.Run: старт сценария");
            this.LogEvent("INFO", "Приложение запущено");
            this.LogEvent("WARNING", "Это предупреждение");
            this.LogEvent("ERROR", "Произошла ошибка");
            this.LogEvent("INFO", "Приложение завершает работу");
            Log.Debug("Application.Run: отправлено событий: {Count}", 4);
        }
    }
}
