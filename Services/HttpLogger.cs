using Microsoft.Extensions.Logging;
using System.Net.Http;
using System.Net.Http.Json;

namespace RFIDInventario.Server.Services
{
    public class HttpLogger : ILogger
    {
        private readonly string _categoryName;

        //reutilizo HttpClient
        private static readonly HttpClient _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(2)
        };

        public HttpLogger(string categoryName)
        {
            _categoryName = categoryName;
        }

        public IDisposable? BeginScope<TState>(TState state)
        {
            return null;
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return logLevel >= LogLevel.Warning;
        }

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
                return;

            if (_categoryName.Contains("Microsoft.EntityFrameworkCore"))
                return;

            var message = formatter(state, exception);

            //json
            var logData = new
            {
                message,
                level = logLevel.ToString(),
                category = _categoryName,
                timestamp = DateTime.UtcNow
            };

            _ = SendLogAsync(logData);
        }

        private async Task SendLogAsync(object logData)
        {
            try
            {
                await _httpClient.PostAsJsonAsync(
                    //"http://localhost:5678/webhook-test/logs-dotnet",
                    //"https://cloud.activepieces.com/api/v1/webhooks/ELnwZ1dnEXUoRqIdNoupM",
                    "http://192.168.1.11:8000/logs",
                    logData
                );
            }
            catch
            {
                //no dañaapp
            }
        }
    }
}