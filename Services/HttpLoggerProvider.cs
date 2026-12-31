namespace RFIDInventario.Server.Services
{
    public class HttpLoggerProvider : ILoggerProvider
    {
        public ILogger CreateLogger(string categoryName)
        {
            return new HttpLogger(categoryName);
        }

        public void Dispose() { }
    }
}
