using System.Threading.Tasks;
using LenovoLegionToolkit.Lib;
using LenovoLegionToolkit.Lib.Station.Core;
using LenovoLegionToolkit.Lib.Station.Services;

namespace LenovoLegionToolkit.Plugin.WindowsPowerActions;

public sealed class WindowsPowerActionsProvider : IExtensionProvider
{
    public void Initialize(IExtensionContext context)
    {
        context.AutomationSteps.Register(new ExtensionAutomationStepInfo
        {
            StepType = typeof(WindowsEnergySaverStep),
            ControlType = typeof(WindowsEnergySaverStepControl),
            Factory = () => new WindowsEnergySaverStep(ToggleState.On),
        });
        context.AutomationSteps.Register(new ExtensionAutomationStepInfo
        {
            StepType = typeof(WindowsPowerModeStep),
            ControlType = typeof(WindowsPowerModeStepControl),
            Factory = () => new WindowsPowerModeStep(WindowsPowerMode.BestPowerEfficiency),
        });
        context.Logger.Trace("Windows Energy saver and Windows Power Mode steps registered.");
    }

    public Task ExecuteAsync(string action, params object[] args) => Task.CompletedTask;

    public object? GetData(string key) => key switch
    {
        nameof(ExtensionDataKey.Capability) => "WindowsPowerActions",
        nameof(ExtensionDataKey.Version) => "1.0.0",
        _ => null,
    };

    public void SetData(string key, object? value) { }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
