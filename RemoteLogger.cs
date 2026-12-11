// -----------------------------------------------------------------------
// <copyright file="RemoteLogger.cs" company="IST-41">
// Copyright (c) IST-41. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace LoggingSystem
{
    using System;
    using System.Globalization;

    /// <summary>
    /// Имитация отправки событий на удалённый API.
    /// В журнал пишется только имя узла, без параметров запроса.
    /// </summary>
    internal sealed class RemoteLogger : ILogger
    {
        private readonly Uri apiUrl;

        /// <summary>
        /// Initializes a new instance of the <see cref="RemoteLogger"/> class.
        /// </summary>
        /// <param name="apiUrl">Абсолютный https-адрес API.</param>
        /// <exception cref="ArgumentNullException">Адрес не задан.</exception>
        /// <exception cref="ArgumentException">Адрес не является абсолютным https.</exception>
        public RemoteLogger(Uri apiUrl)
        {
            ArgumentNullException.ThrowIfNull(apiUrl);

            if (!apiUrl.IsAbsoluteUri || apiUrl.Scheme != Uri.UriSchemeHttps)
            {
                throw new ArgumentException("Нужен абсолютный https-адрес.", nameof(apiUrl));
            }

            this.apiUrl = apiUrl;
        }

        /// <summary>
        /// Готовит событие к отправке на удалённый узел.
        /// </summary>
        /// <param name="level">Уровень события.</param>
        /// <param name="message">Текст события.</param>
        public void Log(string level, string message)
        {
            Serilog.Log.Information("RemoteLogger.Log: отправка на {Host}", this.apiUrl.Host);
            string entry = LoggerHelper.Format(level, message);
            Serilog.Log.Debug("Событие {Level} подготовлено для {Host}", level, this.apiUrl.Host);
            string line = string.Format(CultureInfo.InvariantCulture, "[REMOTE] {0}", entry);
            Console.WriteLine(line);
        }
    }
}
