using Serilog;
namespace BaseApplication.SharedLibrary.Logs
{
    public static class LogException
    {
        public static void LogExceptions(Exception ex) {
            LogToFile(ex.Message);
            LogToconsole(ex.Message);
            LogToDebugger(ex.Message);
        }

        private static void LogToDebugger(string message) => Log.Information(message); 
        private static void LogToconsole(string message)=> Log.Information(message);       
        private static void LogToFile(string message) => Log.Information(message);
        
    }
}
