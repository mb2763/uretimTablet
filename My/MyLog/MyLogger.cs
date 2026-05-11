using Serilog;

namespace My.Web.MyLog;
public static class MyLogger
    {
    private static ILogger _errorLogger;
    private static ILogger _loggerLogger;
    private const string ServerPath = "";
    static MyLogger()
        {

        _errorLogger = new LoggerConfiguration()
            .WriteTo.File(ServerPath + "LogHata/Error-.txt", rollingInterval: RollingInterval.Day, retainedFileCountLimit: null, fileSizeLimitBytes: 5000000)
            .CreateLogger();
        _loggerLogger = new LoggerConfiguration()
            .WriteTo.File(ServerPath + "LogBilgi/log-.txt", rollingInterval: RollingInterval.Day, retainedFileCountLimit: null, fileSizeLimitBytes: 5000000)
            .CreateLogger();

        }

    public static bool Error(string modul, string error)
        {
        if (_errorLogger == null)
            {
            _errorLogger = new LoggerConfiguration()
                .WriteTo.File(ServerPath + "ErrorFiles/Error-.txt", rollingInterval: RollingInterval.Day, retainedFileCountLimit: null, fileSizeLimitBytes: 5000000)
                .CreateLogger();
            }
       
        _errorLogger.Error("Modul : " + modul + " Hata : " + error);
        return true;
        }
    public static bool Log(string modul, string error)
        {
        if (_loggerLogger == null)
            {
            _loggerLogger = new LoggerConfiguration()
                .WriteTo.File(ServerPath + "LogFiles/log-.txt", rollingInterval: RollingInterval.Day, retainedFileCountLimit: null, fileSizeLimitBytes: 5000000)
                .CreateLogger();
            }
       
        _loggerLogger.Information("Modul : " + modul + " Bilgi : " + error);
        return true;
        }



    
    }
