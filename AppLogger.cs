// -----------------------------------------------------------------------
// <copyright file="AppLogger.cs" company="IST-41">
// Copyright (c) IST-41. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace LoggingSystem
{
    using System;
    using System.Globalization;
    using System.IO;
    using Serilog;
    using Serilog.Events;

    /// <summary>
    /// Настройка Serilog: консоль (Information) и файл (Debug).
    /// </summary>
    internal static class AppLogger
    {
        /// <summary>
        /// Создаёт каталог logs и подключает приёмники Serilog.
        /// </summary>
        public static void Configure()
        {
            string logDirectory = Path.Combine(AppContext.BaseDirectory, "logs");
            Directory.CreateDirectory(logDirectory);
            string logPath = Path.Combine(logDirectory, "app.log");

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console(
                    restrictedToMinimumLevel: LogEventLevel.Information,
                    formatProvider: CultureInfo.InvariantCulture)
                .WriteTo.File(
                    path: logPath,
                    restrictedToMinimumLevel: LogEventLevel.Debug,
                    formatProvider: CultureInfo.InvariantCulture,
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 7)
                .CreateLogger();

            Log.Information("Serilog инициализирован, файл {Path}", logPath);
        }
    }
}
