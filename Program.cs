// -----------------------------------------------------------------------
// <copyright file="Program.cs" company="IST-41">
// Copyright (c) IST-41. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace LoggingSystem
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using Serilog;

    /// <summary>
    /// Точка входа системы логирования (вариант 1).
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Запускает базовый и расширенный сценарии.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        public static void Main(string[] args)
        {
            AppLogger.Configure();
            try
            {
                Log.Information("Main: старт, аргументов {Count}", args == null ? 0 : args.Length);
                List<ILogger> loggers = CreateLoggers();
                var app = new Application(loggers);
                Log.Information("Базовый запуск, приёмников: {Count}", loggers.Count);
                app.Run();

                var extended = new List<ILogger>(loggers.Count + 1);
                for (int index = 0; index < loggers.Count; index++)
                {
                    extended.Add(loggers[index]);
                }

                extended.Add(new ConsoleLogger());
                var extendedApp = new Application(extended);
                Log.Information("Расширение системы приёмником ConsoleLogger");
                extendedApp.Run();
            }
            catch (InvalidOperationException ex)
            {
                Log.Fatal(ex, "Необработанная ошибка записи события");
            }
            catch (ArgumentException ex)
            {
                Log.Fatal(ex, "Некорректная конфигурация логгеров");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        private static List<ILogger> CreateLoggers()
        {
            string eventsPath = Path.Combine(AppContext.BaseDirectory, "logs", "events.log");
            var loggers = new List<ILogger>
            {
                new FileLogger(eventsPath),
                new DatabaseLogger(ReadDatabaseName()),
                new RemoteLogger(ReadApiUri()),
            };
            return loggers;
        }

        private static string ReadDatabaseName()
        {
            string raw = Environment.GetEnvironmentVariable("LOG_DB");
            if (string.IsNullOrWhiteSpace(raw))
            {
                Log.Warning("Переменная LOG_DB не задана, используется локальная база");
                return "local-logs";
            }

            return raw;
        }

        private static Uri ReadApiUri()
        {
            string raw = Environment.GetEnvironmentVariable("LOG_API_URL");
            if (string.IsNullOrWhiteSpace(raw))
            {
                Log.Warning("Переменная LOG_API_URL не задана, используется локальный адрес");
                return new UriBuilder(Uri.UriSchemeHttps, "logs.local", 443, "logs").Uri;
            }

            Uri parsed;
            if (!Uri.TryCreate(raw, UriKind.Absolute, out parsed) || parsed.Scheme != Uri.UriSchemeHttps)
            {
                throw new ArgumentException("LOG_API_URL должен быть абсолютным https-адресом.");
            }

            return parsed;
        }
    }
}
