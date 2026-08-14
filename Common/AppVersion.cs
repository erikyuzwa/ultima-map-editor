using System.Reflection;

namespace ultima_map_editor.Common;

public static class AppVersion
{
    public static string Version
    {
        get
        {
            Assembly assembly =
                typeof(AppVersion).Assembly;

            AssemblyInformationalVersionAttribute? attribute =
                assembly.GetCustomAttribute<
                    AssemblyInformationalVersionAttribute>();

            return attribute?.InformationalVersion
                ?? "Unknown";
        }
    }
}