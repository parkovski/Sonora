using static Sonora.Native.Native;

namespace Sonora.Utility;

public static class Log {
    public static void Print(string fmt, params object[] args) {
        Console.WriteLine(string.Format(fmt, args));
    }

    public static void EPrint(string fmt, params object[] args) {
        Console.Error.WriteLine(string.Format(fmt, args));
    }

    public static void Trace(string fmt, params object[] args) {
        SnrLogTrace(string.Format(fmt, args));
    }

    public static void Debug(string fmt, params object[] args) {
        SnrLogDebug(string.Format(fmt, args));
    }

    public static void Info(string fmt, params object[] args) {
        SnrLogInfo(string.Format(fmt, args));
    }

    public static void Warn(string fmt, params object[] args) {
        SnrLogWarn(string.Format(fmt, args));
    }

    public static void Error(string fmt, params object[] args) {
        SnrLogError(string.Format(fmt, args));
    }

    public static void Critical(string fmt, params object[] args) {
        SnrLogCritical(string.Format(fmt, args));
    }
}
