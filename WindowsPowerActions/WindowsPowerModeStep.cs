using System;
using System.Threading;
using System.Threading.Tasks;
using LenovoLegionToolkit.Lib;
using LenovoLegionToolkit.Lib.Automation;
using LenovoLegionToolkit.Lib.Automation.Steps;
using LenovoLegionToolkit.Lib.Controllers;
using LenovoLegionToolkit.Lib.Settings;
using LenovoLegionToolkit.Lib.System;
using LenovoLegionToolkit.Plugin.WindowsPowerActions.Resources;
using Newtonsoft.Json;

namespace LenovoLegionToolkit.Plugin.WindowsPowerActions;

[method: JsonConstructor]
public sealed class WindowsPowerModeStep(WindowsPowerMode state) : IAutomationStep<WindowsPowerMode>
{
    public WindowsPowerMode State { get; } = state;

    public Task<bool> IsSupportedAsync() => Task.FromResult(UserPowerMode.IsSupported);

    public Task<WindowsPowerMode[]> GetAllStatesAsync() => Task.FromResult(Enum.GetValues<WindowsPowerMode>());

    public IAutomationStep DeepCopy() => new WindowsPowerModeStep(State);

    public async Task RunAsync(AutomationContext context, AutomationEnvironment environment, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();

        if (IoCContainer.Resolve<ApplicationSettings>().Store.PowerModeMappingMode == PowerModeMappingMode.WindowsPowerMode)
            throw new InvalidOperationException(Resource.PowerModeMappingEnabled);

        var onBattery = await Power.IsPowerAdapterConnectedAsync().ConfigureAwait(false) == PowerAdapterStatus.Disconnected;
        var target = WindowsPowerModeController.GuidForWindowsPowerMode(State);

        if (UserPowerMode.Read(onBattery) != target)
            UserPowerMode.Write(target, onBattery);

        if (UserPowerMode.Read(onBattery) != target)
            throw new InvalidOperationException(Resource.SettingNotApplied);
    }
}
