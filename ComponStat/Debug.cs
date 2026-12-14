using System.Runtime.InteropServices;

namespace ComponStat
{
    public static class Debug
    {
        private const string DLL = "ComponStat.Debug.dll";

        public static bool Enabled { get; private set; }

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        private static extern void Open();

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        private static extern void Close();

        [DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
        private static extern void Clear();

        [DllImport(DLL,
            CharSet = CharSet.Unicode,
            ExactSpelling = true,
            CallingConvention = CallingConvention.Cdecl)]
        private static extern void Log(string message, int level);
        public static void Toggle()
        {
            SetEnabled(!Enabled);
        }

        public static void SetEnabled(bool enabled)
        {
            if (Enabled == enabled)
                return;

            if (enabled)
                Initialize();
            else
                Shutdown();
        }
        public static void Initialize()
        {
            Open();
            Enabled = true;

            Info("ComponStat Debug Console initialized.");
        }

        public static void Info(string message)
        {
            if (Enabled) Log(message, 0);
        }

        public static void Success(string message)
        {
            if (Enabled) Log(message, 1);
        }

        public static void Warning(string message)
        {
            if (Enabled) Log(message, 2);
        }

        public static void Error(string message)
        {
            if (Enabled) Log(message, 3);
        }

        public static void Trace(string message)
        {
            if (Enabled) Log(message, 4);
        }

        public static void Reset()
        {
            if (Enabled) Clear();
        }

        public static void Shutdown()
        {
            Enabled = false;
            Close();
        }
    }
}