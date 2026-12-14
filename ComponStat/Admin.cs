using System.Diagnostics;
using System.Security.Principal;

namespace ComponStat
{
    public static class Admin
    {
        public static bool IsAdmin
        {
            get
            {
                using var identity = WindowsIdentity.GetCurrent();
                var principal = new WindowsPrincipal(identity);

                return principal.IsInRole(
                    WindowsBuiltInRole.Administrator);
            }
        }

        public static void Request()
        {
            if (IsAdmin)
                return;

            Process.Start(new ProcessStartInfo
            {
                FileName = Environment.ProcessPath!,
                UseShellExecute = true,
                Verb = "runas",
                Arguments = string.Join(" ",
                    Environment.GetCommandLineArgs().Skip(1)
                    .Select(arg => $"\"{arg}\""))
            });
        }
    }
}