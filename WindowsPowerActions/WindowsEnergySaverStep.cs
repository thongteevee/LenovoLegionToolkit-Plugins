using System;
using System.Threading;
using System.Threading.Tasks;
using LenovoLegionToolkit.Lib;
using LenovoLegionToolkit.Lib.Automation;
using LenovoLegionToolkit.Lib.Automation.Steps;
using LenovoLegionToolkit.Plugin.WindowsPowerActions.Resources;
using Newtonsoft.Json;

namespace LenovoLegionToolkit.Plugin.WindowsPowerActions;

[method: JsonConstructor]
public sealed class WindowsEnergySaverStep(ToggleState state) : IAutomationStep<ToggleState>
{
    public ToggleState State { get; } = state;

    public Task<bool> IsSupportedAsync() => Task.FromResult(WindowsEnergySaver.IsSupported);

    public Task<ToggleState[]> GetAllStatesAsync() => Task.FromResult<ToggleState[]>([ToggleState.Off, ToggleState.On]);

    public IAutomationStep DeepCopy() => new WindowsEnergySaverStep(State);

    public Task RunAsync(AutomationContext context, AutomationEnvironment environment, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();

        var target = State switch
        {
            ToggleState.On => WindowsEnergySaver.On,
            ToggleState.Off => WindowsEnergySaver.Off,
            _ => throw new ArgumentOutOfRangeException(nameof(State)),
        };

        if (WindowsEnergySaver.Read() != target)
            WindowsEnergySaver.Write(target);

        if (WindowsEnergySaver.Read() != target)
            throw new InvalidOperationException(Resource.SettingNotApplied);

        return Task.CompletedTask;
    }
}
