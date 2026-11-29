using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using LenovoLegionToolkit.Lib.Controllers;

namespace LenovoLegionToolkit.Plugin.WindowsPowerActions;

internal static partial class UserPowerMode
{
    public static bool IsSupported { get; } = HasExports(
        "PowerGetUserConfiguredACPowerMode", "PowerSetUserConfiguredACPowerMode",
        "PowerGetUserConfiguredDCPowerMode", "PowerSetUserConfiguredDCPowerMode");

    public static Guid? Read(bool onBattery)
    {
        if (!IsSupported)
            return null;

        var result = onBattery ? PowerGetUserConfiguredDCPowerMode(out var mode) : PowerGetUserConfiguredACPowerMode(out mode);
        return result == 0 && WindowsPowerModeController.WindowsPowerModeNameFromGuid(mode) is not null ? mode : null;
    }

    public static void Write(Guid mode, bool onBattery)
    {
        if (!IsSupported)
            throw new PlatformNotSupportedException();

        var result = onBattery ? PowerSetUserConfiguredDCPowerMode(in mode) : PowerSetUserConfiguredACPowerMode(in mode);
        if (result != 0)
            throw new Win32Exception((int)result);
    }

    private static bool HasExports(params string[] names)
    {
        if (!NativeLibrary.TryLoad("powrprof.dll", out var module))
            return false;

        try
        {
            foreach (var name in names)
            {
                if (!NativeLibrary.TryGetExport(module, name, out _))
                    return false;
            }

            return true;
        }
        finally
        {
            NativeLibrary.Free(module);
        }
    }

    [LibraryImport("powrprof.dll")]
    private static partial uint PowerGetUserConfiguredACPowerMode(out Guid mode);

    [LibraryImport("powrprof.dll")]
    private static partial uint PowerSetUserConfiguredACPowerMode(in Guid mode);

    [LibraryImport("powrprof.dll")]
    private static partial uint PowerGetUserConfiguredDCPowerMode(out Guid mode);

    [LibraryImport("powrprof.dll")]
    private static partial uint PowerSetUserConfiguredDCPowerMode(in Guid mode);
}
