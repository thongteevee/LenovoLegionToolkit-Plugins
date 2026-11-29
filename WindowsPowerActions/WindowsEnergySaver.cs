using System;
using System.Runtime.InteropServices;
using LenovoLegionToolkit.Plugin.WindowsPowerActions.Resources;

namespace LenovoLegionToolkit.Plugin.WindowsPowerActions;

internal static partial class WindowsEnergySaver
{
    private static readonly ulong OverrideStateName = 0x41C6013DA3BC3075;

    public const int On = 1;
    public const int Off = 2;

    public static bool IsSupported => OperatingSystem.IsWindowsVersionAtLeast(10, 0, 26100) && Read() is not null;

    public static int? Read()
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 26100))
            return null;

        uint size = sizeof(int);
        var status = NtQueryWnfStateData(in OverrideStateName, 0, 0, out _, out var value, ref size);
        return status == 0 && size == sizeof(int) && value is >= 0 and <= 2 ? value : null;
    }

    public static void Write(int value)
    {
        if (value is not (On or Off) || Read() is null)
            throw new InvalidOperationException(Resource.EnergySaverUnavailable);

        var status = RtlPublishWnfStateData(OverrideStateName, 0, in value, sizeof(int), 0);
        if (status != 0)
            throw new InvalidOperationException(string.Format(Resource.EnergySaverRejected, status));
    }

    [LibraryImport("ntdll.dll")]
    private static partial int NtQueryWnfStateData(in ulong stateName, nint typeId, nint explicitScope, out uint changeStamp, out int buffer, ref uint bufferSize);

    [LibraryImport("ntdll.dll")]
    private static partial int RtlPublishWnfStateData(ulong stateName, nint typeId, in int buffer, uint length, nint explicitScope);
}
